using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "AF30DDDC-CD0D-4C2F-A6CD-9B725E6D70D2", ValueObject = true)]
public class TimeSheetWorkCreationInformation
{
	[ClientCallableProperty]
	public DateTime Start { get; set; }

	[ClientCallableProperty]
	public DateTime End { get; set; }

	[ClientCallableProperty]
	public string Comment { get; set; }

	[ClientCallableProperty]
	public string ActualWork { get; set; }

	[ClientCallableProperty]
	public string NonBillableWork { get; set; }

	[ClientCallableProperty]
	public string NonBillableOvertimeWork { get; set; }

	[ClientCallableProperty]
	public string OvertimeWork { get; set; }

	[ClientCallableProperty]
	public string PlannedWork { get; set; }
}
