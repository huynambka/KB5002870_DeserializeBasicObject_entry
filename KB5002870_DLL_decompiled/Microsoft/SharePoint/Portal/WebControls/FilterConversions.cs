using System;
using System.Globalization;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class FilterConversions
{
	public static string DateToString(DateTime date)
	{
		string text = ((date.TimeOfDay.Ticks == 0) ? "yyyy-MM-dd" : "yyyy-MM-dd HH\\:mm\\:ss");
		return date.ToString(text, CultureInfo.InvariantCulture);
	}

	public static DateTime StringToDate(string s)
	{
		if (!DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return DateTime.MaxValue;
		}
		return result;
	}
}
