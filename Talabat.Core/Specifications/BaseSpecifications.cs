using System.Linq.Expressions;
using Talabat.Core.Entities;

namespace Talabat.Core.Specifications;

public class BaseSpecifications<T>:ISpecification<T> where T : BaseEntity
{
    public Expression<Func<T, bool>> Criteria { get; set; }
    public List<Expression<Func<T, object>>> Includes { get; set; } = new List<Expression<Func<T, object>>>(); // reference 
    public Expression<Func<T, object>> OrderBy { get; set; }
    public Expression<Func<T, object>> OrderByDesc { get; set; }
    public int Take { get; set; }
    public int Skip { get; set; }
    public bool IsPaginationEnabled { get; set; }


    public BaseSpecifications()
    {
        
    }

    public BaseSpecifications(Expression<Func<T, bool>> criteria)
    {
        Criteria = criteria;
    }
    
    // make function just set value 

    public void ApplyOrderBy( Expression<Func<T, object>> orderBy)
    {
        OrderBy = orderBy;
    }
    
    public void ApplyOrderByDesc( Expression<Func<T, object>> orderByDesc)
    {
        OrderByDesc = orderByDesc;
    }

    public void ApplyPagination(int  skip, int take)
    {
        IsPaginationEnabled = true;
        Take = take;
        Skip = skip;
    }

}