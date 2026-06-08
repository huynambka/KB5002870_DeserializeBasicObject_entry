using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "6abc7861-5ad4-4354-94fb-3dda8cd47ae4", ValueObject = true)]
public class ProjectDetailPageCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public int Position { get; set; }

	[ClientCallableProperty]
	public bool IsCreate { get; set; }
}
