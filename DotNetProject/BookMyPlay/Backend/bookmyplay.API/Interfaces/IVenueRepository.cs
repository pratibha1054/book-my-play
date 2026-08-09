using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface IVenueRepository : IRepository<Venue>
    {
        Task<IEnumerable<Venue>> FindByVendorIdAsync(long vendorId);
        Task<IEnumerable<Venue>> SearchVenuesAsync(VenueSearchDTO searchDTO);
    }
}
