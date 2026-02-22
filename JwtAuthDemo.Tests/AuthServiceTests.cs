using JwtAuthDemo.Models;
using JwtAuthDemo.Services;
using Xunit;

namespace JwtAuthDemo.Tests
{
    public class AuthServiceTests
    {
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _authService = new AuthService();
        }

        [Fact]
        public void Authenticate_ValidAdmin_ReturnsToken()
        {
            // Arrange
            var login = new LoginModel
            {
                Username = "admin1",
                Password = "1234"
            };

            // Act
            var token = _authService.Authenticate(login);

            // Assert
            Assert.NotNull(token);
            Assert.IsType<string>(token);
        }

        [Fact]
        public void Authenticate_InvalidUser_ReturnsNull()
        {
            // Arrange
            var login = new LoginModel
            {
                Username = "wronguser",
                Password = "wrongpass"
            };

            // Act
            var token = _authService.Authenticate(login);

            // Assert
            Assert.Null(token);
        }
    }
}