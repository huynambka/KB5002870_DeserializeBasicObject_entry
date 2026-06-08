using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "080392fb-e06a-4086-bf2e-c5dbac5dc2e4", ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful), ValueObject = true)]
public class TaskPlanLinksCreationInformation
{
	[ClientCallableProperty]
	public string PlanId { get; set; }

	[ClientCallableProperty]
	public Guid GroupId { get; set; }
}
