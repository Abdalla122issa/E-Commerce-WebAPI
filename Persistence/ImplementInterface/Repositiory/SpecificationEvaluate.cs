using Domain.Contract;
using Domain.Module;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.ImplementInterface.Repositiory
{
    public static class SpecificationEvaluate
    {
        public static IQueryable<TE> CreatQuery<TE,T>(IQueryable<TE> inputQuery,ISpecification<TE,T> specification)where TE : BaseEntity<T>
        {
            var query = inputQuery;
            // add where if has value of condition
            if (specification.Criteria != null)
                query = query.Where(specification.Criteria);
            // include specification
            //foreach(var item in specification.IncludeExpression)
            //{
            //    query = query.Include(item);
            //}
            //return query;
            query = specification.IncludeExpression.Aggregate(query, (currentquery, include) => currentquery.Include(include));
            // for order
            if(specification.OrderAsc != null)
                query=query.OrderBy(specification.OrderAsc);
            else if(specification.OrderDesc != null)
                query= query.OrderByDescending(specification.OrderDesc);
            // pagination
            if (specification.IsPagineted)
                query = query.Skip(specification.Skip).Take(specification.Take);
            return query;

        }
    }
}
