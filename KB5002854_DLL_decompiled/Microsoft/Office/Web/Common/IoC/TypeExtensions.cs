using System;

namespace Microsoft.Office.Web.Common.IoC;

public static class TypeExtensions
{
	public static string GetName(this Type type)
	{
		return type.FullName;
	}
}
