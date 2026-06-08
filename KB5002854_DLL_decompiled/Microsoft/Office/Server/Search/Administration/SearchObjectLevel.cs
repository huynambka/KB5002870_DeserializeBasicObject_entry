using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Administration;

[ClientCallableType(Name = "SearchObjectLevel", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public enum SearchObjectLevel
{
	SPWeb,
	SPSite,
	SPSiteSubscription,
	Ssa
}
