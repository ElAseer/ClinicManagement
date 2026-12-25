using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/doctors")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
        {
            var doctors = await _doctorService.GetAllAsync(ct);
            return Ok(doctors);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetByIdAsync(id, ct);
            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CreateDoctorDto>> Create(CreateDoctorDto dto ,CancellationToken ct = default)
        {
            var doctor = await _doctorService.CreateAsync(dto, ct);

            if (doctor is null)
                return BadRequest("Clinic not found.");

            return CreatedAtAction(nameof(GetById), new {id = doctor.Id}, doctor);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct)
        {
            var updated = await _doctorService.UpdateAsync(id, dto, ct);

            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var deleted = await _doctorService.DeleteAsync(id, ct);

            return deleted ? NoContent() : NotFound();
        }
    }
}
