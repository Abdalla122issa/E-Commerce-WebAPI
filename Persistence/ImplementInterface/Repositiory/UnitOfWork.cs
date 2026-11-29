using Domain.Contract;
using Domain.Module;
using Persistence.Data.Dbcontext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.ImplementInterface.Repositiory
{
    public class UnitOfWork(StoreDbcontext _dbcontext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repo = [];
        public IGenericRepositiory<TE, T> GetRepositiory<TE, T>() where TE : BaseEntity<T>
        {
            // get type of name te
            var typename = typeof(TE).Name;
            if (_repo.ContainsKey(typename))
            {
                return (IGenericRepositiory<TE, T>)_repo[typename];
            }
            else
            {
                var obj = new GenericRepositiory<TE, T>(_dbcontext);
                _repo[typename] = obj;
                return obj;
            }

        }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbcontext.SaveChangesAsync();
        }
    }
}
