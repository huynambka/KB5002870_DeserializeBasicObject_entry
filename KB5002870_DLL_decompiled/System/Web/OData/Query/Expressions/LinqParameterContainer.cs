using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Web.OData.Query.Expressions;

internal abstract class LinqParameterContainer
{
	internal class TypedLinqParameterContainer<T> : LinqParameterContainer
	{
		public T TypedProperty { get; set; }

		public override object Property => TypedProperty;

		public TypedLinqParameterContainer(T value)
		{
			TypedProperty = value;
		}
	}

	private static ConcurrentDictionary<Type, Func<object, LinqParameterContainer>> _ctors = new ConcurrentDictionary<Type, Func<object, LinqParameterContainer>>();

	public abstract object Property { get; }

	public static Expression Parameterize(Type type, object value)
	{
		LinqParameterContainer value2 = Create(type, value);
		return Expression.Property(Expression.Constant(value2), "TypedProperty");
	}

	private static LinqParameterContainer Create(Type type, object value)
	{
		return _ctors.GetOrAdd(type, delegate(Type t)
		{
			MethodInfo method = typeof(LinqParameterContainer).GetMethod("CreateInternal").MakeGenericMethod(t);
			ParameterExpression parameterExpression = Expression.Parameter(typeof(object));
			return Expression.Lambda<Func<object, LinqParameterContainer>>(Expression.Call(method, Expression.Convert(parameterExpression, t)), new ParameterExpression[1] { parameterExpression }).Compile();
		})(value);
	}

	public static LinqParameterContainer CreateInternal<T>(T value)
	{
		return new TypedLinqParameterContainer<T>(value);
	}
}
