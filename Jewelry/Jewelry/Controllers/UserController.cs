using Microsoft.AspNetCore.Mvc;
using Jewelry.Models;

namespace Jewelry.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        // POST: api/User/register
        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            try
            {
                var createdUser = Jewelry.Models.User.RegisterUser(user);
                if (createdUser != null)
                    return Ok(createdUser);
                else
                    return BadRequest(new { error = "Failed to register user." });

            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // POST: api/User/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = Jewelry.Models.User.LoginUser(request.Email, request.Password);
            if (user != null)
                return Ok(user);
            else
                return Unauthorized(new { message = "Invalid email or password" });
        }
    }

    // מחלקה פנימית לדרישת התחברות
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
