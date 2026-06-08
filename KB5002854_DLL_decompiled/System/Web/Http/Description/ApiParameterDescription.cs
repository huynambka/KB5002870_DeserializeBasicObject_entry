using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;

namespace System.Web.Http.Description;

public class ApiParameterDescription
{
	public string Name { get; set; }

	public string Documentation { get; set; }

	public ApiParameterSource Source { get; set; }

	public HttpParameterDescriptor ParameterDescriptor { get; set; }

	internal IEnumerable<PropertyInfo> GetBindableProperties()
	{
		return GetBindableProperties(ParameterDescriptor.ParameterType);
	}

	internal bool CanConvertPropertiesFromString()
	{
		return GetBindableProperties().All((PropertyInfo p) => TypeHelper.CanConvertFromString(p.PropertyType));
	}

	internal static IEnumerable<PropertyInfo> GetBindableProperties(Type type)
	{
		return from p in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
			where p.GetGetMethod() != null && p.GetSetMethod() != null
			select p;
	}
}
