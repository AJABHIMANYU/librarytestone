using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;
using ModernApiProject.Infrastructure;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class RentRepository : IRentRepository
    {
        private readonly ApplicationDbContext _context;

        public RentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Rent> GetByIdAsync(int rentID)
        {
            return await _context.Rents.FindAsync(rentID);
        }

        public async Task<IEnumerable<Rent>> GetAllAsync()
        {
            return await _context.Rents.ToListAsync();
        }

        public async Task AddAsync(Rent rent)
        {
            await _context.Rents.AddAsync(rent);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Rent rent)
        {
            _context.Rents.Update(rent);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int rentID)
        {
            var rent = await GetByIdAsync(rentID);
            if (rent != null)
            {
                _context.Rents.Remove(rent);
                await _context.SaveChangesAsync();
            }
        }
    }
}