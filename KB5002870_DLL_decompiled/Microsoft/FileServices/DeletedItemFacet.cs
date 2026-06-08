using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "deleted", RequiredRight = ResourceRight.None, ServerTypeId = "FF78D3F6-A274-4531-8E79-BE01C3D4FDDD", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class DeletedItemFacet
{
	[ClientCallableProperty(Name = "state", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string State => "deleted";

	internal DeletedItemFacet()
	{
	}
}
