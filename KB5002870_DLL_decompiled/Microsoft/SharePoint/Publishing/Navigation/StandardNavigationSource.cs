using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ClientCallableType(ServerTypeId = "CFCD03EF-D303-416D-AC74-54B7822AE06D", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public enum StandardNavigationSource
{
	Unknown,
	PortalProvider,
	TaxonomyProvider,
	InheritFromParentWeb
}
