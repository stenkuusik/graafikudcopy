using Graafikud.Api.Interfaces;
using Graafikud.Api.Models;
using Graafikud.Api.Models.Dtos.Salary;
using Graafikud.Api.Models.Enums;
using Humanizer;

namespace Graafikud.Api.Services
{
    public class PayrollCalculatorService: IPayrollCalculatorService
    {
        private readonly IEmployeeRepo _employeeRepo;
        private readonly IShiftRepo _shiftRepo;
        private readonly IRequestRepo _requestRepo;

        public PayrollCalculatorService(
            IEmployeeRepo employeeRepo,
            IShiftRepo shiftRepo,
            IRequestRepo requestRepo)
        {
            _employeeRepo = employeeRepo;
            _shiftRepo = shiftRepo;
            _requestRepo = requestRepo;
        }

        public async Task<SalaryOverviewDto> CalculateMonthlySalaryAsync(int employeeId, int year, int month)
        {
            var employee = await _employeeRepo.GetByIdAsync(employeeId);
            if (employee == null || employee.PayrollItems == null) throw new Exception("The employee or payroll items were not found.");

            var settings = employee.PayrollItems;

            var monthStart = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);

            var shifts = await _shiftRepo.GetShiftsByEmployeeAndDateAsync(employeeId, monthStart, monthEnd);

            decimal totalWorkedHours = 0;
            decimal totalNightShiftHours = 0;
            decimal baseSalaryAccumulated = 0;
            decimal nightBonusAccumulated = 0;

            int standardMonthlyHours = GetStandardWorkingHoursForMonth(year, month);

            decimal defaultHourlyWage = CalculateEffectiveHourlyRate(settings, standardMonthlyHours, employee);

            int daysWorked = shifts.Where(s => s.AttendanceRecord != null).Select(s => s.AttendanceRecord!.ClockInTime.Date).Distinct().Count();

            foreach (var shift in shifts.Where(s => s.AttendanceRecord != null))
            {
                var record = shift.AttendanceRecord;

                TimeSpan actualDuration = record!.ClockOutTime - record.ClockInTime;
                decimal totalMinutes = (decimal)actualDuration.TotalMinutes - record.BreakTimeMinutes;
                decimal shiftHours = totalMinutes / 60m;

                totalWorkedHours += shiftHours;

                decimal hourlyRate = record.HourlyRateSnapshot > 0 ? record.HourlyRateSnapshot : defaultHourlyWage;

                decimal effectiveHourlyRate = hourlyRate * shift.PayMultiplier;
                baseSalaryAccumulated += shiftHours * effectiveHourlyRate;

                decimal nightHours = CalculateNightShiftHours(record.ClockInTime, record.ClockOutTime, record.BreakTimeMinutes);
                totalNightShiftHours += nightHours;

                nightBonusAccumulated += nightHours * hourlyRate * 0.25m;
            }

            decimal overtimeHours = totalWorkedHours > standardMonthlyHours ? totalWorkedHours - standardMonthlyHours : 0;
            decimal overtimeBonus = 0;

            if(overtimeHours > 0)
            {
                decimal otMultiplier = settings.OvertimeMultiplier > 1.0m ? settings.OvertimeMultiplier - 1.0m : 0.5m;
                overtimeBonus = overtimeHours * defaultHourlyWage * otMultiplier;
            }

            var requests = await _requestRepo.GetRequestsByEmployeeAndDateAsync(employeeId, monthStart, monthEnd);
            int vacationDays = CountApprovedLeaveDays(requests, RequestType.TimeOff, monthStart, monthEnd);
            int sickDays = CountApprovedLeaveDays(requests, RequestType.SickLeave, monthStart, monthEnd);
            int studyDays = CountApprovedLeaveDays(requests, RequestType.StudyLeave, monthStart, monthEnd);

            decimal dailyWage = Math.Round(defaultHourlyWage * 8, 2);

            var result = new SalaryOverviewDto
            {
                Year = year,
                Month = month,
                TotalHoursWorked = Math.Round(totalWorkedHours, 2),
                OvertimeHours = Math.Round(overtimeHours, 2),
                VacationDaysUsed = vacationDays,
                SickLeaveDaysUsed = sickDays,
                StudyLeaveDaysUsed = studyDays,
                DaysWorked = daysWorked,
                NightShiftHours = Math.Round(totalNightShiftHours, 2)
            };

            result.Breakdown.BaseSalary = Math.Round(baseSalaryAccumulated - (overtimeHours * defaultHourlyWage), 2);
            result.Breakdown.OvertimeBonus = Math.Round(overtimeBonus + (overtimeHours * defaultHourlyWage), 2);
            result.Breakdown.NightShiftBonus = Math.Round(nightBonusAccumulated, 2);

            //Vacation pay logic
            result.VacationDetails = new VacationDetailsDto { DaysUsed = vacationDays, AverageDailyWage = dailyWage };
            result.Breakdown.VacationPay = Math.Round(vacationDays * dailyWage, 2);
            result.VacationDetails.TotalVacationPay = result.Breakdown.VacationPay;

            //Study leave logic
            result.StudyLeaveDetails = new StudyLeaveDetailsDto { DaysUsed = studyDays, DailyRate = dailyWage };
            result.Breakdown.StudyLeavePay = Math.Round(studyDays * dailyWage, 2);
            result.StudyLeaveDetails.TotalStudyLeavePay = result.Breakdown.StudyLeavePay;

