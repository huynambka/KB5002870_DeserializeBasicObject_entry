using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "0937CC31-9893-4F00-A3D8-D072304A785A", ValueObject = true)]
public class PlanAssignmentIntervalCreationInformation
{
	[ClientCallableProperty]
	public DateTime Interval { get; set; }

	[ClientCallableProperty]
	public string Duration { get; set; }
}
