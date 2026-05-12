using Graafikud.Api.Interfaces;
using Graafikud.Api.Mappers;
using Graafikud.Api.Models.Dtos.Request;
using Graafikud.Api.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graafikud.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class RequestsController : ControllerBase
    {
        private readonly IRequestRepo _requestRepo;
        private readonly IEstablishmentRepo _establishmentRepo;

        public RequestsController(IRequestRepo requestRepo, IEstablishmentRepo establishmentRepo)
        {
            _requestRepo = requestRepo;
            _establishmentRepo = establishmentRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetByEstablishment([FromQuery] int establishmentId)
        {
            var requests = await _requestRepo.GetByEstablishmentAsync(establishmentId);
            return Ok(requests.Select(r => r.ToRequestDto()));
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMy([FromQuery] int employeeId)
        {
            var requests = await _requestRepo.GetByRequesterAsync(employeeId);
            return Ok(requests.Select(r => r.ToRequestDto()));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var request = await _requestRepo.GetByIdAsync(id);
            if (request == null) return NotFound();
            return Ok(request.ToRequestDto());
        }

        [HttpGet("days-off-capacity")]
        public async Task<IActionResult> GetDaysOffCapacity([FromQuery] int establishmentId, [FromQuery] DateOnly date)
        {
            var establishment = await _establishmentRepo.GetByIdAsync(establishmentId);
            if (establishment == null) return NotFound();

            var count = await _requestRepo.CountDaysOffForDateAsync(establishmentId, date);
            return Ok(new { count, limit = establishment.MaxDaysOffPerDay, isFull = count >= establishment.MaxDaysOffPerDay });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRequestDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (createDto.Type == RequestType.DayOff && createDto.StartDateTime.HasValue)
            {
                var establishment = await _establishmentRepo.GetByIdAsync(createDto.EstablishmentId);
                if (establishment == null) return NotFound();

                var date = DateOnly.FromDateTime(createDto.StartDateTime.Value);
                var count = await _requestRepo.CountDaysOffForDateAsync(createDto.EstablishmentId, date);
                if (count >= establishment.MaxDaysOffPerDay)
                    return Conflict(new { error = "You can't take this day off because the limit has been reached.", count, limit = establishment.MaxDaysOffPerDay });
            }

            var request = createDto.ToRequestFromCreate();

            var created = await _requestRepo.CreateAsync(request, createDto.TargetEmployeeIds);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToRequestDto());
        }

        [HttpPut("{id:int}/approve")]
        public async Task<IActionResult> Approve([FromRoute] int id, [FromQuery] int processedByEmployeeId, [FromBody] string? comment = null)
        {
            var request = await _requestRepo.ApproveAsync(id, processedByEmployeeId, comment);
            if (request == null) return NotFound();
            return Ok(request.ToRequestDto());
        }

        [HttpPut("{id:int}/decline")]
        public async Task<IActionResult> Decline([FromRoute] int id, [FromQuery] int processedByEmployeeId, [FromBody] string? comment = null)
        {
            var request = await _requestRepo.DeclineAsync(id, processedByEmployeeId, comment);
            if (request == null) return NotFound();
            return Ok(request.ToRequestDto());
        }

    }
}
