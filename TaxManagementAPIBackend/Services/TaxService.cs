using TaxManagementAPIBackend.Models;
using TaxManagementAPIBackend.Repository;

namespace TaxManagementAPIBackend.Services
{
    public class TaxService:ITaxService
    {
        private readonly ITaxRepository _repo;
        public TaxService(ITaxRepository repo)
        {
            _repo = repo;
        }
        public async Task<Tax> CreateTax(TaxViewModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var tax = new Tax
            {
                FormType = model.FormType ?? "",
                FilingDate = model.FilingDate ?? DateTime.UtcNow,  
                TotalTaxAmount = model.TotalTaxAmount,
                UserId = model.UserId
            };

            return await _repo.CreateTaxAsync(tax);
        }

        public async Task<bool> DeleteTaxById(long id)
        {
            return await _repo.DeleteTaxByIdAsync(id);
        }

        public async Task<IEnumerable<Tax>> GetAllTaxes()
        {
            return await _repo.GetAllTaxesAsync();
        }

        public async Task<Tax?> GetTaxById(long id)
        {
           return await _repo.GetTaxByIdAsync(id);
        }

        public async  Task<Tax?> UpdateTax(TaxViewModel model)
        {
            if (model.TaxFormId == null) return null;
            var existing = await _repo.GetTaxByIdAsync(model.TaxFormId.Value);
            if (existing == null) return null;

            existing.FormType = model.FormType;
            existing.FilingDate = (DateTime)model.FilingDate;
            existing.TotalTaxAmount = model.TotalTaxAmount;
            existing.UserId = model.UserId;

            return await _repo.UpdateTaxAsync(existing);
        }
    }
}
