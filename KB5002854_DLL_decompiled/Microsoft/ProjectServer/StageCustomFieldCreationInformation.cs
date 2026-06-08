using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "ee2262c3-3fff-414e-98b2-44f850fef529", ValueObject = true)]
public class StageCustomFieldCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public bool ReadOnly { get; set; }

	[ClientCallableProperty]
	public bool Required { get; set; }
}
