using Models;

namespace Services
{
    public interface IEmployeService
    {
        Task<IEnumerable<Employe>> GetAllEmployesAsync();
        Task<Employe?> GetEmployeByIdAsync(int id);
        Task<Employe> CreateEmployeAsync(Employe employe);
        Task<Employe> UpdateEmployeAsync(Employe employe);
        Task<bool> DeleteEmployeAsync(int id);
        Task<bool> ArchiveEmployeAsync(int id);
        Task<IEnumerable<Employe>> SearchEmployesAsync(string? numero, int? departementId, bool? isActive);
        Task<PagedResult<Employe>> GetPagedEmployesAsync(int pageNumber, int pageSize, string? numero, int? departementId, bool? isActive);
        Task<int> GetTotalCountAsync();
        Task<int> GetActiveCountAsync();
    }
}
