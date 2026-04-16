using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EnrollmentManagementSystem.Shared.DTOS;
using EnrollmentManagementSystem.Shared.DTOS.Courses;

namespace EnrollmentManagementSystem.Services.Interfaces
{
    public interface ICourseService
    {
        Task<IEnumerable<EnrollmentDto>> GetAllAsync();
        Task<EnrollmentDto?> GetByIdAsync(int id);
        Task<IEnumerable<EnrollmentDto>> GetByInstructorIdAsync(int instructorId);
        Task<EnrollmentDto> CreateAsync(CreateCourseDto dto);
        Task<bool> UpdateAsync(int id, UpdateCourseDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
