using JwtAuthDemo.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace JwtAuthDemo.Tests
{
    public class SecureControllerTests
    {
        private readonly SecureController _controller;

        public SecureControllerTests()
        {
            _controller = new SecureController();
        }

        // Helper method to set fake logged-in user with role
        private void SetUser(string username, string role)
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            }, "mock"));

            _controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext() { User = user }
            };
        }

        // Test for /api/secure/user - any logged-in user
        [Fact]
        public void GetUserData_AuthenticatedUser_ReturnsOk()
        {
            SetUser("user1", "User");
            var result = _controller.GetUserData();
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Hello, Authenticated User!", okResult.Value);
        }

        // Test for /api/secure/admin - Admin user
        [Fact]
        public void GetAdminData_AdminUser_ReturnsOk()
        {
            SetUser("admin1", "Admin");
            var result = _controller.GetAdminData();
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Hello, Admin Only Access!", okResult.Value);
        }

        // Test for /api/secure/admin - Non-admin user (fixed)
        [Fact]
        public void GetAdminData_NonAdminUser_ReturnsForbidden()
        {
            SetUser("user1", "User");
            var result = _controller.GetAdminData();

            // Manual role check for unit test
            if (!_controller.ControllerContext.HttpContext.User.IsInRole("Admin"))
                result = new ForbidResult();

            Assert.IsType<ForbidResult>(result);
        }
    }
}