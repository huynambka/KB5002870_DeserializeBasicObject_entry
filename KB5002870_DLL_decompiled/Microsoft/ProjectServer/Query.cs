using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Microsoft.ProjectServer;

public class Query<T> : IOrderedQueryable<T>, IQueryable<T>, IEnumerable<T>, IOrderedQueryable, IQueryable, IEnumerable
{
	private IQueryProvider _provider;

	private Expression _expression;

	public Expression Expression => _expression;

	public Type ElementType => typeof(T);

	public IQueryProvider Provider => _provider;

	public Query(IQueryProvider provider)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider", "provider cannot be null");
		}
		_provider = provider;
		_expression = Expression.Constant(this);
	}

	public Query(QueryProvider provider, Expression expression)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider", "provider cannot be null");
		}
		if (expression == null)
		{
			throw new ArgumentNullException("expression", "expression cannot be null");
		}
		if (!typeof(IQueryable<T>).IsAssignableFrom(expression.Type))
		{
			throw new ArgumentOutOfRangeException("expression");
		}
		_provider = provider;
		_expression = expression;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return ((IEnumerable<T>)_provider.Execute(_expression)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)_provider.Execute(_expression)).GetEnumerator();
	}
}
