using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookMyPlay.API.Data;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace bookmyplay.API.Repositories
{
    public class PaymentRepository : RepositoryBase<Payment>, IPaymentRepository
    {
        public PaymentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Payment>> FindByBookingIdAsync(long bookingId)
        {
            return await _dbSet.Where(p => p.BookingId == bookingId).ToListAsync();
        }

        public async Task<IEnumerable<Payment>> FindByBookingIdInAsync(IEnumerable<long> bookingIds)
        {
            return await _dbSet.Where(p => bookingIds.Contains(p.BookingId)).ToListAsync();
        }
    }
}
