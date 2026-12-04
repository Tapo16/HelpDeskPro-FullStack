using HelpDeskPro.Core.DTOs.User;
using HelpDeskPro.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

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


        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserRequest req)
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
            catch(InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch(Exception)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while registering the user."
                });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            try
            {
                var user = await _userservice.GetUserByIdAsync(id);

                if(user == null)
                {
                    return NotFound(new
                    {
                        message = "User not found"
                    });
                }

                return Ok(user);
            }
            catch(Exception)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while retrieving the user."
                });
            }
        }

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

    }
}
