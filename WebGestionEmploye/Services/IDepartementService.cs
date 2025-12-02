using Models;

namespace Services
{
    public interface IDepartementService
    {
        Task<IEnumerable<Departement>> GetAllAsync();
        Task<Departement?> GetByIdAsync(int id);
        Task<Departement> CreateAsync(Departement departement);
        Task<Departement> UpdateAsync(Departement departement);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<Departement>> GetPagedAsync(int pageNumber, int pageSize);
        Task<int> GetTotalCountAsync();
        Task<int> GetActiveCountAsync();
    }
}