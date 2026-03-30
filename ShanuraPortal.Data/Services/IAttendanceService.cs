using ShanuraPortal.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShanuraPortal.Data.Services
{
    public interface IAttendanceService
    {
        Task<List<AttendanceRecord>> GetAllAsync();
        Task<AttendanceRecord?> GetByIdAsync(int id);
        Task AddAsync(AttendanceRecord record);
        Task UpdateAsync(AttendanceRecord record);
        Task DeleteAsync(int id);
    }
}
