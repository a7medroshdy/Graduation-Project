using Graduation_Project.Data;
using Graduation_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Graduation_Project.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDBContext _context;
        private readonly DbSet<T> _dbset;

        public Repository(ApplicationDBContext context)
        {
            _context = context;
            _dbset = context.Set<T>();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbset.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int Id)
        {
            var keyProperty = _context.Model
                         .FindEntityType(typeof(T))
                         .FindPrimaryKey()
                         .Properties
                         .FirstOrDefault();

            return await _dbset.FirstOrDefaultAsync(e => EF.Property<int>(e, keyProperty.Name) == Id);
        }

        public async Task CreateAsync(T entity)
        {
            await _dbset.AddAsync(entity);
            await SaveAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbset.Update(entity);
            await SaveAsync();
        }
        public async Task DeleteAsync(T entity)
        {
            _dbset.Remove(entity);
            await SaveAsync();
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
