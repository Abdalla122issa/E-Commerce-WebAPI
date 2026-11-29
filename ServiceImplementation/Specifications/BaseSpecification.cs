using Domain.Contract;
using Domain.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation.Specifications
{
    public class BaseSpecification<TE, T> : ISpecification<TE, T> where TE:BaseEntity<T>
    {
        public BaseSpecification(Expression<Func<TE,bool>>? criteria)
        {
            Criteria=criteria;
        }
        public Expression<Func<TE, bool>> Criteria
        {
            get;
            private set;
          
        }

        public List<Expression<Func<TE, object>>> IncludeExpression { get; } = [];

        public Expression<Func<TE, object>> OrderAsc { get;private set;  }

        public Expression<Func<TE, object>> OrderDesc { get; private set; }

        public int Take { get; private set; }

        public int Skip  { get; private set; }

        public bool IsPagineted { get; private set; }
        protected void ApplyPagination( int pagesize,int pageindex)
        {
            IsPagineted = true;
            Take = pagesize;
            Skip = (pageindex - 1) * pagesize;
        }

        protected void AddInclude(Expression<Func<TE,object>> include)=>IncludeExpression.Add(include);
        protected void AddOrderAsc(Expression<Func<TE, object>> orderasc) => OrderAsc = orderasc;
        protected void AddOrderDesc(Expression<Func<TE, object>> orderdesc)=>OrderDesc = orderdesc;
    }
}
