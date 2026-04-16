using EnrollmentManagementSystem.Services.Interfaces;
using EnrollmentManagementSystem.Shared.DTOS.Roles;
using Microsoft.AspNetCore.Mvc;

namespace EnrollmentManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _roleService.GetAllAsync();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var role = await _roleService.GetByIdAsync(id);

            if (role == null)
                return NotFound(new { message = "Role not found." });

            return Ok(role);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRoleDto dto)
        {
            var createdRole = await _roleService.CreateAsync(dto);

            if (createdRole == null)
                return BadRequest(new { message = "Role already exists." });

            return CreatedAtAction(nameof(GetById), new { id = createdRole.Id }, createdRole);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateRoleDto dto)
        {
            var updated = await _roleService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new { message = "Role not found." });

            return Ok(new { message = "Role updated successfully." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _roleService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Role not found." });

            return Ok(new { message = "Role deleted successfully." });
        }
    }
}