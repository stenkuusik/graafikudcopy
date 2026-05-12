using System.Security.Claims;
using Graafikud.Api.Helpers;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Mappers;
using Graafikud.Api.Models;
using Graafikud.Api.Models.Dtos.Employee;
using Graafikud.Api.Models.Dtos.Establishment;
using Graafikud.Api.Models.Dtos.Invites;
using Graafikud.Api.Models.Dtos.OperatingHours;
using Graafikud.Api.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graafikud.Api.Controllers;

[ApiController]
//[Authorize]
[Route("api/[controller]")]
public class EstablishmentsController : ControllerBase
{
    private readonly IEstablishmentRepo _establishmentRepo;
    public EstablishmentsController(IEstablishmentRepo establishmentRepo)
    {
        _establishmentRepo = establishmentRepo;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
    {
        var establishments = await _establishmentRepo.GetAllAsync(query);

        var establishmentDtos = establishments.Select(e => e.ToEstablishmentDto());

        return Ok(establishmentDtos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var establishment = await _establishmentRepo.GetByIdAsync(id);

        if (establishment == null) return NotFound();

        return Ok(establishment.ToEstablishmentDto());
    }

    [HttpPost]
    public async Task<IActionResult> CreateDraft([FromBody] CreateEstablishmentGeneralDto createDto)
    {
        var establishmentModel = createDto.ToEstablishmentFromCreate();
        await _establishmentRepo.CreateAsync(establishmentModel);

        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(appUserId))
        {
            var firstName = User.FindFirstValue(ClaimTypes.GivenName)
                ?? User.FindFirstValue(ClaimTypes.Name)?.Split(' ').FirstOrDefault()
                ?? string.Empty;
            var lastName = User.FindFirstValue(ClaimTypes.Surname)
                ?? User.FindFirstValue(ClaimTypes.Name)?.Split(' ').Skip(1).FirstOrDefault()
                ?? string.Empty;

            await _establishmentRepo.CreateOwnerAsync(establishmentModel.Id, appUserId, firstName, lastName);
        }

        return CreatedAtAction(nameof(GetById), new { id = establishmentModel.Id }, new { id = establishmentModel.Id, message = "Draft created" });
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyEstablishments()
    {
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId))
            return Unauthorized();

        var results = await _establishmentRepo.GetByUserIdAsync(appUserId);

        var dtos = results.Select(r => new UserEstablishmentDto
        {
            Id = r.Establishment.Id,
            EmployeeId = r.EmployeeId,
            Name = r.Establishment.Name,
            JobTitle = r.JobTitle,
            City = r.Establishment.Address?.City,
            Status = r.Establishment.Status.ToString()
        });

        return Ok(dtos);
    }

    [HttpPut("{id:int}/general")]
    public async Task<IActionResult> UpdateGeneral([FromRoute] int id, [FromBody] CreateEstablishmentGeneralDto updateDto)
    {
        var establishmentModel = updateDto.ToEstablishmentFromCreate();

        var updated = await _establishmentRepo.UpdateGeneralInfoAsync(id, establishmentModel);
        if (updated == null) return NotFound("Establishment not found");

        return NoContent();
    }

    [HttpPut("{id:int}/address")]
    public async Task<IActionResult> UpdateAddress([FromRoute] int id, [FromBody] UpdateEstablishmentAddressDto addressDto)
    {
        var addressModel = addressDto.ToAddressFromUpdate(id);

        var updatedAddress = await _establishmentRepo.UpdateAddressAsync(id, addressModel);
        if (updatedAddress == null) return NotFound("Establishment not found");

        return NoContent();
    }

    [HttpPut("{id:int}/roles")]
    public async Task<IActionResult> UpdateRoles([FromRoute] int id, [FromBody] UpdateEstablishmentRolesDto rolesDto)
    {
        var rolesList = rolesDto.RoleNames.Select(name => new JobRole
        {
            Name = name
        }).ToList();

        var updatedRoles = await _establishmentRepo.UpdateRolesAsync(id, rolesList);
        if (updatedRoles == null) return NotFound("Establishmentp not found");

        return NoContent();
    }

