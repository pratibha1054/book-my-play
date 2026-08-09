using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using bookmyplay.API.DTOs;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api")]
    public class SportCategoryRequestController : ControllerBase
    {
        private readonly ISportCategoryRequestService _requestService;
        private readonly IUserRepository _userRepository;

        public SportCategoryRequestController(
            ISportCategoryRequestService requestService,
            IUserRepository userRepository)
        {
            _requestService = requestService;
            _userRepository = userRepository;
        }

        [HttpPost("vendor/sport-requests")]
        public async Task<IActionResult> CreateRequest([FromQuery] long vendorId, [FromBody] SportCategoryRequestDto requestDto)
        {
            var user = await _userRepository.GetByIdAsync(vendorId);
            if (user == null || !"VENDOR".Equals(user.Role, StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(403, "Only vendors are authorized to create category requests.");
            }
            try
            {
                var request = await _requestService.CreateRequestAsync(vendorId, requestDto);
                return Ok(request);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("vendor/sport-requests")]
        public async Task<IActionResult> GetRequestsByVendor([FromQuery] long vendorId)
        {
            var user = await _userRepository.GetByIdAsync(vendorId);
            if (user == null || !"VENDOR".Equals(user.Role, StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(403, "Only vendors are authorized to view category requests.");
            }
            try
            {
                var requests = await _requestService.GetRequestsByVendorAsync(vendorId);
                return Ok(requests);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("admin/sport-requests")]
        public async Task<IActionResult> GetPendingRequests([FromQuery] long adminId)
        {
            var user = await _userRepository.GetByIdAsync(adminId);
            if (user == null || !"ADMIN".Equals(user.Role, StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(403, "Only administrators are authorized to view pending category requests.");
            }
            try
            {
                var requests = await _requestService.GetPendingRequestsAsync();
                return Ok(requests);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("admin/sport-requests/{id}/approve")]
        public async Task<IActionResult> ApproveRequest(long id, [FromQuery] long adminId)
        {
            var user = await _userRepository.GetByIdAsync(adminId);
            if (user == null || !"ADMIN".Equals(user.Role, StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(403, "Only administrators are authorized to approve category requests.");
            }
            try
            {
                var request = await _requestService.ApproveRequestAsync(id);
                return Ok(request);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("admin/sport-requests/{id}/reject")]
        public async Task<IActionResult> RejectRequest(long id, [FromQuery] long adminId)
        {
            var user = await _userRepository.GetByIdAsync(adminId);
            if (user == null || !"ADMIN".Equals(user.Role, StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(403, "Only administrators are authorized to reject category requests.");
            }
            try
            {
                var request = await _requestService.RejectRequestAsync(id);
                return Ok(request);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
