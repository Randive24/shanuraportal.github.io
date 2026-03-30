using ShanuraPortal.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShanuraPortal.Data.Services
{
    public interface IIouService
    {
        Task<List<IouRequest>> GetAllAsync();
        Task<IouRequest?> GetByIdAsync(int id);
        Task AddAsync(IouRequest request);
        Task UpdateAsync(IouRequest request);
        Task DeleteAsync(int id);
    }
}
