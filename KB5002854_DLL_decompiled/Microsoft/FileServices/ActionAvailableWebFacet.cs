using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "availableOnWeb", RequiredRight = ResourceRight.None, ServerTypeId = "17490eae-9002-4b72-a011-26366ab2f3c3", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class ActionAvailableWebFacet
{
	internal ActionAvailableWebFacet()
	{
	}
}
