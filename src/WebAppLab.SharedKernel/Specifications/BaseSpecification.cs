using System.Linq.Expressions;

namespace WebAppLab.SharedKernel.Specifications;


public abstract class BaseSpecification<T> : ISpecification<T>
{
    protected BaseSpecification()
    {
        Includes = new List<Expression<Func<T, object>>>();
        IncludeStrings = new List<string>(); // Initialize if used
        OrderBys = new List<OrderByExpression<T>>(); // Initialize the new list
    }

    protected BaseSpecification(Expression<Func<T, bool>> criteria) : this()
    {
        Criteria = criteria;
    }

    public Expression<Func<T, bool>>? Criteria { get; set; }
    public Expression<Func<T, bool>>? BaseCriteria { get; set; }
    public List<Expression<Func<T, object>>> Includes { get; }
    public List<string> IncludeStrings { get; } // Public getter for IncludeStrings
    public List<OrderByExpression<T>> OrderBys { get; } // Public getter for OrderBys

    public int Skip { get; private set; }
    public int Take { get; private set; }
    public bool IsPagingEnabled { get; private set; }
    public bool IsDistinct { get; private set; } // Add setter if you need to modify it

    protected void AddCriteria(Expression<Func<T, bool>> criteriaExpression)
    {
        Criteria = criteriaExpression;
    }

    protected void AddBaseCriteria(Expression<Func<T, bool>> criteriaExpression)
    {
        BaseCriteria = criteriaExpression;
    }

    protected void AddInclude(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }

    protected void AddInclude(string includeString)
    {
        IncludeStrings.Add(includeString);
    }

    // Modified AddOrderBy to add to the list
    protected void AddOrderBy(Expression<Func<T, object>> orderByExpression)
    {
        OrderBys.Add(new OrderByExpression<T>(orderByExpression, false));
    }

    // Modified AddOrderByDescending to add to the list
    protected void AddOrderByDescending(Expression<Func<T, object>> orderByDescendingExpression)
    {
        OrderBys.Add(new OrderByExpression<T>(orderByDescendingExpression, true));
    }

    protected void ApplyPaging(int skip, int take)
    {
        Skip = skip;
        Take = take;
        IsPagingEnabled = true;
    }

    protected void ApplyDistinct()
    {
        IsDistinct = true;
    }
}