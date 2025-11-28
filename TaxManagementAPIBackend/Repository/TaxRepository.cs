using Microsoft.EntityFrameworkCore;
using TaxManagementAPIBackend.Models;

namespace TaxManagementAPIBackend.Repository
{
    public class TaxRepository : ITaxRepository
    {
        private readonly AppDbContext _db;

        // ✅ FIXED: Constructor added
        public TaxRepository(AppDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public async Task<Tax> CreateTaxAsync(Tax tax)
        {
            await _db.Taxes.AddAsync(tax);
            await _db.SaveChangesAsync();
            return tax;
        }

        public async Task<bool> DeleteTaxByIdAsync(long id)
        {
            var tax = await _db.Taxes.FindAsync(id);
            if (tax == null) return false;
            _db.Taxes.Remove(tax);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Tax>> GetAllTaxesAsync()
        {
            return await _db.Taxes.ToListAsync();
        }

        public async Task<Tax?> GetTaxByIdAsync(long id)
        {
            return await _db.Taxes.FindAsync(id);
        }

        public async Task<Tax> UpdateTaxAsync(Tax tax)
        {
            _db.Taxes.Update(tax);
            await _db.SaveChangesAsync();
            return tax;
        }
    }
}
