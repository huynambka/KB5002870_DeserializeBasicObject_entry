using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UserCustomActionEntityData", ServerTypeId = "{e05a84c0-6fc5-4ae7-be02-f5ac421a5bf6}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal class SPUserCustomActionEntityData
{
	[ClientCallable]
	public string Name { get; set; }

	[ClientCallable]
	public string Description { get; set; }

	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public string Location { get; set; }

	[ClientCallable]
	public string Url { get; set; }
}
