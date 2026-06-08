using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Navigation.REST;

[ClientCallableType(Name = "PublishingNavigationProviderType", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{B41843BF-7AC6-4DD8-96AA-D955ADD965BF}", IsBeta = true)]
internal enum PublishingNavigationProviderType
{
	InvalidSiteMapProvider,
	PortalSiteMapProvider,
	TaxonomySiteMapProvider
}
