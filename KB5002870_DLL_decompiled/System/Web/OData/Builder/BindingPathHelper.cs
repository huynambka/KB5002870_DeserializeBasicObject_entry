using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Http;

namespace System.Web.OData.Builder;

internal static class BindingPathHelper
{
	public static string ConvertBindingPath(this IEnumerable<MemberInfo> bindingPath)
	{
		if (bindingPath == null)
		{
			throw Error.ArgumentNull("bindingPath");
		}
		return string.Join("/", bindingPath.Select((MemberInfo e) => e.GetQualifiedName()));
	}

	private static string GetQualifiedName(this MemberInfo memberInfo)
	{
		Type type = memberInfo as Type;
		if (!(type != null))
		{
			return memberInfo.Name;
		}
		return type.Namespace + "." + type.Name;
	}
}
