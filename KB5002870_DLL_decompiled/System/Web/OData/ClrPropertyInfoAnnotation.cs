using System.Reflection;
using System.Web.Http;

namespace System.Web.OData;

public class ClrPropertyInfoAnnotation
{
	public PropertyInfo ClrPropertyInfo { get; private set; }

	public ClrPropertyInfoAnnotation(PropertyInfo clrPropertyInfo)
	{
		if (clrPropertyInfo == null)
		{
			throw Error.ArgumentNull("clrPropertyInfo");
		}
		ClrPropertyInfo = clrPropertyInfo;
	}
}
