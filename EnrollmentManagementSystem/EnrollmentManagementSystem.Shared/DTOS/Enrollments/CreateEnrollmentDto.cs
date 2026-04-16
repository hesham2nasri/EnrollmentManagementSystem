using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace EnrollmentManagementSystem.Shared.DTOS.Enrollments
    {
        public class CreateEnrollmentDto
        {
            public int StudentId { get; set; }
            public int CourseId { get; set; }
        }
    }

