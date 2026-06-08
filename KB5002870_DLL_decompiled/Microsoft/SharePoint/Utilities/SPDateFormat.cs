using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "DateTimeFormat")]
[SubsetCallableType]
public enum SPDateFormat
{
	DateTime,
	DateOnly,
	TimeOnly,
	ISO8601,
	MonthDayOnly,
	MonthYearOnly,
	LongDate,
	UnknownFormat
}
