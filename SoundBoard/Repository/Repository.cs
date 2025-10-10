using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SoundBoard.BussinessObject.DataType;
using SoundBoard.Data.Extensions;
using SoundBoard.Repository.Interface;

namespace SoundBoard.Repository
{
    public class Repository<T> : IRepository<T>
        where T : BaseEntity
    {
        private readonly DataContext _context;

        public Repository(DataContext context)
        {
            _context = context;
        }

        public async Task<T> AddEntity(T entity)
        {
            try
            {
                await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        public async Task<T> DeleteEntity(int id)
        {
            try
            {
                T? entity = await _context.Set<T>().FindAsync(id);
                if (entity == null)
                {
                    throw new Exception("Entity not found inside the database");
                }
                entity.IsDeleted = true;
                _context.Set<T>().Update(entity);

                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> predicate)
        {
            IQueryable<T> query = _context.Set<T>();
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            return await query.ToListAsync();
        }

        public async Task<PaginationResponse<T>> GetAllByPagination(int page, int pageSize)
        {
            return await _context.Set<T>()
                .ToPaginatedListAsync(page,pageSize);
        }

        public async Task<PaginationResponse<T>> GetAllByPagination(
            int page,
            int pageSize,
            Expression<Func<T, bool>> predicate
        )
        {
            IQueryable<T> query = _context.Set<T>();
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            return await query.ToPaginatedListAsync(page,pageSize);
        }

        public async Task<T> GetById(int id)
        {
            return await _context.Set<T>().FindAsync(id) ?? throw new NullReferenceException();
        }

        public async Task<T> GetById(int id, Expression<Func<T, bool>> predicate)
        {
            try
            {
                IQueryable<T> query = _context.Set<T>();
                if (predicate != null)
                {
                    query = query.Where(predicate);
                }
                return await query.FirstOrDefaultAsync() ?? throw new NullReferenceException();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<T> UpdateEntity(T entity)
        {
            try
            {
                _context.Update(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> CountAsync()
        {
            try
            {
                return await _context.Set<T>().CountAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IQueryable<T> GetQueryable() => _context.Set<T>().AsNoTracking();
    }
}
