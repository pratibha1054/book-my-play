using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationController(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetAllNotifications(long userId)
        {
            var notifications = await _notificationRepository.FindByUserIdOrderByCreatedAtDescAsync(userId);
            return Ok(notifications);
        }

        [HttpGet("unread/{userId}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetUnreadNotifications(long userId)
        {
            var notifications = await _notificationRepository.FindByUserIdAndStatusOrderByCreatedAtDescAsync(userId, "UNREAD");
            return Ok(notifications);
        }

        [HttpPut("read/{id}")]
        public async Task<IActionResult> MarkAsRead(long id)
        {
            var notification = await _notificationRepository.GetByIdAsync(id);
            if (notification == null)
            {
                return NotFound("Notification not found");
            }
            notification.Status = "READ";
            notification.ReadAt = DateTime.Now;
            await _notificationRepository.UpdateAsync(notification);
            return Ok("Notification marked as read");
        }

        [HttpPut("read-all/{userId}")]
        public async Task<IActionResult> MarkAllAsRead(long userId)
        {
            var unread = (await _notificationRepository.FindByUserIdAndStatusOrderByCreatedAtDescAsync(userId, "UNREAD")).ToList();
            foreach (var n in unread)
            {
                n.Status = "READ";
                n.ReadAt = DateTime.Now;
                await _notificationRepository.UpdateAsync(n);
            }
            return Ok("All notifications marked as read");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(long id)
        {
            var notification = await _notificationRepository.GetByIdAsync(id);
            if (notification != null)
            {
                await _notificationRepository.DeleteAsync(notification);
            }
            return Ok("Notification deleted");
        }

        [HttpPost("send")]
        public async Task<ActionResult<Notification>> SendNotification([FromBody] Notification notification)
        {
            if (notification == null)
            {
                return BadRequest("Notification data is null.");
            }
            notification.CreatedAt = DateTime.Now;
            await _notificationRepository.AddAsync(notification);
            return Ok(notification);
        }
    }
}
