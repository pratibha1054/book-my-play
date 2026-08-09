using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface ISportCategoryRequestService
    {
        Task<SportCategoryRequest> CreateRequestAsync(long vendorId, SportCategoryRequestDto requestDto);
        Task<IEnumerable<SportCategoryRequest>> GetRequestsByVendorAsync(long vendorId);
        Task<IEnumerable<SportCategoryRequest>> GetPendingRequestsAsync();
        Task<SportCategoryRequest> ApproveRequestAsync(long id);
        Task<SportCategoryRequest> RejectRequestAsync(long id);
    }
}
