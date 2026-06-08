using System;
using System.Reflection;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.Extended.Administration.Common;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal static class SearchAdminExceptionsToString
{
	internal static string KeywordExceptionToString(this Enum value)
	{
		Type type = value.GetType();
		FieldInfo field = type.GetField(value.ToString());
		SearchAdminExceptionAttribute[] array = field.GetCustomAttributes(typeof(SearchAdminExceptionAttribute), inherit: false) as SearchAdminExceptionAttribute[];
		if (array.Length <= 0)
		{
			return null;
		}
		return StringResourceManager.GetStringByStringId(array[0].SearchAdminExceptionString);
	}
}
