using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrollmentManagementSystem.DataAccess.Entities
{
    public class Enrollment
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public int CourseId { get; set; }

        public DateTime EnrolledAt { get; set; }
        public string Status { get; set; } = "Active";

        public User? Student { get; set; }
        public Course? Course { get; set; }
    }
}
