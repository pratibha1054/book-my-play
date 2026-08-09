using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface IVendorSubscriptionRepository : IRepository<VendorSubscription>
    {
        Task<IEnumerable<VendorSubscription>> FindByVendorIdAsync(long vendorId);
        Task<IEnumerable<VendorSubscription>> FindByPaymentStatusAsync(string paymentStatus);
    }
}
