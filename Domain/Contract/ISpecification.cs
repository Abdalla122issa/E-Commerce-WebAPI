using Domain.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contract
{
    public interface ISpecification<TE,T> where TE:BaseEntity<T>
    {
        // contain twp prop one for criteria else to include
        Expression<Func<TE,bool>> Criteria { get; }

        //ex for include
        List<Expression<Func<TE,object>>> IncludeExpression { get; }
        Expression<Func<TE, object>> OrderAsc { get; }
        Expression<Func<TE, object>> OrderDesc { get; }
        int Take { get; }
        int Skip { get; }
        bool IsPagineted { get; }

    }
}
