using Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Services.Impl
{
    public class EmployeService : IEmployeService
    {
        private readonly GesEmpDbContext _context;

        public EmployeService(GesEmpDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employe>> GetAllEmployesAsync()
        {
            return await _context.Employes!
                .Include(e => e.Departement)
                .OrderByDescending(e => e.Id)
                .ToListAsync();
        }

        public async Task<Employe?> GetEmployeByIdAsync(int id)
        {
            return await _context.Employes!
                .Include(e => e.Departement)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Employe> CreateEmployeAsync(Employe employe)
        {
            _context.Employes!.Add(employe);
            await _context.SaveChangesAsync();
            return employe;
        }

        public async Task<Employe> UpdateEmployeAsync(Employe employe)
        {
            _context.Employes!.Update(employe);
            await _context.SaveChangesAsync();
            return employe;
        }

        public async Task<bool> DeleteEmployeAsync(int id)
        {
            var employe = await _context.Employes!.FindAsync(id);
            if (employe == null)
                return false;

            _context.Employes.Remove(employe);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ArchiveEmployeAsync(int id)
        {
            var employe = await _context.Employes!.FindAsync(id);
            if (employe == null)
                return false;

            employe.IsActive = !employe.IsActive;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Employe>> SearchEmployesAsync(string? numero, int? departementId, bool? isActive)
        {
            var query = _context.Employes!
                .Include(e => e.Departement)
                .AsQueryable();

            if (!string.IsNullOrEmpty(numero))
            {
                query = query.Where(e => e.Numero.Contains(numero) || 
                                        e.NomPrenom.Contains(numero) || 
                                        e.Telephone!.Contains(numero));
            }

            if (departementId.HasValue && departementId.Value > 0)
            {
                query = query.Where(e => e.DepartementId == departementId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(e => e.IsActive == isActive.Value);
            }

            return await query.OrderByDescending(e => e.Id).ToListAsync();
        }

        public async Task<PagedResult<Employe>> GetPagedEmployesAsync(int pageNumber, int pageSize, string? numero, int? departementId, bool? isActive)
        {
            var query = _context.Employes!
                .Include(e => e.Departement)
                .AsQueryable();

            if (!string.IsNullOrEmpty(numero))
            {
                query = query.Where(e => e.Numero.Contains(numero) || 
                                        e.NomPrenom.Contains(numero) || 
                                        (e.Telephone != null && e.Telephone.Contains(numero)));
            }

            if (departementId.HasValue && departementId.Value > 0)
            {
                query = query.Where(e => e.DepartementId == departementId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(e => e.IsActive == isActive.Value);
            }

            var totalCount = await query.CountAsync();
            
            var items = await query
                .OrderByDescending(e => e.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Employe>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Employes!.CountAsync();
        }

        public async Task<int> GetActiveCountAsync()
        {
            return await _context.Employes!.Where(e => e.IsActive).CountAsync();
        }
    }
}
