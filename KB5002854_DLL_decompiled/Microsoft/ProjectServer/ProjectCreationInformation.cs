using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "1E88D96B-47F5-44CA-B0D2-7E8309CD03A8", ValueObject = true)]
public class ProjectCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public Guid EnterpriseProjectTypeId { get; set; }

	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public string Description { get; set; }

	[ClientCallableProperty]
	public DateTime Start { get; set; }

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal Guid WebId { get; set; }

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal Guid ListId { get; set; }

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SPList TaskList { get; set; }
}
