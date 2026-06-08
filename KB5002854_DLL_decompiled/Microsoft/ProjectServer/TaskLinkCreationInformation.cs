using System;
using Microsoft.Office.Project.Scheduling;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "735B458F-32E6-4629-A7A5-ECC8451E2FE1", ValueObject = true)]
public class TaskLinkCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public DependencyType DependencyType { get; set; }

	[ClientCallableProperty]
	public string LinkLagDuration { get; set; }

	[ClientCallableProperty]
	public Guid StartId { get; set; }

	[ClientCallableProperty]
	public Guid EndId { get; set; }
}
