using Microsoft.SharePoint.Administration.DatabaseProvider;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal static class DatabaseProviderUtils
{
	internal static PackageSource PackageSourceFromSPAppSource(SPAppSource source)
	{
		return source switch
		{
			SPAppSource.Marketplace => PackageSource.Marketplace, 
			SPAppSource.CorporateCatalog => PackageSource.CorporateCatalog, 
			SPAppSource.DeveloperSite => PackageSource.DeveloperSite, 
			SPAppSource.ObjectModel => PackageSource.ObjectModel, 
			SPAppSource.RemoteObjectModel => PackageSource.RemoteObjectModel, 
			SPAppSource.SiteCollectionCorporateCatalog => PackageSource.SiteCollectionCorporateCatalog, 
			_ => PackageSource.InvalidSource, 
		};
	}
}
