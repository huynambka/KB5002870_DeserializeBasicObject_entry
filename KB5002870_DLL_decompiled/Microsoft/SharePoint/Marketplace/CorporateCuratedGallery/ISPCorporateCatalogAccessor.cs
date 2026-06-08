using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal interface ISPCorporateCatalogAccessor : IDisposable
{
	List<InternalAppStateInfo> GetAppStates(ref string pagingInfo);

	List<SPAppMetadata> GetApps(SPAppSubtype subtype, string category, CorporateCatalogSortOption sort, string keyword, uint maxApp, out bool tooManyApps);

	List<SPCorporateCatalogAppMetadata> GetAllApps(uint maxApp);

	List<SPAppMetadata> GetFeaturedApps(SPAppSubtype subtype, uint maxApp);

	SPAppMetadataDetail GetAppDetailsByProductID(Guid productID);

	List<OfficeCategory> GetCategories();
}
