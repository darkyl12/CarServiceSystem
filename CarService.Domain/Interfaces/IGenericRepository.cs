using CarService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CarService.Domain.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T?> Getbyid(Guid id);
        Task<IEnumerable<T>> GetAllAsync();

        Task<IEnumerable<T>> FindAsync(
            Expression<Func<T, bool>> criteria);

        Task<bool> ExistsAsync(
            Expression<Func<T, bool>> criteria);
        Task<IEnumerable<T>> FindWithIncludeAsync(
        Expression<Func<T, bool>> criteria,
        Expression<Func<T, object>> include);

        Task AddAsyn(T entity);
        void DeleteAsyn(T Entity);
        void Update(T entity);
    }
}
