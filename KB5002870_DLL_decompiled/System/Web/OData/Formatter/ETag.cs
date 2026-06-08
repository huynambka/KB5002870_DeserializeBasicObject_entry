using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Http;
using System.Web.OData.Properties;
using System.Web.OData.Query.Expressions;

namespace System.Web.OData.Formatter;

public class ETag : DynamicObject
{
	private IDictionary<string, object> _concurrencyProperties = new Dictionary<string, object>();

	public object this[string key]
	{
		get
		{
			if (!IsWellFormed)
			{
				throw Error.InvalidOperation(SRResources.ETagNotWellFormed);
			}
			return ConcurrencyProperties[key];
		}
		set
		{
			ConcurrencyProperties[key] = value;
		}
	}

	public bool IsWellFormed { get; set; }

	public Type EntityType { get; set; }

	public bool IsAny { get; set; }

	public bool IsIfNoneMatch { get; set; }

	internal IDictionary<string, object> ConcurrencyProperties
	{
		get
		{
			return _concurrencyProperties;
		}
		set
		{
			_concurrencyProperties = value;
		}
	}

	public ETag()
	{
		IsWellFormed = true;
	}

	public override bool TryGetMember(GetMemberBinder binder, out object result)
	{
		if (binder == null)
		{
			throw Error.ArgumentNull("binder");
		}
		if (!IsWellFormed)
		{
			throw Error.InvalidOperation(SRResources.ETagNotWellFormed);
		}
		string name = binder.Name;
		return ConcurrencyProperties.TryGetValue(name, out result);
	}

	public override bool TrySetMember(SetMemberBinder binder, object value)
	{
		if (binder == null)
		{
			throw Error.ArgumentNull("binder");
		}
		ConcurrencyProperties[binder.Name] = value;
		return true;
	}

	public virtual IQueryable ApplyTo(IQueryable query)
	{
		if (IsAny)
		{
			return query;
		}
		Type entityType = EntityType;
		ParameterExpression parameterExpression = Expression.Parameter(entityType);
		Expression expression = null;
		foreach (KeyValuePair<string, object> concurrencyProperty in ConcurrencyProperties)
		{
			MemberExpression left = Expression.Property(parameterExpression, concurrencyProperty.Key);
			object value = concurrencyProperty.Value;
			Expression right = ((value != null) ? LinqParameterContainer.Parameterize(value.GetType(), value) : Expression.Constant(null));
			BinaryExpression binaryExpression = Expression.Equal(left, right);
			expression = ((expression == null) ? binaryExpression : Expression.AndAlso(expression, binaryExpression));
		}
		if (expression == null)
		{
			return query;
		}
		if (IsIfNoneMatch)
		{
			expression = Expression.Not(expression);
		}
		Expression expression2 = Expression.Lambda(expression, parameterExpression);
		return ExpressionHelpers.Where(query, expression2, entityType);
	}
}
public class ETag<TEntity> : ETag
{
	public ETag()
	{
		base.EntityType = typeof(TEntity);
	}

	public override IQueryable ApplyTo(IQueryable query)
	{
		ValidateQuery(query);
		return base.ApplyTo(query);
	}

	public IQueryable<TEntity> ApplyTo(IQueryable<TEntity> query)
	{
		if (query == null)
		{
			throw Error.ArgumentNull("query");
		}
		return (IQueryable<TEntity>)base.ApplyTo(query);
	}

	private static void ValidateQuery(IQueryable query)
	{
		if (query == null)
		{
			throw Error.ArgumentNull("query");
		}
		if (!typeof(TEntity).IsAssignableFrom(query.ElementType))
		{
			throw Error.Argument("query", SRResources.CannotApplyETagOfT, typeof(ETag).Name, typeof(TEntity).FullName, typeof(IQueryable).Name, query.ElementType.FullName);
		}
	}
}
