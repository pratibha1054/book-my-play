using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookMyPlay.API.Data;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace bookmyplay.API.Repositories
{
    public class VendorSubscriptionRepository : RepositoryBase<VendorSubscription>, IVendorSubscriptionRepository
    {
        public VendorSubscriptionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<VendorSubscription>> FindByVendorIdAsync(long vendorId)
        {
            return await _dbSet.Where(vs => vs.VendorId == vendorId).ToListAsync();
        }

        public async Task<IEnumerable<VendorSubscription>> FindByPaymentStatusAsync(string paymentStatus)
        {
            return await _dbSet.Where(vs => vs.PaymentStatus == paymentStatus).ToListAsync();
        }
    }
}
