using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Infrastructure.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
		Task<List<TEntity>> GetAsync(
		Expression<Func<TEntity, bool>>? filter = null,
		Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
		params Expression<Func<TEntity, object>>[] includes);

		Task<List<TEntity>> GetAllAsync();

		Task<TEntity?> GetByIdAsync(long id);
		Task<TEntity?> GetByIdAsync(Guid id);
		Task<TEntity?> GetByIdAsync(TEntity entity);

		Task InsertAsync(TEntity entity);

		void Insert(TEntity entity);

		Task DeleteAsync(long id);
		Task DeleteAsync(Guid id);
		Task DeleteAsync(TEntity entity);

		void Update(TEntity entityToUpdate);

		Task<List<TEntity>> GetByPredicateAsync(Expression<Func<TEntity, bool>> predicate);
    }
}
