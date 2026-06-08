using System;

namespace Microsoft.Office.Project.Server.Base;

internal static class DateTimeExtensions
{
	public static DateTime GetEndOfDay(this DateTime dateTime)
	{
		return dateTime.Date.AddDays(1.0);
	}
}
