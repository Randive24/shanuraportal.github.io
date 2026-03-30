using Microsoft.EntityFrameworkCore;
using ShanuraPortal.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShanuraPortal.Data.Services
{
    public class JobLogService : IJobLogService
    {
        private readonly ApplicationDbContext _db;
        public JobLogService(ApplicationDbContext db) => _db = db;

        public Task<List<JobLog>> GetAllAsync() =>
            _db.JobLogs.OrderByDescending(x => x.Date).ToListAsync();

        public Task<JobLog?> GetByIdAsync(int id) =>
            _db.JobLogs.FindAsync(id).AsTask();

        public async Task AddAsync(JobLog jobLog)
        {
            _db.JobLogs.Add(jobLog);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(JobLog jobLog)
        {
            _db.JobLogs.Update(jobLog);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.JobLogs.FindAsync(id);
            if (entity != null)
            {
                _db.JobLogs.Remove(entity);
                await _db.SaveChangesAsync();
            }
        }
    }
}
