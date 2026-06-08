using System.Collections.Generic;
using System.Linq;

namespace System.Web.OData.Query.Expressions;

public class DynamicTypeWrapper
{
	private readonly Dictionary<string, object> _values = new Dictionary<string, object>();

	public bool TryGetPropertyValue(string propertyName, out object value)
	{
		return _values.TryGetValue(propertyName, out value);
	}

	public object GetPropertyValue(string propertyName)
	{
		return _values[propertyName];
	}

	public void SetPropertyValue(string propertyName, object value)
	{
		_values[propertyName] = value;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is DynamicTypeWrapper dynamicTypeWrapper))
		{
			return false;
		}
		Dictionary<string, object> values = _values;
		Dictionary<string, object> values2 = dynamicTypeWrapper._values;
		if (values.Count() == values2.Count())
		{
			return !values.Except(values2).Any();
		}
		return false;
	}

	public override int GetHashCode()
	{
		long num = 1870403278L;
		foreach (object value in _values.Values)
		{
			num = num * -1521134295 + (value?.GetHashCode() ?? 0);
		}
		return (int)num;
	}
}
