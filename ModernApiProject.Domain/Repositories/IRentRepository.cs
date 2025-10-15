using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProject.Domain.Entities;

namespace ModernApiProject.Domain.Repositories
{
    public interface IRentRepository
    {
        Task<Rent> GetByIdAsync(int rentID);
        Task<IEnumerable<Rent>> GetAllAsync();
        Task AddAsync(Rent rent);
        Task UpdateAsync(Rent rent);
        Task DeleteAsync(int rentID);
    }
}