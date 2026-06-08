using System;

namespace Microsoft.Office.Word.Server.Powershell;

internal static class PowershellHelper
{
	internal static bool IsPropertyInRange<T>(this T value, T min, T max, LocStringId errorStringId, out Exception exc) where T : struct, IComparable<T>
	{
		exc = null;
		if (value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0)
		{
			return true;
		}
		string message = ResourceHelper.FormatString(errorStringId, min, max);
		exc = new ArgumentException(message);
		return false;
	}

	internal static bool IsOptionalPropertyInRange<T>(this T? optionalValue, T min, T max, LocStringId errorStringId, out Exception exc) where T : struct, IComparable<T>
	{
		exc = null;
		if (!optionalValue.HasValue)
		{
			return true;
		}
		return optionalValue.Value.IsPropertyInRange(min, max, errorStringId, out exc);
	}
}
