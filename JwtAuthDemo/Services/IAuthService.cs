using JwtAuthDemo.Models;
using Microsoft.AspNetCore.Identity.Data;

namespace JwtAuthDemo.Services
{
    public interface IAuthService
    {
        string? Authenticate(LoginModel login);
    }
}