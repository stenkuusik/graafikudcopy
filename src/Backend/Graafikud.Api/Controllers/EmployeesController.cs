using Graafikud.Api.Helpers;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Mappers;
using Graafikud.Api.Models.Dtos.Employee;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graafikud.Api.Controllers
{
    [ApiController]
    //[Authorize]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepo _employeeRepo;

        public EmployeesController(IEmployeeRepo employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var employees = await _employeeRepo.GetAllAsync(query);
            return Ok(employees.Select(e => e.ToEmployeeDto()));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var employee = await _employeeRepo.GetByIdAsync(id);
            if (employee == null) return NotFound("Employee not found");
            return Ok(employee.ToEmployeeDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var employeeModel = createDto.ToEmployeeFromCreate();

            await _employeeRepo.CreateAsync(employeeModel);

            return CreatedAtAction(nameof(GetById), new { id = employeeModel.Id }, employeeModel.ToEmployeeDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateEmployeeDto updateDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _employeeRepo.GetByIdAsync(id);
            if (existing == null) return NotFound("Employee not found");

            existing.ApplyUpdate(updateDto);
            var updated = await _employeeRepo.UpdateAsync(id, existing);
            return Ok(updated!.ToEmployeeDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var deleted = await _employeeRepo.DeleteAsync(id);
            if (deleted == null) return NotFound("Employee not found");
            return NoContent();
        }
    }
}
