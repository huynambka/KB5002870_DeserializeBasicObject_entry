using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "0f8b15a8-98aa-4751-ade9-9be047406427", ValueObject = true)]
public class PhaseCreationInformation
{
	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public string Description { get; set; }
}
