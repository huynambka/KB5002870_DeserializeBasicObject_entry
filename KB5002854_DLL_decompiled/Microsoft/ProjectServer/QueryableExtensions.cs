using System;
using System.Linq;
using System.Linq.Expressions;

namespace Microsoft.ProjectServer;

internal static class QueryableExtensions
{
	internal static Expression MakeWhereIdEquals<T>(this Query<T> query, Guid uid)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(T), "param");
		ConstantExpression right = Expression.Constant(uid, typeof(Guid));
		BinaryExpression body = Expression.Equal(Expression.PropertyOrField(parameterExpression, "Id"), right);
		Expression<Func<T, bool>> expression = Expression.Lambda<Func<T, bool>>(body, new ParameterExpression[1] { parameterExpression });
		return Expression.Call(typeof(Queryable), "Where", new Type[1] { query.ElementType }, query.Expression, expression);
	}
}
