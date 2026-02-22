using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthDemo.Controllers
{
    [ApiController]
    [Route("api/secure")]
    public class SecureController : ControllerBase
    {
        // ✅ 1. Authenticated endpoint (any logged-in user)
        [Authorize]
        [HttpGet("user")]
        public IActionResult GetUserData()
        {
            return Ok("Hello, Authenticated User!");
        }

        // ✅ 2. Role-based endpoint (Admin only)
        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public IActionResult GetAdminData()
        {
            return Ok("Hello, Admin Only Access!");
        }
    }
}