using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Web.OData;

internal class ExpressionHelperMethods
{
	private static MethodInfo _orderByMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).OrderBy((Expression<Func<int, int>>)null));

	private static MethodInfo _enumerableOrderByMethod = GenericMethodOf((object _) => ((IEnumerable<int>)null).OrderBy((Func<int, int>)null));

	private static MethodInfo _orderByDescendingMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).OrderByDescending((Expression<Func<int, int>>)null));

	private static MethodInfo _enumerableOrderByDescendingMethod = GenericMethodOf((object _) => ((IEnumerable<int>)null).OrderByDescending((Func<int, int>)null));

	private static MethodInfo _thenByMethod = GenericMethodOf((object _) => ((IOrderedQueryable<int>)null).ThenBy((Expression<Func<int, int>>)null));

	private static MethodInfo _enumerableThenByMethod = GenericMethodOf((object _) => ((IOrderedEnumerable<int>)null).ThenBy((Func<int, int>)null));

	private static MethodInfo _thenByDescendingMethod = GenericMethodOf((object _) => ((IOrderedQueryable<int>)null).ThenByDescending((Expression<Func<int, int>>)null));

	private static MethodInfo _enumerableThenByDescendingMethod = GenericMethodOf((object _) => ((IOrderedEnumerable<int>)null).ThenByDescending((Func<int, int>)null));

	private static MethodInfo _countMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).LongCount());

	private static MethodInfo _groupByMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).GroupBy((Expression<Func<int, int>>)null));

	private static MethodInfo _aggregateMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).Aggregate(0, (Expression<Func<int, int, int>>)null));

	private static MethodInfo _skipMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).Skip(0));

	private static MethodInfo _enumerableSkipMethod = GenericMethodOf((object _) => ((IEnumerable<int>)null).Skip(0));

	private static MethodInfo _whereMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).Where((Expression<Func<int, bool>>)null));

	private static MethodInfo _queryableEmptyAnyMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).Any());

	private static MethodInfo _queryableNonEmptyAnyMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).Any((Expression<Func<int, bool>>)null));

	private static MethodInfo _queryableAllMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).All((Expression<Func<int, bool>>)null));

	private static MethodInfo _enumerableEmptyAnyMethod = GenericMethodOf((object _) => ((IEnumerable<int>)null).Any());

	private static MethodInfo _enumerableNonEmptyAnyMethod = GenericMethodOf((object _) => ((IEnumerable<int>)null).Any((Func<int, bool>)null));

	private static MethodInfo _enumerableAllMethod = GenericMethodOf((object _) => ((IEnumerable<int>)null).All((Func<int, bool>)null));

	private static MethodInfo _enumerableOfTypeMethod = GenericMethodOf((object _) => ((IEnumerable)null).OfType<int>());

	private static MethodInfo _queryableOfTypeMethod = GenericMethodOf((object _) => ((IQueryable)null).OfType<int>());

	private static MethodInfo _enumerableSelectMethod = GenericMethodOf((object _) => ((IEnumerable<int>)null).Select((int i) => i));

	private static MethodInfo _queryableSelectMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).Select((int i) => i));

	private static MethodInfo _queryableTakeMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).Take(0));

	private static MethodInfo _enumerableTakeMethod = GenericMethodOf((object _) => ((IEnumerable<int>)null).Take(0));

	private static MethodInfo _queryableAsQueryableMethod = GenericMethodOf((object _) => ((IEnumerable<int>)null).AsQueryable());

	private static MethodInfo _toQueryableMethod = GenericMethodOf((object _) => ToQueryable(0));

	private static Dictionary<Type, MethodInfo> _sumMethods = GetQueryableAggregationMethods("Sum");

	private static MethodInfo _minMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).Min((Expression<Func<int, int>>)null));

	private static MethodInfo _maxMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).Max((Expression<Func<int, int>>)null));

	private static MethodInfo _distinctMethod = GenericMethodOf((object _) => ((IQueryable<int>)null).Distinct());

	private static Dictionary<Type, MethodInfo> _averageMethods = new Dictionary<Type, MethodInfo>
	{
		{
			typeof(int),
			GenericMethodOf((object _) => ((IQueryable<string>)null).Average((Expression<Func<string, int>>)null))
		},
		{
			typeof(int?),
			GenericMethodOf((object _) => ((IQueryable<string>)null).Average((Expression<Func<string, int?>>)null))
		},
		{
			typeof(long),
			GenericMethodOf((object _) => ((IQueryable<string>)null).Average((Expression<Func<string, long>>)null))
		},
		{
			typeof(long?),
			GenericMethodOf((object _) => ((IQueryable<string>)null).Average((Expression<Func<string, long?>>)null))
		},
		{
			typeof(float),
			GenericMethodOf((object _) => ((IQueryable<string>)null).Average((Expression<Func<string, float>>)null))
		},
		{
			typeof(float?),
			GenericMethodOf((object _) => ((IQueryable<string>)null).Average((Expression<Func<string, float?>>)null))
		},
		{
			typeof(decimal),
			GenericMethodOf((object _) => ((IQueryable<string>)null).Average((Expression<Func<string, decimal>>)null))
		},
		{
			typeof(decimal?),
			GenericMethodOf((object _) => ((IQueryable<string>)null).Average((Expression<Func<string, decimal?>>)null))
		},
		{
			typeof(double),
			GenericMethodOf((object _) => ((IQueryable<string>)null).Average((Expression<Func<string, double>>)null))
		},
		{
			typeof(double?),
			GenericMethodOf((object _) => ((IQueryable<string>)null).Average((Expression<Func<string, double?>>)null))
		}
	};

	private static MethodInfo _enumerableCountMethod = GenericMethodOf((object _) => ((IEnumerable<int>)null).LongCount());

	public static MethodInfo QueryableOrderByGeneric => _orderByMethod;

	public static MethodInfo EnumerableOrderByGeneric => _enumerableOrderByMethod;

	public static MethodInfo QueryableOrderByDescendingGeneric => _orderByDescendingMethod;

	public static MethodInfo EnumerableOrderByDescendingGeneric => _enumerableOrderByDescendingMethod;

	public static MethodInfo QueryableThenByGeneric => _thenByMethod;

	public static MethodInfo EnumerableThenByGeneric => _enumerableThenByMethod;

	public static MethodInfo QueryableThenByDescendingGeneric => _thenByDescendingMethod;

	public static MethodInfo EnumerableThenByDescendingGeneric => _enumerableThenByDescendingMethod;

	public static MethodInfo QueryableCountGeneric => _countMethod;

	public static Dictionary<Type, MethodInfo> QueryableSumGenerics => _sumMethods;

	public static MethodInfo QueryableMin => _minMethod;

	public static MethodInfo QueryableMax => _maxMethod;

	public static Dictionary<Type, MethodInfo> QueryableAverageGenerics => _averageMethods;

	public static MethodInfo QueryableDistinct => _distinctMethod;

	public static MethodInfo QueryableGroupByGeneric => _groupByMethod;

	public static MethodInfo QueryableAggregateGeneric => _aggregateMethod;

	public static MethodInfo QueryableTakeGeneric => _queryableTakeMethod;

	public static MethodInfo EnumerableTakeGeneric => _enumerableTakeMethod;

	public static MethodInfo QueryableSkipGeneric => _skipMethod;

	public static MethodInfo EnumerableSkipGeneric => _enumerableSkipMethod;

	public static MethodInfo QueryableWhereGeneric => _whereMethod;

	public static MethodInfo QueryableSelectGeneric => _queryableSelectMethod;

	public static MethodInfo EnumerableSelectGeneric => _enumerableSelectMethod;

	public static MethodInfo QueryableEmptyAnyGeneric => _queryableEmptyAnyMethod;

	public static MethodInfo QueryableNonEmptyAnyGeneric => _queryableNonEmptyAnyMethod;

	public static MethodInfo QueryableAllGeneric => _queryableAllMethod;

	public static MethodInfo EnumerableEmptyAnyGeneric => _enumerableEmptyAnyMethod;

	public static MethodInfo EnumerableNonEmptyAnyGeneric => _enumerableNonEmptyAnyMethod;

	public static MethodInfo EnumerableAllGeneric => _enumerableAllMethod;

	public static MethodInfo EnumerableOfType => _enumerableOfTypeMethod;

	public static MethodInfo QueryableOfType => _queryableOfTypeMethod;

	public static MethodInfo QueryableAsQueryable => _queryableAsQueryableMethod;

	public static MethodInfo EntityAsQueryable => _toQueryableMethod;

	public static MethodInfo EnumerableCountGeneric => _enumerableCountMethod;

	public static IQueryable ToQueryable<T>(T value)
	{
		List<T> list = new List<T>();
		list.Add(value);
		return list.AsQueryable();
	}

	private static MethodInfo GenericMethodOf<TReturn>(Expression<Func<object, TReturn>> expression)
	{
		return GenericMethodOf((Expression)expression);
	}

	private static MethodInfo GenericMethodOf(Expression expression)
	{
		LambdaExpression lambdaExpression = expression as LambdaExpression;
		return (lambdaExpression.Body as MethodCallExpression).Method.GetGenericMethodDefinition();
	}

	private static Dictionary<Type, MethodInfo> GetQueryableAggregationMethods(string methodName)
	{
		return (from m in typeof(Queryable).GetMethods()
			where m.Name == methodName
			where m.GetParameters().Count() == 2
			select m).ToDictionary((MethodInfo m) => m.ReturnType);
	}
}
