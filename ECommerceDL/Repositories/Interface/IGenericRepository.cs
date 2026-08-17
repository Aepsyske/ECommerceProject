using ECommerceDL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDL.Repositories.Interface
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        IQueryable<TEntity> GetQueryable();
        Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? condition = null, params Expression<Func<TEntity, object>>[] Includes);
        Task<TEntity?> GetByIDAsync(TKey ID, params Expression<Func<TEntity, object>>[] Includes);
        Task<bool> ExistsAsync(Expression<Func<TEntity,  bool>> predicate);
        Task AddAsync(TEntity entity);
        void Update(TEntity entity);
        void Remove(TEntity entity);
    }
}