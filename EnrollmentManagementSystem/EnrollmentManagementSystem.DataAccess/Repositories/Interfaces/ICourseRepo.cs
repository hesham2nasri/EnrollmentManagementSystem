using EnrollmentManagementSystem.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrollmentManagementSystem.DataAccess.Repositories.Interfaces
{
    public interface  ICourseRepo : IBaseRepo<Course>
    {
        Task<IEnumerable<Course>> GetByInstructorIdAsync(int instructorId);

    }
}
