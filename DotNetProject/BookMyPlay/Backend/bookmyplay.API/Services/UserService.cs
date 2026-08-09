using System;
using System.IO;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Helpers;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.AspNetCore.Http;

namespace bookmyplay.API.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordEncoder _passwordEncoder;
        private readonly IVendorSubscriptionRepository _subscriptionRepository;

        public UserService(
            IUserRepository userRepository,
            IPasswordEncoder passwordEncoder,
            IVendorSubscriptionRepository subscriptionRepository)
        {
            _userRepository = userRepository;
            _passwordEncoder = passwordEncoder;
            _subscriptionRepository = subscriptionRepository;
        }

        public async Task<string> RegisterAsync(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            {
                return "Password must be at least 6 characters long";
            }

            var existingEmail = await _userRepository.FindByEmailAsync(request.Email ?? string.Empty);
            if (existingEmail != null)
            {
                return "Email already exists";
            }

            var existingPhone = await _userRepository.FindByPhoneAsync(request.Phone ?? string.Empty);
            if (existingPhone != null)
            {
                return "Phone number already exists";
            }

            string? role = request.Role;
            if (string.IsNullOrWhiteSpace(role) || (!role.Equals("USER", StringComparison.OrdinalIgnoreCase) && !role.Equals("VENDOR", StringComparison.OrdinalIgnoreCase)))
            {
                return "Invalid role selected";
            }

            var user = new User
            {
                FullName = request.FullName ?? string.Empty,
                Email = request.Email ?? string.Empty,
                Password = _passwordEncoder.Encode(request.Password),
                Phone = request.Phone ?? string.Empty,
                Role = role.ToUpper(),
                IsBlocked = false
            };

            await _userRepository.AddAsync(user);

            if ("VENDOR".Equals(user.Role, StringComparison.OrdinalIgnoreCase))
            {
                await CreateFreeTrialSubscriptionAsync(user.Id);
            }

            return "Registration Successful";
        }

        public async Task<User> UpdateProfileAsync(long id, UpdateUserRequest request)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            user.FullName = request.FullName ?? user.FullName;
            user.Phone = request.Phone ?? user.Phone;
            user.ProfilePicture = request.ProfilePicture ?? user.ProfilePicture;
            user.Address = request.Address ?? user.Address;
            user.City = request.City ?? user.City;
            user.BusinessName = request.BusinessName ?? user.BusinessName;
            
            await _userRepository.UpdateAsync(user);
            return user;
        }

        public async Task<string> ChangePasswordAsync(long id, ChangePasswordRequest request)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            if (!_passwordEncoder.Matches(request.OldPassword ?? string.Empty, user.Password))
            {
                return "Incorrect old password";
            }
            user.Password = _passwordEncoder.Encode(request.NewPassword ?? string.Empty);
            await _userRepository.UpdateAsync(user);
            return "Password changed successfully";
        }

        public async Task<User> GetUserByIdAsync(long id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            return user;
        }

        public async Task VerifyForgotPasswordAsync(string email, string enteredCaptcha, string generatedCaptcha)
        {
            var user = await _userRepository.FindByEmailAsync(email);
            if (user == null)
            {
                throw new Exception("No account found with this email.");
            }

            if (generatedCaptcha == null || enteredCaptcha == null
                || !generatedCaptcha.Equals(enteredCaptcha, StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("Invalid Captcha. Please try again.");
            }
            await Task.CompletedTask;
        }

        public async Task ResetPasswordAsync(string email, string newPassword)
        {
            var user = await _userRepository.FindByEmailAsync(email);
            if (user == null)
            {
                throw new Exception("No account found with this email.");
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8)
            {
                throw new Exception("Password must be at least 8 characters long.");
            }

            user.Password = _passwordEncoder.Encode(newPassword);
            await _userRepository.UpdateAsync(user);
        }

        private async Task CreateFreeTrialSubscriptionAsync(long vendorId)
        {
            var trial = new VendorSubscription
            {
                VendorId = vendorId,
                PlanId = 0L,
                Amount = 0.0,
                PaymentDate = DateTime.Now,
                ExpiryDate = DateOnly.FromDateTime(DateTime.Today.AddDays(30)),
                PaymentStatus = "APPROVED",
                TransactionId = "FREE_TRIAL_" + Guid.NewGuid().ToString().Substring(0, 8),
                PlanName = "Free Trial",
                Status = "ACTIVE",
                PlanType = "FREE_TRIAL"
            };
            await _subscriptionRepository.AddAsync(trial);
        }

        public async Task<User> UploadProfileImageAsync(long id, IFormFile file)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            if (file == null || file.Length == 0)
            {
                throw new Exception("File is empty");
            }

            try
            {
                string uploadDirPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "profiles");
                if (!Directory.Exists(uploadDirPath))
                {
                    Directory.CreateDirectory(uploadDirPath);
                }

                string originalFilename = file.FileName;
                string extension = Path.GetExtension(originalFilename);
                string newFilename = $"user-{id}-{Guid.NewGuid()}{extension}";
                string filePath = Path.Combine(uploadDirPath, newFilename);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                string relativeUrl = $"/uploads/profiles/{newFilename}";
                user.ProfilePicture = relativeUrl;
                await _userRepository.UpdateAsync(user);
                return user;
            }
            catch (Exception e)
            {
                throw new Exception("Failed to upload profile image: " + e.Message);
            }
        }
    }
}
