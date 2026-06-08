using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public static class CalendarConstants
{
	[ClientCallableType(ServerTypeId = "3340078C-9CFA-430A-BF29-1F98505CD7F6")]
	public enum CalendarRecurrenceType
	{
		Daily,
		DailySkip,
		Weekly,
		Monthly,
		Yearly
	}

	[Flags]
	public enum CalendarRecurrenceDays
	{
		Sunday = 1,
		Monday = 2,
		Tuesday = 4,
		Wednesday = 8,
		Thursday = 0x10,
		Friday = 0x20,
		Saturday = 0x40
	}

	public enum CalendarExceptionNumericalPosition
	{
		First,
		Second,
		Third,
		Fourth,
		Last
	}

	public const int MaximumCalendarNameLength = 51;

	public const int MaximumOccurences = 999;

	public const int MaxCalendarItemNameLength = 256;

	public const int OneHourOfCapacity = 600000;

	private static readonly char[] _InvalidCharacters = new char[1] { '&' };

	public static char[] InvalidCharacters()
	{
		return (char[])_InvalidCharacters.Clone();
	}
}
