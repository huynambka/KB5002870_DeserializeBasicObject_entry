using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "5E2B3370-C655-4803-ACD8-B3705905E433", ValueObject = true)]
public class EventHandlerCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public int EventId { get; set; }

	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public int Order { get; set; }

	[ClientCallableProperty]
	public string Description { get; set; }

	[ClientCallableProperty]
	public Uri EndpointUrl { get; set; }

	[ClientCallableProperty]
	public string AssemblyName { get; set; }

	[ClientCallableProperty]
	public string ClassName { get; set; }
}
