using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Microsoft.ProjectServer;

public abstract class QueryProvider : IQueryProvider
{
	IQueryable<T> IQueryProvider.CreateQuery<T>(Expression expression)
	{
		return CreateQuery<T>(expression);
	}

	protected IQueryable<T> CreateQuery<T>(Expression expression)
	{
		return new Query<T>(this, expression);
	}

	IQueryable IQueryProvider.CreateQuery(Expression expression)
	{
		return CreateQuery(expression);
	}

	protected IQueryable CreateQuery(Expression expression)
	{
		Type elementType = TypeHelper.GetElementType(expression.Type);
		try
		{
			return (IQueryable)Activator.CreateInstance(typeof(Query<>).MakeGenericType(elementType), this, expression);
		}
		catch (TargetInvocationException ex)
		{
			throw ex.InnerException;
		}
	}

	T IQueryProvider.Execute<T>(Expression expression)
	{
		return (T)Execute(expression);
	}

	object IQueryProvider.Execute(Expression expression)
	{
		return Execute(expression);
	}

	public abstract object Execute(Expression expression);
}
