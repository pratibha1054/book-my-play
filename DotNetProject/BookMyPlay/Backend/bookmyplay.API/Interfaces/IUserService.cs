using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Models;
using Microsoft.AspNetCore.Http;

namespace bookmyplay.API.Interfaces
{
    public interface IUserService
    {
        Task<string> RegisterAsync(RegisterRequest request);
        Task<User> UpdateProfileAsync(long id, UpdateUserRequest request);
        Task<string> ChangePasswordAsync(long id, ChangePasswordRequest request);
        Task<User> GetUserByIdAsync(long id);
        Task VerifyForgotPasswordAsync(string email, string enteredCaptcha, string generatedCaptcha);
        Task ResetPasswordAsync(string email, string newPassword);
        Task<User> UploadProfileImageAsync(long id, IFormFile file);
    }
}
