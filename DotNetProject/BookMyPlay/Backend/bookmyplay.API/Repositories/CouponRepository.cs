using System.Threading.Tasks;
using BookMyPlay.API.Data;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace bookmyplay.API.Repositories
{
    public class CouponRepository : RepositoryBase<Coupon>, ICouponRepository
    {
        public CouponRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Coupon?> FindByCouponCodeAsync(string couponCode)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.CouponCode == couponCode);
        }
    }
}
