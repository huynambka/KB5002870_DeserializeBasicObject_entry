using System;

namespace Microsoft.Office.Server.Search.Administration;

[Flags]
public enum DaysOfWeek
{
	Sunday = 1,
	Monday = 2,
	Tuesday = 4,
	Wednesday = 8,
	Thursday = 0x10,
	Friday = 0x20,
	Saturday = 0x40,
	Everyday = 0x7F,
	Weekdays = 0x3E,
	Weekends = 0x41
}
