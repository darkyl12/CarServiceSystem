using CarService.Domain.Interfaces;
using CarService.Domain.Common;
using CarService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CarService.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly ApplicationDbContext _appDbContext;
        protected readonly DbSet<T> _dbset;

        public GenericRepository(ApplicationDbContext appDbContext)
        {
            _appDbContext = appDbContext;
            _dbset = _appDbContext.Set<T>();
        }

        public async Task AddAsyn(T entity)
        {
            await _dbset.AddAsync(entity);
        }

        public void DeleteAsyn(T entity)
        {
         
            entity.IsDeleted = true;
            _dbset.Update(entity);

        }

        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> criteria)
        {
           return await _dbset.AnyAsync(criteria);
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> criteria)
        {
            return await _dbset.Where(criteria).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {   
            return await _dbset.ToListAsync();
        }

        public async Task<T?> Getbyid(Guid id)
        {
           return await _dbset.FirstOrDefaultAsync(x=>x.Id==id);
        }

        public void Update(T entity)
        {
            _dbset.Update(entity);
        }
        public async Task<IEnumerable<T>> FindWithIncludeAsync(
    Expression<Func<T, bool>> criteria,
    Expression<Func<T, object>> include)
        {
            return await _dbset
                .Include(include)
                .Where(criteria)
                .ToListAsync();
        }
    }
}
