using Microsoft.EntityFrameworkCore;
using ShanuraPortal.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShanuraPortal.Data.Services
{
    public class IouService : IIouService
    {
        private readonly ApplicationDbContext _db;
        public IouService(ApplicationDbContext db) => _db = db;

        public Task<List<IouRequest>> GetAllAsync() =>
            _db.IouRequests.OrderByDescending(x => x.RequestedDate).ToListAsync();

        public Task<IouRequest?> GetByIdAsync(int id) =>
            _db.IouRequests.FindAsync(id).AsTask();

        public async Task AddAsync(IouRequest request)
        {
            _db.IouRequests.Add(request);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(IouRequest request)
        {
            _db.IouRequests.Update(request);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.IouRequests.FindAsync(id);
            if (entity != null)
            {
                _db.IouRequests.Remove(entity);
                await _db.SaveChangesAsync();
            }
        }
    }
}
