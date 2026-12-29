using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
   
    public class AppointmentsController : ApiBaseController
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IValidator<CreateAppointmentDto> _createValidator;
        public AppointmentsController(IAppointmentService appointmentService, IValidator<CreateAppointmentDto> createValidator)
        {
            _appointmentService = appointmentService;
            _createValidator = createValidator;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll([FromQuery] AppointmentQueryParameters query, CancellationToken ct)
        {
            return Ok(await _appointmentService.SearchAsync(query, ct));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AppointmentDto>> GetById(int id, CancellationToken ct)
        {
            var appointment = await _appointmentService.GetByIdAsync(id, ct);

            return appointment is null ? NotFound() : Ok(appointment);
        }


        [HttpPost]
        public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentDto dto, CancellationToken ct)
        {
            var result = await _createValidator.ValidateAsync(dto, ct);

            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));

            var appointment = await _appointmentService.CreateAsync(dto, ct);

            return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
        }
        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            return await _appointmentService.CancelAsync(id, ct) ? NoContent() : NotFound();
        }
    }
}
