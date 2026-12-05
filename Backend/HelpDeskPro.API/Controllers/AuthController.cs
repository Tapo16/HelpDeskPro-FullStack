
using HelpDeskPro.Core.DTOs.User;
using HelpDeskPro.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskPro.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest req)
        {
            try
            {
                var result = await _userService.LoginUserAsync(req);

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return Unauthorized(new
                {
                    message = ex.Message
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred during login."
                });
            }
        }
        //yes it is done
    }
}
