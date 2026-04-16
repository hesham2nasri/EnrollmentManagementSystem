using EnrollmentManagementSystem.Services.Interfaces;
using EnrollmentManagementSystem.Shared.DTOS;
using EnrollmentManagementSystem.Shared.DTOS.Courses;
using Microsoft.AspNetCore.Mvc;

namespace EnrollmentManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _courseService.GetAllAsync();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _courseService.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            return Ok(course);
        }

        [HttpGet("instructor/{instructorId}")]
        public async Task<IActionResult> GetByInstructorId(int instructorId)
        {
            var courses = await _courseService.GetByInstructorIdAsync(instructorId);
            return Ok(courses);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCourseDto dto)
        {
            var createdCourse = await _courseService.CreateAsync(dto);
            return Ok(createdCourse);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCourseDto dto)
        {
            var updated = await _courseService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _courseService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}