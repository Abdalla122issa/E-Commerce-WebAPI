using Domain.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contract
{
    public interface IUnitOfWork
    {
        IGenericRepositiory<TE, T> GetRepositiory<TE, T>() where TE : BaseEntity<T>;
        Task<int> SaveChangesAsync();
    }
}
