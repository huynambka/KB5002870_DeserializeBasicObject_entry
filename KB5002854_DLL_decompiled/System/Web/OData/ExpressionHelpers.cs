using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web.OData.Formatter;
using System.Web.OData.Query.Expressions;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData;

internal static class ExpressionHelpers
{
	public static Func<long> Count(IQueryable query, Type type)
	{
		MethodInfo countMethod = ExpressionHelperMethods.QueryableCountGeneric.MakeGenericMethod(type);
		return () => (long)countMethod.Invoke(null, new object[1] { query });
	}

	public static IQueryable Skip(IQueryable query, int count, Type type, bool parameterize)
	{
		MethodInfo method = ExpressionHelperMethods.QueryableSkipGeneric.MakeGenericMethod(type);
		Expression expression = (parameterize ? LinqParameterContainer.Parameterize(typeof(int), count) : Expression.Constant(count));
		Expression expression2 = Expression.Call(null, method, new Expression[2] { query.Expression, expression });
		return query.Provider.CreateQuery(expression2);
	}

	public static IQueryable Take(IQueryable query, int count, Type type, bool parameterize)
	{
		Expression expression = Take(query.Expression, count, type, parameterize);
		return query.Provider.CreateQuery(expression);
	}

	public static Expression Skip(Expression source, int count, Type type, bool parameterize)
	{
		MethodInfo method = ((!typeof(IQueryable).IsAssignableFrom(source.Type)) ? ExpressionHelperMethods.EnumerableSkipGeneric.MakeGenericMethod(type) : ExpressionHelperMethods.QueryableSkipGeneric.MakeGenericMethod(type));
		Expression expression = (parameterize ? LinqParameterContainer.Parameterize(typeof(int), count) : Expression.Constant(count));
		return Expression.Call(null, method, new Expression[2] { source, expression });
	}

	public static Expression Take(Expression source, int count, Type elementType, bool parameterize)
	{
		MethodInfo method = ((!typeof(IQueryable).IsAssignableFrom(source.Type)) ? ExpressionHelperMethods.EnumerableTakeGeneric.MakeGenericMethod(elementType) : ExpressionHelperMethods.QueryableTakeGeneric.MakeGenericMethod(elementType));
		Expression expression = (parameterize ? LinqParameterContainer.Parameterize(typeof(int), count) : Expression.Constant(count));
		return Expression.Call(null, method, new Expression[2] { source, expression });
	}

	public static Expression OrderByPropertyExpression(Expression source, string propertyName, Type elementType, bool alreadyOrdered = false)
	{
		LambdaExpression propertyAccessLambda = GetPropertyAccessLambda(elementType, propertyName);
		return OrderBy(source, propertyAccessLambda, elementType, (OrderByDirection)0, alreadyOrdered);
	}

