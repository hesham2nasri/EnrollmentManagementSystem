namespace EnrollmentManagementSystem.API.DTOS.Users
{
    public class UpdateUserDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string? Password { get; set; }
    }
}
