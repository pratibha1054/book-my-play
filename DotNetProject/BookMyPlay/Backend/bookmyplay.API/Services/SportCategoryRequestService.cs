using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Services
{
    public class SportCategoryRequestService : ISportCategoryRequestService
    {
        private readonly ISportCategoryRequestRepository _requestRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly INotificationRepository _notificationRepository;

        public SportCategoryRequestService(
            ISportCategoryRequestRepository requestRepository,
            ICategoryRepository categoryRepository,
            INotificationRepository notificationRepository)
        {
            _requestRepository = requestRepository;
            _categoryRepository = categoryRepository;
            _notificationRepository = notificationRepository;
        }

        public async Task<SportCategoryRequest> CreateRequestAsync(long vendorId, SportCategoryRequestDto requestDto)
        {
            if (string.IsNullOrWhiteSpace(requestDto.SportName))
            {
                throw new Exception("Sport name is required.");
            }

            var sportName = requestDto.SportName.Trim();

            // 1. Check if category already exists
            var existingCategory = await _categoryRepository.FindByCategoryNameIgnoreCaseAsync(sportName);
            if (existingCategory != null)
            {
                throw new Exception("This sport category already exists in the approved categories.");
            }

            // 2. Check if a duplicate request already exists
            var existingRequest = await _requestRepository.FindBySportNameIgnoreCaseAsync(sportName);
            if (existingRequest != null)
            {
                throw new Exception($"A category request for this sport already exists with status: {existingRequest.Status}");
            }

            var request = new SportCategoryRequest
            {
                SportName = sportName,
                Description = requestDto.Description,
                RequestedByVendorId = vendorId,
                Status = "PENDING",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await _requestRepository.AddAsync(request);
            return request;
        }

        public async Task<IEnumerable<SportCategoryRequest>> GetRequestsByVendorAsync(long vendorId)
        {
            return await _requestRepository.FindByRequestedByVendorIdOrderByCreatedAtDescAsync(vendorId);
        }

        public async Task<IEnumerable<SportCategoryRequest>> GetPendingRequestsAsync()
        {
            return await _requestRepository.FindByStatusOrderByCreatedAtDescAsync("PENDING");
        }

        public async Task<SportCategoryRequest> ApproveRequestAsync(long id)
        {
            var request = await _requestRepository.GetByIdAsync(id);
            if (request == null)
            {
                throw new Exception("Sport category request not found");
            }

            if (!"PENDING".Equals(request.Status, StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception($"Request has already been processed: {request.Status}");
            }

            // 1. Update status
            request.Status = "APPROVED";
            request.UpdatedAt = DateTime.Now;
            await _requestRepository.UpdateAsync(request);

            // 2. Automatically create new Category if not already present
            var existingCategory = await _categoryRepository.FindByCategoryNameIgnoreCaseAsync(request.SportName);
            if (existingCategory == null)
            {
                var category = new Category
                {
                    CategoryName = request.SportName,
                    Description = request.Description,
                    Icon = "FaFutbol" // default icon
                };
                await _categoryRepository.AddAsync(category);
            }

            // 3. Send Notification to Vendor
            var notification = new Notification
            {
                UserId = request.RequestedByVendorId,
                Title = "Sport Request Approved",
                Message = $"Your sport category request '{request.SportName}' has been approved.",
                Type = "SYSTEM",
                Status = "UNREAD",
                CreatedAt = DateTime.Now
            };
            await _notificationRepository.AddAsync(notification);

            return request;
        }

        public async Task<SportCategoryRequest> RejectRequestAsync(long id)
        {
            var request = await _requestRepository.GetByIdAsync(id);
            if (request == null)
            {
                throw new Exception("Sport category request not found");
            }

            if (!"PENDING".Equals(request.Status, StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception($"Request has already been processed: {request.Status}");
            }

            // 1. Update status
            request.Status = "REJECTED";
            request.UpdatedAt = DateTime.Now;
            await _requestRepository.UpdateAsync(request);

            // 2. Send Notification to Vendor
            var notification = new Notification
            {
                UserId = request.RequestedByVendorId,
                Title = "Sport Request Rejected",
                Message = "Your sport category request has been rejected.",
                Type = "SYSTEM",
                Status = "UNREAD",
                CreatedAt = DateTime.Now
            };
            await _notificationRepository.AddAsync(notification);

            return request;
        }
    }
}
