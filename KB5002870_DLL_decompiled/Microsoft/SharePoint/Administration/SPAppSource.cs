using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "AppSource")]
public enum SPAppSource
{
	InvalidSource,
	Marketplace,
	CorporateCatalog,
	DeveloperSite,
	ObjectModel,
	RemoteObjectModel,
	SiteCollectionCorporateCatalog
}
