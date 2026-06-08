using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "69B89190-B8DC-4025-B0D1-A81E4CBD605C", ValueObject = true)]
public class ProjectResourceCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public string Account { get; set; }

	[ClientCallableProperty]
	public string Email { get; set; }

	[ClientCallableProperty]
	public string Notes { get; set; }
}
