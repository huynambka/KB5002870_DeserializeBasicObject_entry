using System.Collections.Generic;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Properties;

namespace System.Web.OData.Builder;

public class DynamicPropertyDictionaryAnnotation
{
	public PropertyInfo PropertyInfo { get; private set; }

	public DynamicPropertyDictionaryAnnotation(PropertyInfo propertyInfo)
	{
		if (propertyInfo == null)
		{
			throw Error.ArgumentNull("propertyInfo");
		}
		if (!typeof(IDictionary<string, object>).IsAssignableFrom(propertyInfo.PropertyType))
		{
			throw Error.Argument("propertyInfo", SRResources.InvalidPropertyInfoForDynamicPropertyAnnotation, propertyInfo.PropertyType.Name, "IDictionary<string, object>");
		}
		PropertyInfo = propertyInfo;
	}
}
