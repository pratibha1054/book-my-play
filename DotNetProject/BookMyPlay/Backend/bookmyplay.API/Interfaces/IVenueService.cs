using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Helpers;
using bookmyplay.API.Models;
using Microsoft.AspNetCore.Http;

namespace bookmyplay.API.Interfaces
{
    public interface IVenueService
    {
        Task<string> AddVenueAsync(AddVenueRequest request, IFormFile[] images, int coverIndex);
        Task<IEnumerable<Venue>> GetAllVenuesAsync();
        Task<IEnumerable<Venue>> GetVendorVenuesAsync(long vendorId);
        Task<Venue> GetVenueByIdAsync(long id);
        Task<PagedResult<Venue>> SearchVenuesAsync(VenueSearchDTO searchDTO, int page, int size);
        Task<string> UpdateVenueAsync(long id, AddVenueRequest request);
        Task<string> DeleteVenueAsync(long id);
    }
}
