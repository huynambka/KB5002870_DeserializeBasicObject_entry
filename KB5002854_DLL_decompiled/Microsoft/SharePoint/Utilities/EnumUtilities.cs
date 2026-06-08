using System;

namespace Microsoft.SharePoint.Utilities;

internal static class EnumUtilities
{
	internal static bool IsValidEnumType<TType>(TType value)
	{
		foreach (TType value2 in Enum.GetValues(typeof(TType)))
		{
			if (value.Equals(value2))
			{
				return true;
			}
		}
		return false;
	}

	internal static TType EnsureValueIsValid<TType>(TType value)
	{
		if (IsValidEnumType(value))
		{
			return value;
		}
		return default(TType);
	}
}
