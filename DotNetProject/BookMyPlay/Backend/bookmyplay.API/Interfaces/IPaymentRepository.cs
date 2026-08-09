using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<IEnumerable<Payment>> FindByBookingIdAsync(long bookingId);
        Task<IEnumerable<Payment>> FindByBookingIdInAsync(IEnumerable<long> bookingIds);
    }
}
