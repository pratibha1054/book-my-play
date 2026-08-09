using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface ISportCategoryRequestRepository : IRepository<SportCategoryRequest>
    {
        Task<IEnumerable<SportCategoryRequest>> FindByRequestedByVendorIdOrderByCreatedAtDescAsync(long requestedByVendorId);
        Task<IEnumerable<SportCategoryRequest>> FindByStatusOrderByCreatedAtDescAsync(string status);
        Task<SportCategoryRequest?> FindBySportNameIgnoreCaseAsync(string sportName);
    }
}
