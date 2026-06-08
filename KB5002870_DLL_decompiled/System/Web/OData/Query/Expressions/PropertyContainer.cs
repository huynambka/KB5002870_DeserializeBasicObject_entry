using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.Http;
using System.Web.OData.Properties;

namespace System.Web.OData.Query.Expressions;

internal abstract class PropertyContainer
{
	private class NamedProperty<T> : PropertyContainer
	{
		public string Name { get; set; }

		public T Value { get; set; }

		public bool AutoSelected { get; set; }

		public override void ToDictionaryCore(Dictionary<string, object> dictionary, IPropertyMapper propertyMapper, bool includeAutoSelected)
		{
			if (Name != null && (includeAutoSelected || !AutoSelected))
			{
				string text = propertyMapper.MapProperty(Name);
				if (string.IsNullOrEmpty(text))
				{
					throw Error.InvalidOperation(SRResources.InvalidPropertyMapping, Name);
				}
				dictionary.Add(text, GetValue());
			}
		}

		public virtual object GetValue()
		{
			return Value;
		}
	}

	private class AutoSelectedNamedProperty<T> : NamedProperty<T>
	{
		public AutoSelectedNamedProperty()
		{
			base.AutoSelected = true;
		}
	}

	private class SingleExpandedProperty<T> : NamedProperty<T>
	{
		public bool IsNull { get; set; }

		public override object GetValue()
		{
			if (!IsNull)
			{
				return base.Value;
			}
			return null;
		}
	}

	private class CollectionExpandedProperty<T> : NamedProperty<T>
	{
		public int PageSize { get; set; }

		public long? TotalCount { get; set; }

		public IEnumerable<T> Collection { get; set; }

		public override object GetValue()
		{
			if (!TotalCount.HasValue)
			{
				return new TruncatedCollection<T>(Collection, PageSize);
			}
			return new TruncatedCollection<T>(Collection, PageSize, TotalCount);
		}
	}

	private class NamedPropertyWithNext<T> : NamedProperty<T>
	{
		public PropertyContainer Next { get; set; }

		public override void ToDictionaryCore(Dictionary<string, object> dictionary, IPropertyMapper propertyMapper, bool includeAutoSelected)
		{
			base.ToDictionaryCore(dictionary, propertyMapper, includeAutoSelected);
			Next.ToDictionaryCore(dictionary, propertyMapper, includeAutoSelected);
		}
	}

	private class AutoSelectedNamedPropertyWithNext<T> : AutoSelectedNamedProperty<T>
	{
		public PropertyContainer Next { get; set; }

		public override void ToDictionaryCore(Dictionary<string, object> dictionary, IPropertyMapper propertyMapper, bool includeAutoSelected)
		{
			base.ToDictionaryCore(dictionary, propertyMapper, includeAutoSelected);
			Next.ToDictionaryCore(dictionary, propertyMapper, includeAutoSelected);
		}
	}

	private class SingleExpandedPropertyWithNext<T> : SingleExpandedProperty<T>
	{
		public PropertyContainer Next { get; set; }

		public override void ToDictionaryCore(Dictionary<string, object> dictionary, IPropertyMapper propertyMapper, bool includeAutoSelected)
		{
			base.ToDictionaryCore(dictionary, propertyMapper, includeAutoSelected);
			Next.ToDictionaryCore(dictionary, propertyMapper, includeAutoSelected);
		}
	}

	private class CollectionExpandedPropertyWithNext<T> : CollectionExpandedProperty<T>
	{
		public PropertyContainer Next { get; set; }

		public override void ToDictionaryCore(Dictionary<string, object> dictionary, IPropertyMapper propertyMapper, bool includeAutoSelected)
		{
			base.ToDictionaryCore(dictionary, propertyMapper, includeAutoSelected);
			Next.ToDictionaryCore(dictionary, propertyMapper, includeAutoSelected);
		}
	}

	public Dictionary<string, object> ToDictionary(IPropertyMapper propertyMapper, bool includeAutoSelected = true)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		ToDictionaryCore(dictionary, propertyMapper, includeAutoSelected);
		return dictionary;
	}

	public abstract void ToDictionaryCore(Dictionary<string, object> dictionary, IPropertyMapper propertyMapper, bool includeAutoSelected);

	public static Expression CreatePropertyContainer(IList<NamedPropertyExpression> properties)
	{
		Expression expression = null;
		foreach (NamedPropertyExpression property in properties)
		{
			expression = CreateNamedPropertyCreationExpression(property, expression);
		}
		return expression;
	}

	private static Expression CreateNamedPropertyCreationExpression(NamedPropertyExpression property, Expression next)
	{
		Type namedPropertyType = GetNamedPropertyType(property, next);
		List<MemberBinding> list = new List<MemberBinding>();
		list.Add(Expression.Bind(namedPropertyType.GetProperty("Name"), property.Name));
		if (property.PageSize.HasValue || property.CountOption.HasValue)
		{
			list.Add(Expression.Bind(namedPropertyType.GetProperty("Collection"), property.Value));
			if (property.PageSize.HasValue)
			{
				list.Add(Expression.Bind(namedPropertyType.GetProperty("PageSize"), Expression.Constant(property.PageSize)));
			}
			if (property.CountOption.HasValue && property.CountOption.Value)
			{
				list.Add(Expression.Bind(namedPropertyType.GetProperty("TotalCount"), property.TotalCount));
			}
		}
		else
		{
			list.Add(Expression.Bind(namedPropertyType.GetProperty("Value"), property.Value));
		}
		if (next != null)
		{
			list.Add(Expression.Bind(namedPropertyType.GetProperty("Next"), next));
		}
		if (property.NullCheck != null)
		{
			list.Add(Expression.Bind(namedPropertyType.GetProperty("IsNull"), property.NullCheck));
		}
		return Expression.MemberInit(Expression.New(namedPropertyType), list);
	}

	private static Type GetNamedPropertyType(NamedPropertyExpression property, Expression next)
	{
		Type type = ((next == null) ? ((property.NullCheck != null) ? typeof(SingleExpandedProperty<>) : ((!property.PageSize.HasValue && !property.CountOption.HasValue) ? ((!property.AutoSelected) ? typeof(NamedProperty<>) : typeof(AutoSelectedNamedProperty<>)) : typeof(CollectionExpandedProperty<>))) : ((property.NullCheck != null) ? typeof(SingleExpandedPropertyWithNext<>) : ((property.PageSize.HasValue || property.CountOption.HasValue) ? typeof(CollectionExpandedPropertyWithNext<>) : ((!property.AutoSelected) ? typeof(NamedPropertyWithNext<>) : typeof(AutoSelectedNamedPropertyWithNext<>)))));
		Type type2 = ((!property.PageSize.HasValue && !property.CountOption.HasValue) ? property.Value.Type : property.Value.Type.GetInnerElementType());
		return type.MakeGenericType(type2);
	}
}
