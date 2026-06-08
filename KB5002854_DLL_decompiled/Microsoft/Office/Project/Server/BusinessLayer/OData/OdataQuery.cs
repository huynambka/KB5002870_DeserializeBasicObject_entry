using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class OdataQuery<T> : IOrderedQueryable<T>, IQueryable<T>, IEnumerable<T>, IOrderedQueryable, IQueryable, IEnumerable
{
	private IQueryProvider provider;

	private Expression expression;

	public ResourceType EntityType { get; private set; }

	Expression IQueryable.Expression => expression;

	Type IQueryable.ElementType => typeof(T);

	public IQueryProvider Provider => provider;

	protected OdataQuery(IQueryProvider provider)
	{
		this.provider = provider;
	}

	public OdataQuery(IQueryProvider provider, Expression expression)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		if (!typeof(IQueryable<T>).IsAssignableFrom(expression.Type))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "expression type MUST be assignable to {0}", new object[1] { typeof(IQueryable<T>).Name }));
		}
		this.provider = provider;
		this.expression = expression;
	}

	public static IQueryable GetInstance(IQueryProvider provider, ResourceType entityType)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		OdataQuery<T> odataQuery = new OdataQuery<T>(provider);
		odataQuery.expression = Expression.Constant(odataQuery);
		odataQuery.EntityType = entityType;
		return odataQuery;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return ((IEnumerable<T>)provider.Execute(expression)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)provider.Execute(expression)).GetEnumerator();
	}
}
