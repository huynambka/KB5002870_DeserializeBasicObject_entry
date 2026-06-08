using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "8d15d7ed-7a87-4f41-9faa-a24acf12793c", ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful), ValueObject = true)]
public class EntityLinkCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public EntityLinks.EntityLinkType EntityLinkType { get; set; }

	[ClientCallableProperty]
	public string Url { get; set; }

	[ClientCallableProperty]
	public string Label { get; set; }
}
