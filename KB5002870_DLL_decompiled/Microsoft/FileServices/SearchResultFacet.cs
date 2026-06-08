using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "searchResult", RequiredRight = ResourceRight.None, ServerTypeId = "DB3AA7FD-9892-4A66-BE98-C73B07E0C34E", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class SearchResultFacet
{
	internal SearchResultFacet()
	{
	}
}
