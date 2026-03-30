using ShanuraPortal.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShanuraPortal.Data.Services
{
    public interface IJobLogService
    {
        Task<List<JobLog>> GetAllAsync();
        Task<JobLog?> GetByIdAsync(int id);
        Task AddAsync(JobLog jobLog);
        Task UpdateAsync(JobLog jobLog);
        Task DeleteAsync(int id);
    }
}