            //Sick leave logic
            int employerSickDays = sickDays >= 4 ? Math.Min(sickDays - 3, 5) : 0;
            result.SickLeaveDetails = new SickLeaveDetailsDto
            {
                TotalSickDays = sickDays,
                DailyRate = dailyWage,
                EmployerPays = Math.Round(employerSickDays * dailyWage * 0.7m, 2),
                HealthInsurancePays = sickDays > 8 ? Math.Round((sickDays - 8) * dailyWage * 0.7m, 2) : 0
            };
            result.Breakdown.SickLeaveEmployerPay = result.SickLeaveDetails.EmployerPays;

            //Pre taxes total
            result.GrossTotal = result.Breakdown.BaseSalary + result.Breakdown.OvertimeBonus + result.Breakdown.NightShiftBonus + 
                                result.Breakdown.VacationPay + result.Breakdown.StudyLeavePay + result.Breakdown.SickLeaveEmployerPay;

            //Unemployment insurance rate for employee is 1.6%
            result.UnemploymentInsurance = Math.Round(result.GrossTotal * 0.016m, 2);

            //Generally II pillar pension is 2%, but if the employee has changed it, then use that
            if (settings.HasJoinedPensionIIFund && !settings.HasPensionIIFundSuspension)
            {
                decimal pensionRate = settings.PensionIIFundRate > 0 ? settings.PensionIIFundRate / 100m : 0.02m;
                result.PensionContribution = Math.Round(result.GrossTotal * pensionRate, 2);
            }

            // 
            if (settings.HasJoinedPensionIIIFund)
            {
                if (settings.PensionIIIFundContributionType == PensionIIIFundContributionType.Percentage)
                {
                    decimal pensionRate = settings.PensionIIIFundContributionValue / 100m;
                    result.PensionContribution = Math.Round(result.GrossTotal * pensionRate, 2);
                } 
                
                if (settings.PensionIIIFundContributionType == PensionIIIFundContributionType.FixedSum)
                {
                    result.PensionContribution = settings.PensionIIIFundContributionValue;
                }
            }

            //Here we take into account the tax free amount and calculate taxable salary
            decimal taxableIncome = result.GrossTotal - result.UnemploymentInsurance - result.PensionContribution - settings.TaxFreeAmount;
            if (taxableIncome < 0 ) taxableIncome = 0;

            decimal incomeTaxRate = settings.TaxRate > 0 ? settings.TaxRate / 100m : 0.22m;
            result.IncomeTax = Math.Round(taxableIncome * incomeTaxRate, 2);

            result.NetSalary = Math.Round(result.GrossTotal - result.UnemploymentInsurance - result.PensionContribution - result.IncomeTax, 2);
            result.GrossTotal = Math.Round(result.GrossTotal, 2);

            return result;
        }

        //Helps calculate how many hours the employee worked in the night shift.
        private decimal CalculateNightShiftHours(DateTime start, DateTime end, int breakMinutes)
        {
            if (start >= end) return 0;

            int nightMinutes = 0;
            DateTime current = start;


            //Minute by minute is the best way to calculate for shifts over midnight
            while (current < end)
            {
                if (current.Hour >= 22 || current.Hour < 6)
                {
                    nightMinutes++;
                }
                current = current.AddMinutes(1);
            }


            decimal totalMinutes = (decimal)(end - start).TotalMinutes;
            if (totalMinutes > 0 && breakMinutes > 0)
            {
                decimal nightRatio = (decimal)nightMinutes / totalMinutes;
                decimal nightBreakMinutes = breakMinutes * nightRatio;
                nightMinutes -= (int)nightBreakMinutes;
            }

            return (decimal)nightMinutes / 60m;
        }

        private int GetStandardWorkingHoursForMonth(int year, int month)
        {
            int daysInMonth = DateTime.DaysInMonth(year, month);
            int workingDays = 0;

            for (int i = 1; i <= daysInMonth; i++)
            {
                DateTime date = new DateTime(year, month, i);
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                {
                    workingDays++;
                }
            }

            return workingDays * 8;
        }

        private decimal CalculateEffectiveHourlyRate(PayrollItems settings, int standardMonthlyHours, Employee employee)
        {
            if (settings.BaseSalary <= 0) return 0;

            return settings.SalaryType switch
            {
                SalaryType.Hourly => settings.BaseSalary,

                SalaryType.Monthly => standardMonthlyHours > 0
                    ? settings.BaseSalary / standardMonthlyHours
                    : 0,

                SalaryType.Weekly => employee.MaxHoursPerWeek > 0
                    ? settings.BaseSalary / employee.MaxHoursPerWeek
                    : settings.BaseSalary / 40m,

                SalaryType.Biweekly => employee.MaxHoursPerWeek > 0
                    ? settings.BaseSalary / (employee.MaxHoursPerWeek * 2)
                    : settings.BaseSalary / 80m,

                _ => 0
            };
        }

        private int CountApprovedLeaveDays(IEnumerable<Request> requests, RequestType type, DateTime monthStart, DateTime monthEnd)
        {
            return requests
                .Where(r => r.Type == type && r.Status == RequestStatus.Approved)
                .Sum(r =>
                {
                    var start = r.StartDateTime < monthStart ? monthStart : r.StartDateTime;
                    var end = r.EndDateTime > monthEnd ? monthEnd : r.EndDateTime;

                    int days = 0;
                    for (var date = start!.Value.Date; date <= end!.Value.Date; date = date.AddDays(1))
                    {
                        if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                            days++;
                    }
                    return days;
                });
        }
    }
}
