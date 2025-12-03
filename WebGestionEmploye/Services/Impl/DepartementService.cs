using Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Services
{
    public class DepartementService : IDepartementService
    {
        private readonly GesEmpDbContext _context;

        public DepartementService(GesEmpDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Departement>> GetAllAsync()
        {
            return await _context.Departements!
                .Include(d => d.Employes)
                .OrderByDescending(d => d.DateCreation)
                .ToListAsync();
        }

        public async Task<Departement?> GetByIdAsync(int id)
        {
            return await _context.Departements!.FindAsync(id);
        }

        public async Task<Departement> CreateAsync(Departement departement)
        {
            _context.Departements!.Add(departement);
            await _context.SaveChangesAsync();
            return departement;
        }

        public async Task<Departement> UpdateAsync(Departement departement)
        {
            _context.Departements!.Update(departement);
            await _context.SaveChangesAsync();
            return departement;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var departement = await _context.Departements!.FindAsync(id);
            if (departement == null)
                return false;

            _context.Departements.Remove(departement);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PagedResult<Departement>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Departements!
                .Include(d => d.Employes)
                .AsQueryable();
            var totalCount = await query.CountAsync();
            
            var items = await query
                .OrderByDescending(d => d.DateCreation)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Departement>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Departements!.CountAsync();
        }

        public async Task<int> GetActiveCountAsync()
        {
            return await _context.Departements!.Where(d => d.IsActive).CountAsync();
        }
    }
}