	public static Expression OrderBy(Expression source, LambdaExpression orderByLambda, Type elementType, OrderByDirection direction, bool alreadyOrdered = false)
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Type type = orderByLambda.Body.Type;
		MethodInfo method = ((!alreadyOrdered) ? (typeof(IQueryable).IsAssignableFrom(source.Type) ? (((int)direction != 0) ? ExpressionHelperMethods.QueryableOrderByDescendingGeneric.MakeGenericMethod(elementType, type) : ExpressionHelperMethods.QueryableOrderByGeneric.MakeGenericMethod(elementType, type)) : (((int)direction != 0) ? ExpressionHelperMethods.EnumerableOrderByDescendingGeneric.MakeGenericMethod(elementType, type) : ExpressionHelperMethods.EnumerableOrderByGeneric.MakeGenericMethod(elementType, type))) : (typeof(IQueryable).IsAssignableFrom(source.Type) ? (((int)direction != 0) ? ExpressionHelperMethods.QueryableThenByDescendingGeneric.MakeGenericMethod(elementType, type) : ExpressionHelperMethods.QueryableThenByGeneric.MakeGenericMethod(elementType, type)) : (((int)direction != 0) ? ExpressionHelperMethods.EnumerableThenByDescendingGeneric.MakeGenericMethod(elementType, type) : ExpressionHelperMethods.EnumerableThenByGeneric.MakeGenericMethod(elementType, type))));
		return Expression.Call(null, method, new Expression[2] { source, orderByLambda });
	}

	public static IQueryable OrderByIt(IQueryable query, OrderByDirection direction, Type type, bool alreadyOrdered = false)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ParameterExpression parameterExpression = Expression.Parameter(type, "$it");
		LambdaExpression orderByLambda = Expression.Lambda(parameterExpression, parameterExpression);
		return OrderBy(query, orderByLambda, direction, type, alreadyOrdered);
	}

	public static IQueryable OrderByProperty(IQueryable query, IEdmModel model, IEdmProperty property, OrderByDirection direction, Type type, bool alreadyOrdered = false)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		string clrPropertyName = EdmLibHelpers.GetClrPropertyName(property, model);
		LambdaExpression propertyAccessLambda = GetPropertyAccessLambda(type, clrPropertyName);
		return OrderBy(query, propertyAccessLambda, direction, type, alreadyOrdered);
	}

	public static IQueryable OrderBy(IQueryable query, LambdaExpression orderByLambda, OrderByDirection direction, Type type, bool alreadyOrdered = false)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Type type2 = orderByLambda.Body.Type;
		MethodInfo methodInfo = null;
		IOrderedQueryable orderedQueryable = null;
		if (alreadyOrdered)
		{
			methodInfo = (((int)direction != 0) ? ExpressionHelperMethods.QueryableThenByDescendingGeneric.MakeGenericMethod(type, type2) : ExpressionHelperMethods.QueryableThenByGeneric.MakeGenericMethod(type, type2));
			orderedQueryable = query as IOrderedQueryable;
			return methodInfo.Invoke(null, new object[2] { orderedQueryable, orderByLambda }) as IOrderedQueryable;
		}
		methodInfo = (((int)direction != 0) ? ExpressionHelperMethods.QueryableOrderByDescendingGeneric.MakeGenericMethod(type, type2) : ExpressionHelperMethods.QueryableOrderByGeneric.MakeGenericMethod(type, type2));
		return methodInfo.Invoke(null, new object[2] { query, orderByLambda }) as IOrderedQueryable;
	}

	public static IQueryable GroupBy(IQueryable query, Expression expression, Type type, Type wrapperType)
	{
		MethodInfo methodInfo = ExpressionHelperMethods.QueryableGroupByGeneric.MakeGenericMethod(type, wrapperType);
		return methodInfo.Invoke(null, new object[2] { query, expression }) as IQueryable;
	}

	public static IQueryable Select(IQueryable query, LambdaExpression expression, Type type)
	{
		MethodInfo methodInfo = ExpressionHelperMethods.QueryableSelectGeneric.MakeGenericMethod(type, expression.Body.Type);
		return methodInfo.Invoke(null, new object[2] { query, expression }) as IQueryable;
	}

	public static IQueryable Aggregate(IQueryable query, object init, LambdaExpression sumLambda, Type type, Type wrapperType)
	{
		Type type2 = sumLambda.Body.Type;
		MethodInfo methodInfo = ExpressionHelperMethods.QueryableAggregateGeneric.MakeGenericMethod(type, type2);
		object obj = methodInfo.Invoke(null, new object[3] { query, init, sumLambda });
		MethodInfo methodInfo2 = ExpressionHelperMethods.EntityAsQueryable.MakeGenericMethod(wrapperType);
		return methodInfo2.Invoke(null, new object[1] { obj }) as IQueryable;
	}

	public static IQueryable Where(IQueryable query, Expression where, Type type)
	{
		MethodInfo methodInfo = ExpressionHelperMethods.QueryableWhereGeneric.MakeGenericMethod(type);
		return methodInfo.Invoke(null, new object[2] { query, where }) as IQueryable;
	}

	public static Expression ToNullable(Expression expression)
	{
		if (!expression.Type.IsNullable())
		{
			return Expression.Convert(expression, expression.Type.ToNullable());
		}
		return expression;
	}

	public static Expression Default(Type type)
	{
		if (type.IsValueType)
		{
			return Expression.Constant(Activator.CreateInstance(type), type);
		}
		return Expression.Constant(null, type);
	}

	public static LambdaExpression GetPropertyAccessLambda(Type type, string propertyName)
	{
		ParameterExpression parameterExpression = Expression.Parameter(type, "$it");
		MemberExpression body = Expression.Property(parameterExpression, propertyName);
		return Expression.Lambda(body, parameterExpression);
	}
}
