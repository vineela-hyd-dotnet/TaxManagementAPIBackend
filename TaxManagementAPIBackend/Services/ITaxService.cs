using TaxManagementAPIBackend.Models;

namespace TaxManagementAPIBackend.Services
{
    public interface ITaxService
    {
        Task<IEnumerable<Tax>> GetAllTaxes();
        Task<Tax?> GetTaxById(long id);
        Task<Tax> CreateTax(TaxViewModel model);
        Task<Tax?> UpdateTax(TaxViewModel model);
        Task<bool> DeleteTaxById(long id);
    }
}
