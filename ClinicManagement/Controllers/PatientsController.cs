using ClinicManagement.DTOs.Appointments;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Services.Classes;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
   
    public class PatientsController : ApiBaseController
    {
        private readonly IPatientService _patientService;
        private readonly IValidator<CreatePatientDto> _createValidator;
        private readonly IValidator<UpdatePatientDto> _updateValidator;
        private readonly IAppointmentService _appointmentService;

        public PatientsController(IPatientService patientService, IValidator<CreatePatientDto> createValidator,
            IValidator<UpdatePatientDto> updateValidator ,IAppointmentService appointmentService)
        {
            _patientService = patientService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _appointmentService = appointmentService;
            _patientService = patientService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct)
        {
            return Ok(await _patientService.GetAllAsync(ct));
        }
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken ct)
        {
            var patient = await _patientService.GetByIdAsync(id, ct);
            return patient is null ? NotFound() : Ok(patient);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto, CancellationToken ct)
        {
            var result = await _createValidator.ValidateAsync(dto, ct);

            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));

            var patient = await _patientService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> Update(int id, UpdatePatientDto dto, CancellationToken ct)
        {
            var result = await _updateValidator.ValidateAsync(dto, ct);

            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));

            return await _patientService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<PatientDto>> Delete(int id, CancellationToken ct)
        {
            return await _patientService.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }

        [HttpGet("{id:int}/appointments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAppointments(int id, CancellationToken ct)
        {
            var appointments = await _appointmentService.GetByPatientIdAsync(id, ct);
            if (appointments is null) return NotFound();

            return Ok(appointments);
        }

    }
}
