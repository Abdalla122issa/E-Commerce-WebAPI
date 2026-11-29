using Domain.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contract
{
    public interface IGenericRepositiory<TEntity,T> where TEntity:BaseEntity<T>
    {
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity,T> specification);


        Task<TEntity> GetByIdAsync(T id);
        Task<TEntity> GetByIdAsync(ISpecification<TEntity, T> specification);

        Task AddAsync(TEntity entity);
        void Delete(TEntity entity);
        void Update(TEntity entity);
        Task<int> CountAsync(ISpecification<TEntity, T> specification);
    }
}
