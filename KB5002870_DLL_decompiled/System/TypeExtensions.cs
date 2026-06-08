using System.ComponentModel;

namespace System;

[EditorBrowsable(EditorBrowsableState.Never)]
internal static class TypeExtensions
{
	public static bool IsNullable(this Type type)
	{
		if (type.IsValueType)
		{
			if (type.IsGenericType)
			{
				return type.GetGenericTypeDefinition() == typeof(Nullable<>);
			}
			return false;
		}
		return true;
	}
}
