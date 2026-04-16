using EnrollmentManagementSystem.DataAccess.Entities;
using EnrollmentManagementSystem.DataAccess.Repositories.Interfaces;
using EnrollmentManagementSystem.Services.Interfaces;
using EnrollmentManagementSystem.Shared.DTOS.Enrollments;

namespace EnrollmentManagementSystem.Services.Implementations
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepo _enrollmentRepo;
        private readonly IUserRepo _userRepo;
        private readonly ICourseRepo _courseRepo;

        public EnrollmentService(
            IEnrollmentRepo enrollmentRepo,
            IUserRepo userRepo,
            ICourseRepo courseRepo)
        {
            _enrollmentRepo = enrollmentRepo;
            _userRepo = userRepo;
            _courseRepo = courseRepo;
        }

        public async Task<IEnumerable<EnrollmentDto>> GetAllAsync()
        {
            var enrollments = await _enrollmentRepo.GetAllAsync();
            return enrollments.Select(MapToDto);
        }

        public async Task<EnrollmentDto?> GetByIdAsync(int id)
        {
            var enrollment = await _enrollmentRepo.GetByIdAsync(id);
            return enrollment == null ? null : MapToDto(enrollment);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByStudentIdAsync(int studentId)
        {
            var enrollments = await _enrollmentRepo.GetByStudentIdAsync(studentId);
            return enrollments.Select(MapToDto);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByCourseIdAsync(int courseId)
        {
            var enrollments = await _enrollmentRepo.GetByCourseIdAsync(courseId);
            return enrollments.Select(MapToDto);
        }

        public async Task<EnrollmentDto?> CreateAsync(CreateEnrollmentDto dto)
        {
            var student = await _userRepo.GetByIdAsync(dto.StudentId);
            if (student == null)
                return null;

            var course = await _courseRepo.GetByIdAsync(dto.CourseId);
            if (course == null)
                return null;

            var existingEnrollment = await _enrollmentRepo.GetEnrollmentAsync(dto.StudentId, dto.CourseId);
            if (existingEnrollment != null)
                return null;

            var enrollment = new Enrollment
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                EnrolledAt = DateTime.UtcNow,
                Status = "Active"
            };

            await _enrollmentRepo.AddAsync(enrollment);
            await _enrollmentRepo.SaveChangesAsync();

            var createdEnrollment = await _enrollmentRepo.GetByIdAsync(enrollment.Id);
            return createdEnrollment == null ? null : MapToDto(createdEnrollment);
        }

        public async Task<bool> UpdateAsync(int id, UpdateEnrollmentDto dto)
        {
            var enrollment = await _enrollmentRepo.GetByIdAsync(id);
            if (enrollment == null)
                return false;

            enrollment.Status = dto.Status;

            _enrollmentRepo.Update(enrollment);
            await _enrollmentRepo.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var enrollment = await _enrollmentRepo.GetByIdAsync(id);
            if (enrollment == null)
                return false;

            _enrollmentRepo.Delete(enrollment);
            await _enrollmentRepo.SaveChangesAsync();

            return true;
        }

        private static EnrollmentDto MapToDto(Enrollment enrollment)
        {
            return new EnrollmentDto
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                StudentName = enrollment.Student?.FullName ?? string.Empty,
                CourseId = enrollment.CourseId,
                CourseTitle = enrollment.Course?.Title ?? string.Empty,
                EnrolledAt = enrollment.EnrolledAt,
                Status = enrollment.Status
            };
        }
    }
}