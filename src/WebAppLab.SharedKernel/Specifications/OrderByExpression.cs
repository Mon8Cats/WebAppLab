using System.Linq.Expressions;

namespace WebAppLab.SharedKernel.Specifications;

public struct OrderByExpression<T>
{
    public Expression<Func<T, object>> KeySelector { get; }
    public bool IsDescending { get; }

    public OrderByExpression(Expression<Func<T, object>> keySelector, bool isDescending)
    {
        KeySelector = keySelector ?? throw new ArgumentNullException(nameof(keySelector));
        IsDescending = isDescending;
    }
}
