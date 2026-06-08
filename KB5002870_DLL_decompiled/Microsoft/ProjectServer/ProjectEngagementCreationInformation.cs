using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "f16468f3-36d1-4840-9ead-b271168a7870", ValueObject = true)]
public class ProjectEngagementCreationInformation : EngagementCreationInformation
{
	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public EnterpriseResource Resource { get; set; }

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public override Guid ResourceId { get; set; }

	public ProjectEngagementCreationInformation()
	{
		base.Status = EngagementStatus.Draft;
	}
}
