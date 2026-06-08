using System;
using Microsoft.SharePoint.Administration.DatabaseProvider;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CDC RID: 3292
	internal static class DatabaseProviderUtils
	{
		// Token: 0x06008D56 RID: 36182 RVA: 0x003E0324 File Offset: 0x003DE524
		internal static PackageSource PackageSourceFromSPAppSource(SPAppSource source)
		{
			switch (source)
			{
			case SPAppSource.Marketplace:
				return PackageSource.Marketplace;
			case SPAppSource.CorporateCatalog:
				return PackageSource.CorporateCatalog;
			case SPAppSource.DeveloperSite:
				return PackageSource.DeveloperSite;
			case SPAppSource.ObjectModel:
				return PackageSource.ObjectModel;
			case SPAppSource.RemoteObjectModel:
				return PackageSource.RemoteObjectModel;
			case SPAppSource.SiteCollectionCorporateCatalog:
				return PackageSource.SiteCollectionCorporateCatalog;
			default:
				return PackageSource.InvalidSource;
			}
		}
	}
}
