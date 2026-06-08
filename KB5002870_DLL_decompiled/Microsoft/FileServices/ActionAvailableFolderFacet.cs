using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "availableOnFolder", RequiredRight = ResourceRight.None, ServerTypeId = "6E9D6398-02A7-4BF7-B8F7-8A8D8D94EF14", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class ActionAvailableFolderFacet
{
	internal ActionAvailableFolderFacet()
	{
	}
}
