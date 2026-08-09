using System.Threading.Tasks;
using bookmyplay.API.DTOs;

namespace bookmyplay.API.Interfaces
{
    public interface IVendorService
    {
        Task<VendorStatsResponse> GetVendorStatsAsync(long vendorId);
    }
}
