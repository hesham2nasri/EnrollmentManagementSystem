using EnrollmentManagementSystem.Services.Interfaces;
using EnrollmentManagementSystem.Shared.DTOS.UserRoles;
using Microsoft.AspNetCore.Mvc;

namespace EnrollmentManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRolesController : ControllerBase
    {
        private readonly IUserRoleService _userRoleService;

        public UserRolesController(IUserRoleService userRoleService)
        {
            _userRoleService = userRoleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userRoles = await _userRoleService.GetAllAsync();
            return Ok(userRoles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userRole = await _userRoleService.GetByIdAsync(id);

            if (userRole == null)
                return NotFound(new { message = "User role not found." });

            return Ok(userRole);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var userRoles = await _userRoleService.GetByUserIdAsync(userId);
            return Ok(userRoles);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserRoleDto dto)
        {
            var createdUserRole = await _userRoleService.CreateAsync(dto);

            if (createdUserRole == null)
                return BadRequest(new
                {
                    message = "Could not assign role. User or role may not exist, or the role is already assigned."
                });

            return CreatedAtAction(nameof(GetById), new { id = createdUserRole.Id }, createdUserRole);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _userRoleService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "User role not found." });

            return Ok(new { message = "User role deleted successfully." });
        }
    }
}