using Domain.Contract;
using Domain.Module;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Persistence.Data.Dbcontext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.ImplementInterface.Repositiory
{
    public class GenericRepositiory<TEntity, T>(StoreDbcontext _dbcontext) : IGenericRepositiory<TEntity, T> where TEntity : BaseEntity<T>
    {
        public async Task AddAsync(TEntity entity)
        {
             await _dbcontext.Set<TEntity>().AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            _dbcontext.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
           return await _dbcontext.Set<TEntity>().ToListAsync();
        }

     

        public async Task<TEntity> GetByIdAsync(T id)
        {
            return await _dbcontext.Set<TEntity>().FindAsync(id);
        }

      

        public void Update(TEntity entity)
        {
            _dbcontext.Set<TEntity>().Update(entity);

        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, T> specification)
        {
             return await SpecificationEvaluate.CreatQuery(_dbcontext.Set<TEntity>(),specification).ToListAsync();
        }
        public async Task<TEntity> GetByIdAsync(ISpecification<TEntity, T> specification)
        {
            return await SpecificationEvaluate.CreatQuery(_dbcontext.Set<TEntity>(), specification).FirstOrDefaultAsync();
        }

        public async Task<int> CountAsync(ISpecification<TEntity, T> specification)
        {
           return await SpecificationEvaluate.CreatQuery(_dbcontext.Set<TEntity>(), specification).CountAsync();
        }
    }
}
