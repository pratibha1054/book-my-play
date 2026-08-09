using System;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Helpers;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordEncoder _passwordEncoder;
        private readonly IJwtService _jwtService;

        public AuthController(
            IUserService userService,
            IUserRepository userRepository,
            IPasswordEncoder passwordEncoder,
            IJwtService jwtService)
        {
            _userService = userService;
            _userRepository = userRepository;
            _passwordEncoder = passwordEncoder;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.RegisterAsync(request);
            if ("Registration Successful".Equals(result, StringComparison.OrdinalIgnoreCase))
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userRepository.FindByEmailAsync(request.Email ?? string.Empty);
            if (user == null)
            {
                return BadRequest("User Not Found");
            }

            if (user.IsBlocked == true)
            {
                return BadRequest("Your account has been blocked by the Administrator.");
            }

            if (!_passwordEncoder.Matches(request.Password ?? string.Empty, user.Password))
            {
                return BadRequest("Invalid Password");
            }

            var token = _jwtService.GenerateToken(user);

            var response = new LoginResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                ProfilePicture = user.ProfilePicture,
                Address = user.Address,
                City = user.City,
                Token = token
            };

            return Ok(response);
        }

        [HttpPost("verify-forgot-password")]
        public async Task<IActionResult> VerifyForgotPassword([FromBody] VerifyForgotPasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _userService.VerifyForgotPasswordAsync(request.Email ?? string.Empty, request.EnteredCaptcha ?? string.Empty, request.GeneratedCaptcha ?? string.Empty);
                return Ok("Verification successful");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _userService.ResetPasswordAsync(request.Email ?? string.Empty, request.NewPassword ?? string.Empty);
                return Ok("Password changed successfully.");
            }
            catch (Exception e) {
                return BadRequest(e.Message);
            }
        }
    }
}
