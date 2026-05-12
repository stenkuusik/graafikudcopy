using Graafikud.Api.Models;
using Graafikud.Api.Models.Dtos.Salary;
using System.Globalization;

namespace Graafikud.Api.Mappers
{
    public static class SalaryMappers
    {
        public static SalaryBreakdown ToSalaryBreakdown(this SalaryOverviewDto dto)
        {
            var breakdown = new SalaryBreakdown
            {
                Month = new DateTime(dto.Year, dto.Month, 1).ToString("MMMM yyyy", CultureInfo.InvariantCulture),
                TaxRate = dto.GrossTotal > 0 ? Math.Round(dto.IncomeTax / dto.GrossTotal, 4) : 0,
                NetSalary = dto.NetSalary,
                HoursWorked = (int)Math.Round(dto.TotalHoursWorked),
                OvertimeHours = (int)Math.Round(dto.OvertimeHours),
                VacationDaysUsed = dto.VacationDaysUsed,
                SickDaysUsed = dto.SickLeaveDaysUsed,
                StudyLeaveDaysUsed = dto.StudyLeaveDaysUsed,
                DaysWorked = dto.DaysWorked,
                NightShiftHours = (int)Math.Round(dto.NightShiftHours),
                VacationDailyRate = dto.VacationDetails?.AverageDailyWage ?? 0,
                SickDailyRate = dto.SickLeaveDetails?.DailyRate ?? 0,
                HealthInsuranceSickPay = dto.SickLeaveDetails?.HealthInsurancePays ?? 0,
            };

            if (dto.Breakdown != null)
            {
                AddLineIfNonZero(breakdown.Lines, "Base Pay", dto.Breakdown.BaseSalary);
                AddLineIfNonZero(breakdown.Lines, "Overtime Pay", dto.Breakdown.OvertimeBonus);
                AddLineIfNonZero(breakdown.Lines, "Night Shift Bonus", dto.Breakdown.NightShiftBonus);
                AddLineIfNonZero(breakdown.Lines, "Vacation Pay", dto.Breakdown.VacationPay);
                AddLineIfNonZero(breakdown.Lines, "Study Leave Pay", dto.Breakdown.StudyLeavePay);
                AddLineIfNonZero(breakdown.Lines, "Sick Leave (employer)", dto.Breakdown.SickLeaveEmployerPay);
            }

            if (dto.VacationDaysUsed > 0)
                breakdown.Insights.Add(new SalaryInsight
                {
                    Title = "Vacation",
                    Description = $"{dto.VacationDaysUsed} days used at {breakdown.VacationDailyRate:F2} per day.",
                    Tone = "default"
                });

            if (dto.SickLeaveDaysUsed > 0)
                breakdown.Insights.Add(new SalaryInsight
                {
                    Title = "Sick Leave",
                    Description = SickLeaveDescription(dto.SickLeaveDaysUsed, breakdown.SickDailyRate, breakdown.HealthInsuranceSickPay),
                    Tone = "default"
                });

            if (dto.StudyLeaveDaysUsed > 0)
                breakdown.Insights.Add(new SalaryInsight
                {
                    Title = "Study Leave",
                    Description = $"{dto.StudyLeaveDaysUsed} days used at {breakdown.SickDailyRate:F2} per day.",
                    Tone = "default"
                });

            if (dto.NightShiftHours > 0)
                breakdown.Insights.Add(new SalaryInsight
                {
                    Title = "Night Shift Bonus",
                    Description = $"{(int)Math.Round(dto.NightShiftHours)}h worked between 22:00–06:00, earning a 25% bonus.",
                    Tone = "default"
                });

            return breakdown;
        }

        private static void AddLineIfNonZero(List<SalaryLine> lines, string label, decimal amount)
        {
            if (amount != 0)
                lines.Add(new SalaryLine { Label = label, Amount = amount });
        }

        private static string SickLeaveDescription(int days, decimal dailyRate, decimal healthInsurancePays)
        {
            // Days 1-3: unpaid. Days 4-8: employer pays 70%. Day 9+: health insurance pays 70%.
            if (days <= 3)
                return $"{days} sick days — first 3 days are unpaid.";

            var desc = $"{days} sick days at {dailyRate:F2} per day.";
            if (healthInsurancePays > 0)
                desc += $" Health insurance covered {healthInsurancePays:F2} from day 9 onward.";
            return desc;
        }
    }
}
