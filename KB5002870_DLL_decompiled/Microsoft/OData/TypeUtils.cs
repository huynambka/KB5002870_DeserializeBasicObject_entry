using System;

namespace Microsoft.OData;

internal static class TypeUtils
{
	internal static bool IsNullableType(Type type)
	{
		if (type.IsGenericType())
		{
			return (object)type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}
		return false;
	}

	internal static Type GetNonNullableType(Type type)
	{
		return Nullable.GetUnderlyingType(type) ?? type;
	}

	internal static Type GetNullableType(Type type)
	{
		if (!TypeAllowsNull(type))
		{
			type = typeof(Nullable<>).MakeGenericType(type);
		}
		return type;
	}

	internal static bool TypeAllowsNull(Type type)
	{
		if (type.IsValueType())
		{
			return IsNullableType(type);
		}
		return true;
	}

	internal static bool AreTypesEquivalent(Type typeA, Type typeB)
	{
		if ((object)typeA == null || (object)typeB == null)
		{
			return false;
		}
		return (object)typeA == typeB;
	}
}
