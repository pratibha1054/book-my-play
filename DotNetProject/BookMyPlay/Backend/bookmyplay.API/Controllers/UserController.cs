using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using bookmyplay.API.DTOs;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile([FromQuery] long userId)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(userId);
                return Ok(user);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfileQuery([FromQuery] long userId, [FromBody] UpdateUserRequest request)
        {
            try
            {
                var updatedUser = await _userService.UpdateProfileAsync(userId, request);
                return Ok(updatedUser);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePasswordQuery([FromQuery] long userId, [FromBody] ChangePasswordRequest request)
        {
            try
            {
                var result = await _userService.ChangePasswordAsync(userId, request);
                if ("Password changed successfully".Equals(result))
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{id}/profile")]
        public async Task<IActionResult> UpdateProfile(long id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                var updatedUser = await _userService.UpdateProfileAsync(id, request);
                return Ok(updatedUser);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{id}/change-password")]
        public async Task<IActionResult> ChangePassword(long id, [FromBody] ChangePasswordRequest request)
        {
            try
            {
                var result = await _userService.ChangePasswordAsync(id, request);
                if ("Password changed successfully".Equals(result))
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost("{id}/upload-image")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadProfileImage(long id, IFormFile image)
        {
            try
            {
                var updatedUser = await _userService.UploadProfileImageAsync(id, image);
                return Ok(updatedUser);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost("upload-image")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadProfileImageQuery(
            [FromForm(Name = "userId")] long? formUserId,
            [FromQuery(Name = "userId")] long? queryUserId,
            IFormFile image)
        {
            long userId = formUserId ?? queryUserId ?? 0;
            if (userId == 0)
            {
                return BadRequest("UserId is required.");
            }
            try
            {
                var updatedUser = await _userService.UploadProfileImageAsync(userId, image);
                return Ok(updatedUser);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
