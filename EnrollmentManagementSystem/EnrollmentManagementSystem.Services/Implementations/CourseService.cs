using EnrollmentManagementSystem.DataAccess.Entities;
using EnrollmentManagementSystem.DataAccess.Repositories.Interfaces;
using EnrollmentManagementSystem.Services.Interfaces;
using EnrollmentManagementSystem.Shared.DTOS;
using EnrollmentManagementSystem.Shared.DTOS.Courses;

namespace EnrollmentManagementSystem.Services.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepo _courseRepo;

        public CourseService(ICourseRepo courseRepo)
        {
            _courseRepo = courseRepo;
        }

        public async Task<IEnumerable<EnrollmentDto>> GetAllAsync()
        {
            var courses = await _courseRepo.GetAllAsync();

            return courses.Select(c => new EnrollmentDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                InstructorId = c.InstructorId,
                Price = c.Price,
                CreatedAt = c.CreatedAt
            });
        }

        public async Task<EnrollmentDto?> GetByIdAsync(int id)
        {
            var course = await _courseRepo.GetByIdAsync(id);

            if (course == null)
                return null;

            return new EnrollmentDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                InstructorId = course.InstructorId,
                Price = course.Price,
                CreatedAt = course.CreatedAt
            };
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByInstructorIdAsync(int instructorId)
        {
            var courses = await _courseRepo.GetByInstructorIdAsync(instructorId);

            return courses.Select(c => new EnrollmentDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                InstructorId = c.InstructorId,
                Price = c.Price,
                CreatedAt = c.CreatedAt
            });
        }

        public async Task<EnrollmentDto> CreateAsync(CreateCourseDto dto)
        {
            var course = new Course
            {
                Title = dto.Title,
                Description = dto.Description,
                InstructorId = dto.InstructorId,
                Price = dto.Price,
                CreatedAt = DateTime.Now
            };

            await _courseRepo.AddAsync(course);
            await _courseRepo.SaveChangesAsync();

            return new EnrollmentDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                InstructorId = course.InstructorId,
                Price = course.Price,
                CreatedAt = course.CreatedAt
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateCourseDto dto)
        {
            var course = await _courseRepo.GetByIdAsync(id);

            if (course == null)
                return false;

            course.Title = dto.Title;
            course.Description = dto.Description;
            course.InstructorId = dto.InstructorId;
            course.Price = dto.Price;

            _courseRepo.Update(course);
            await _courseRepo.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _courseRepo.GetByIdAsync(id);

            if (course == null)
                return false;

            _courseRepo.Delete(course);
            await _courseRepo.SaveChangesAsync();

            return true;
        }
    }
}