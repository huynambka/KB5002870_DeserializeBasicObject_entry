using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "F9C5FE6F-1A1B-4134-BC78-C145400F9B58", ValueObject = true)]
public class AssignmentCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public Guid TaskId { get; set; }

	[ClientCallableProperty]
	public Guid ResourceId { get; set; }

	[ClientCallableProperty]
	public string Notes { get; set; }

	[ClientCallableProperty]
	public DateTime Start { get; set; }

	[ClientCallableProperty]
	public DateTime Finish { get; set; }
}
