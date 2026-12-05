
using HelpDeskPro.Core.DTOs.User;
using HelpDeskPro.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HelpDeskPro.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userservice;

        public UserController(IUserService userservice)
        {
            _userservice = userservice;
        }

        // ==========================================
        // 1. REGISTER USER
        // ==========================================

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser(
            [FromBody] RegisterUserRequest req)
        {
            try
            {
                var res = await _userservice.RegisterUserAsync(req);

                return CreatedAtAction(
                    nameof(GetUserById),
                    new { id = res.UserId },
                    res
                );
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while registering the user."
                });
            }
        }

        // ==========================================
        // 2. GET USER BY ID
        // ==========================================

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            try
            {
                var user = await _userservice.GetUserByIdAsync(id);

                if (user == null)
                {
                    return NotFound(new
                    {
                        message = "User not found"
                    });
                }

                return Ok(user);
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while retrieving the user."
                });
            }
        }

        // ==========================================
        // 3. GET ALL USERS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _userservice.GetAllUsersAsync();

                return Ok(users);
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while retrieving users."
                });
            }
        }

        // ==========================================
        // 4. UPDATE USER
        // ==========================================

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateUser(
            [FromRoute] int id,
            [FromBody] UpdateUserRequest req)
        {
            try
            {
                var result = await _userservice.UpdateUserAsync(id, req);

                if (!result)
                {
                    return NotFound(new
                    {
                        message = "User not found"
                    });
                }

                return Ok(new
                {
                    message = "Successfully updated"
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while updating the user."
                });
            }
        }

        // ==========================================
        // 5. DEACTIVATE USER
        // ==========================================

        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateUser(
            [FromRoute] int id)
        {
            try
            {
                var result = await _userservice.DeactivateUserAsync(id);

                if (!result)
                {
                    return NotFound(new
                    {
                        message = "User not found"
                    });
                }

                return Ok(new
                {
                    message = "Successfully deactivated user"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while deactivating the user."
                });
            }
        }

        // ==========================================
        // 6. RBAC - ADMIN ONLY
        // ==========================================

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-test")]
        public IActionResult AdminTest()
        {
            return Ok("Welcome Admin!");
        }

        // ==========================================
        // 7. RBAC - SUPPORT AGENT ONLY
        // ==========================================

        [Authorize(Roles = "Support Agent")]
        [HttpGet("agent-test")]
        public IActionResult AgentTest()
        {
            return Ok("Welcome Support Agent!");
        }

        // ==========================================
        // 8. RBAC - EMPLOYEE ONLY
        // ==========================================

        [Authorize(Roles = "Employee")]
        [HttpGet("employee-test")]
        public IActionResult EmployeeTest()
        {
            return Ok("Welcome Employee!");
        }
    }
}
