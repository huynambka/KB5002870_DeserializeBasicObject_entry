using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "46B2E157-F944-44FC-84E9-292B0595C1DE", ValueObject = true)]
public class StatusTaskCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public Guid ParentId { get; set; }

	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public DateTime Start { get; set; }

	[ClientCallableProperty]
	public DateTime Finish { get; set; }

	[ClientCallableProperty]
	public string Work { get; set; }
}
