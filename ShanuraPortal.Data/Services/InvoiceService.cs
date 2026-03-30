using Microsoft.EntityFrameworkCore;
using ShanuraPortal.Core.Entities;

namespace ShanuraPortal.Data.Services
{
    public interface IInvoiceService
    {
        Task<List<Invoice>> GetAllAsync();
        Task<Invoice?> GetByIdAsync(int id);
        Task<Invoice> AddAsync(Invoice invoice);
        Task<Invoice> UpdateAsync(Invoice invoice);
        Task DeleteAsync(int id);
        Task<string> GenerateNextInvoiceNumberAsync();
    }

    public class InvoiceService : IInvoiceService
    {
        private readonly ApplicationDbContext _context;

        public InvoiceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Invoice>> GetAllAsync()
        {
            return await _context.Invoices
                .Include(i => i.Customer)
                .OrderByDescending(i => i.Date)
                .ThenByDescending(i => i.Id)
                .ToListAsync();
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            return await _context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.Charges)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Invoice> AddAsync(Invoice invoice)
        {
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task<Invoice> UpdateAsync(Invoice invoice)
        {
            // Remove old charges that are no longer present
            var existingInvoice = await _context.Invoices
                .Include(i => i.Charges)
                .FirstOrDefaultAsync(i => i.Id == invoice.Id);

            if (existingInvoice != null)
            {
                _context.Entry(existingInvoice).CurrentValues.SetValues(invoice);

                // Update charges
                foreach (var charge in invoice.Charges)
                {
                    if (charge.Id == 0) existingInvoice.Charges.Add(charge);
                    else
                    {
                        var existCharge = existingInvoice.Charges.FirstOrDefault(c => c.Id == charge.Id);
                        if (existCharge != null) _context.Entry(existCharge).CurrentValues.SetValues(charge);
                    }
                }

                // Remove deleted charges
                var currentChargeIds = invoice.Charges.Select(c => c.Id).ToList();
                var deletedCharges = existingInvoice.Charges.Where(c => !currentChargeIds.Contains(c.Id) && c.Id != 0).ToList();
                _context.InvoiceCharges.RemoveRange(deletedCharges);

                await _context.SaveChangesAsync();
                return existingInvoice;
            }
            return invoice;
        }

        public async Task DeleteAsync(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice != null)
            {
                _context.Invoices.Remove(invoice);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<string> GenerateNextInvoiceNumberAsync()
        {
            var yearBase = $"ISF / {DateTime.Now:yy}";
            var count = await _context.Invoices.CountAsync(i => i.InvoiceNo.StartsWith(yearBase)) + 1;
            return $"{yearBase} / {count:D4}"; // e.g. ISF / 26 / 0001
        }
    }
}
