namespace EnrollmentManagementSystem.Shared.DTOS.UserRoles
{
    public class UserRoleDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;

        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }
}