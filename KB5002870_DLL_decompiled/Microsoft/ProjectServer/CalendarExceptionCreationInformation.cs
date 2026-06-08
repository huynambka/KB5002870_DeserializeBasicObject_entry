using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "15A86477-A9F6-4E4D-9DA9-1603B15D95C8", ValueObject = true)]
public class CalendarExceptionCreationInformation
{
	[ClientCallableProperty]
	public DateTime Finish { get; set; }

	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public CalendarRecurrenceDays RecurrenceDays { get; set; }

	[ClientCallableProperty]
	public int RecurrenceFrequency { get; set; }

	[ClientCallableProperty]
	public int RecurrenceMonth { get; set; }

	[ClientCallableProperty]
	public int RecurrenceMonthDay { get; set; }

	[ClientCallableProperty]
	public CalendarRecurrenceWeek RecurrenceWeek { get; set; }

	[ClientCallableProperty]
	public CalendarConstants.CalendarRecurrenceType RecurrenceType { get; set; }

	[ClientCallableProperty]
	public int Shift1Finish { get; set; }

	[ClientCallableProperty]
	public int Shift1Start { get; set; }

	[ClientCallableProperty]
	public int Shift2Finish { get; set; }

	[ClientCallableProperty]
	public int Shift2Start { get; set; }

	[ClientCallableProperty]
	public int Shift3Finish { get; set; }

	[ClientCallableProperty]
	public int Shift3Start { get; set; }

	[ClientCallableProperty]
	public int Shift4Finish { get; set; }

	[ClientCallableProperty]
	public int Shift4Start { get; set; }

	[ClientCallableProperty]
	public int Shift5Finish { get; set; }

	[ClientCallableProperty]
	public int Shift5Start { get; set; }

	[ClientCallableProperty]
	public DateTime Start { get; set; }
}
