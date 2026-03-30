using Microsoft.EntityFrameworkCore;
using ShanuraPortal.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShanuraPortal.Data.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly ApplicationDbContext _db;
        public AttendanceService(ApplicationDbContext db) => _db = db;

        public Task<List<AttendanceRecord>> GetAllAsync() =>
            _db.AttendanceRecords.OrderByDescending(x => x.Date).ThenBy(x => x.EmployeeName).ToListAsync();

        public Task<AttendanceRecord?> GetByIdAsync(int id) =>
            _db.AttendanceRecords.FindAsync(id).AsTask();

        public async Task AddAsync(AttendanceRecord record)
        {
            _db.AttendanceRecords.Add(record);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(AttendanceRecord record)
        {
            _db.AttendanceRecords.Update(record);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.AttendanceRecords.FindAsync(id);
            if (entity != null)
            {
                _db.AttendanceRecords.Remove(entity);
                await _db.SaveChangesAsync();
            }
        }
    }
}
