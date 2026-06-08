using System.Globalization;

namespace Microsoft.SharePoint.SharedClient;

internal class TimelineViewDefaultCalculations
{
	internal static int ParseInvariant(string value)
	{
		return int.Parse(value, CultureInfo.InvariantCulture);
	}

	internal static int IntFromUInt(int num, int defaulValue)
	{
		if (num < 0)
		{
			return defaulValue;
		}
		if (num > 4294967296L)
		{
			return defaulValue;
		}
		if (num > int.MaxValue)
		{
			num = (int)(num - 4294967296L);
		}
		return num;
	}

	internal static string ARGBtoRGB(string argbValue)
	{
		if (argbValue == null || argbValue.Length == 0)
		{
			return "#FFFFFF";
		}
		if (argbValue.Length == 8)
		{
			return "#" + argbValue.Substring(2);
		}
		return argbValue;
	}
}
