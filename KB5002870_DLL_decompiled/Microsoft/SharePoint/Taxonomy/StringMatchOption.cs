using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "20242A1C-19CC-4125-9618-1F540DAA2057", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public enum StringMatchOption
{
	StartsWith,
	ExactMatch
}
