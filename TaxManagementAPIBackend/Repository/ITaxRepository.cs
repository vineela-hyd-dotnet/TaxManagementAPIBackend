using TaxManagementAPIBackend.Models;

namespace TaxManagementAPIBackend.Repository
{
    public interface ITaxRepository
    {
        Task<IEnumerable<Tax>> GetAllTaxesAsync();
        Task<Tax?> GetTaxByIdAsync(long id);
        Task<Tax> CreateTaxAsync(Tax tax);
        Task<Tax> UpdateTaxAsync(Tax tax);
        Task<bool> DeleteTaxByIdAsync(long id);
    }
}
