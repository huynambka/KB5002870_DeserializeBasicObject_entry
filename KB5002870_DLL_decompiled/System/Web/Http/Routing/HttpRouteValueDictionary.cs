using System.Collections.Generic;
using System.Web.Http.Internal;

namespace System.Web.Http.Routing;

public class HttpRouteValueDictionary : Dictionary<string, object>
{
	public HttpRouteValueDictionary()
		: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
	{
	}

	public HttpRouteValueDictionary(IDictionary<string, object> dictionary)
		: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
	{
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			Add(item.Key, item.Value);
		}
	}

	public HttpRouteValueDictionary(object values)
		: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
	{
		if (values is IDictionary<string, object> dictionary)
		{
			{
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					Add(item.Key, item.Value);
				}
				return;
			}
		}
		if (values != null)
		{
			PropertyHelper[] properties = PropertyHelper.GetProperties(values);
			foreach (PropertyHelper propertyHelper in properties)
			{
				Add(propertyHelper.Name, propertyHelper.GetValue(values));
			}
		}
	}
}
