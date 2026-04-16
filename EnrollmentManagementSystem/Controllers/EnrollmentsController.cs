using EnrollmentManagementSystem.Services.Interfaces;
using EnrollmentManagementSystem.Shared.DTOS.Enrollments;
using Microsoft.AspNetCore.Mvc;

namespace EnrollmentManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var enrollments = await _enrollmentService.GetAllAsync();
            return Ok(enrollments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var enrollment = await _enrollmentService.GetByIdAsync(id);

            if (enrollment == null)
                return NotFound(new { message = "Enrollment not found." });

            return Ok(enrollment);
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudentId(int studentId)
        {
            var enrollments = await _enrollmentService.GetByStudentIdAsync(studentId);
            return Ok(enrollments);
        }

        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetByCourseId(int courseId)
        {
            var enrollments = await _enrollmentService.GetByCourseIdAsync(courseId);
            return Ok(enrollments);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEnrollmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdEnrollment = await _enrollmentService.CreateAsync(dto);

            if (createdEnrollment == null)
                return BadRequest(new
                {
                    message = "Could not create enrollment. Student or course may not exist, or the enrollment already exists."
                });

            return CreatedAtAction(nameof(GetById), new { id = createdEnrollment.Id }, createdEnrollment);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateEnrollmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _enrollmentService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new { message = "Enrollment not found." });

            return Ok(new { message = "Enrollment updated successfully." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _enrollmentService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Enrollment not found." });

            return Ok(new { message = "Enrollment deleted successfully." });
        }
    }
}