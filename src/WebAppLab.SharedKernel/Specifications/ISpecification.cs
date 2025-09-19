using System.Linq.Expressions;


namespace WebAppLab.SharedKernel.Specifications;

public interface ISpecification<T>
{
    Expression<Func<T, bool>>? BaseCriteria { get; } // This is the base criteria for the specification, if any. It can be used to apply a common filter across multiple specifications.
    Expression<Func<T, bool>>? Criteria { get; }    
    List<Expression<Func<T, object>>> Includes { get; }
    List<string> IncludeStrings { get; } 
    List<OrderByExpression<T>> OrderBys { get; } 

    int Skip { get; }
    int Take { get; }
    bool IsPagingEnabled { get; }
    bool IsDistinct { get; }
}
