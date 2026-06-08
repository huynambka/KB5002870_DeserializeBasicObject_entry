using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "4a670666-e25a-42a5-aaf1-f517d9fdae9a", ValueObject = true)]
public class EnterpriseResourceCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public EnterpriseResourceType ResourceType { get; set; }

	[ClientCallableProperty]
	public bool IsGeneric { get; set; }

	[ClientCallableProperty]
	public bool IsBudget { get; set; }

	[ClientCallableProperty]
	public bool IsInactive { get; set; }
}