    [HttpPut("{id:int}/operatinghours")]
    public async Task<IActionResult> UpdateOperatingHours([FromRoute] int id, [FromBody] UpdateEstablishmentOpeningHoursDto hoursDto)
    {
        var hoursModel = hoursDto.ToOperatingHoursFromUpdate(id);

        var updatedHours = await _establishmentRepo.UpdateOperatingHoursAsync(id, hoursModel);
        if (updatedHours == null) return NotFound("Establishment not found");

        return NoContent();
    }

    [HttpPut("{id:int}/scheduling-settings")]
    public async Task<IActionResult> UpdateSchedulingSettings([FromRoute] int id, [FromBody] UpdateEstablishmentSchecudlingSettingsDto settingsDto)
    {
        var settingsModel = settingsDto.ToSchedulingSettingsFromUpdate(id);

        var updated = await _establishmentRepo.UpdateSchedulingSettingsAsync(id, settingsModel);

        if (updated == null) return NotFound("Establishment not found.");

        return NoContent();
    }

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> CompleteSetup([FromRoute] int id)
    { 
        var establishment = await _establishmentRepo.GetByIdAsync(id);

        if (establishment == null) return NotFound("Establishment not found");

        if (!establishment.Roles.Any() || !establishment.OperatingHours.Any() || establishment.Address == null)
        {
            return BadRequest("Cannot complete setup. Please finish all steps (Roles, Operating Hours, etc).");
        }

        var success = await _establishmentRepo.UpdateStatusAsync(id, EstablishmentStatus.Active);

        if (!success) return StatusCode(500, "An error occurred while activating the establishment.");

        return Ok(new { message = "Establishment setup completed successfully." });
    }

    // GET /api/establishments/{id}/employees — lightweight list for sidebar filter
    [HttpGet("{id:int}/employees")]
    public async Task<IActionResult> GetEmployees([FromRoute] int id)
    {
        var establishment = await _establishmentRepo.GetByIdAsync(id);
        if (establishment == null) return NotFound();

        var employees = establishment.Employees
            .Where(e => e.DeletedAt == null)
            .Select(e => new
            {
                e.Id,
                e.AppUserId,
                FullName = e.FullName,
                Initials = $"{(e.FirstName.Length > 0 ? e.FirstName[0] : ' ')}{(e.LastName.Length > 0 ? e.LastName[0] : ' ')}".Trim().ToUpper(),
                e.JobTitle,
                e.InviteEmail,
                e.EmployeeCode,
                e.EmploymentDate,
                e.MaxHoursPerWeek,
                e.VacationDaysAllowedPerYear,
                Status = e.Status.ToString(),
                BaseSalary = e.PayrollItems != null ? e.PayrollItems.BaseSalary : 0m,
                SalaryType = e.PayrollItems != null ? e.PayrollItems.SalaryType.ToString() : "Hourly"
            });

        return Ok(employees);
    }

    [HttpPost("{id:int}/employees/invite")]
    public async Task<IActionResult> InviteEmployee([FromRoute] int id, [FromBody] CreateEmployeeDto inviteDto)
    {
        var employeeModel = new Employee
        {
            FirstName = inviteDto.FirstName,
            LastName = inviteDto.LastName,
            InviteEmail = inviteDto.InviteEmail
        }; //This goes into EmployeeMappers later!!!!

        var invitedEmployee = await _establishmentRepo.InviteEmployeeAsync(id, employeeModel);

        if (invitedEmployee == null) return NotFound("Establishment not found.");

        // in the futre something like await _emailService.SendInviteEmailAsync(inviteDto.Email, invitedEmployee.EmployeeCode);

        var resultDto = new InviteEmployeeResultDto
        {
            EmployeeCode = invitedEmployee.EmployeeCode,
            Name = $"{invitedEmployee.FirstName} {invitedEmployee.LastName}",
            Email = invitedEmployee.InviteEmail
        };  //This goes into EmployeeMappers later as well!!!!!

        return Ok(resultDto);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var deletedEstablishment = await _establishmentRepo.DeleteAsync(id);

        if (deletedEstablishment == null) return NotFound("Establishment not found.");

        return NoContent();
    }
}
