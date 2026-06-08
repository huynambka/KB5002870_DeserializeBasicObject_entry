using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001C93 RID: 7315
	internal interface ISPCorporateCatalogAccessor : IDisposable
	{
		// Token: 0x06012141 RID: 74049
		List<InternalAppStateInfo> GetAppStates(ref string pagingInfo);

		// Token: 0x06012142 RID: 74050
		List<SPAppMetadata> GetApps(SPAppSubtype subtype, string category, CorporateCatalogSortOption sort, string keyword, uint maxApp, out bool tooManyApps);

		// Token: 0x06012143 RID: 74051
		List<SPCorporateCatalogAppMetadata> GetAllApps(uint maxApp);

		// Token: 0x06012144 RID: 74052
		List<SPAppMetadata> GetFeaturedApps(SPAppSubtype subtype, uint maxApp);

		// Token: 0x06012145 RID: 74053
		SPAppMetadataDetail GetAppDetailsByProductID(Guid productID);

		// Token: 0x06012146 RID: 74054
		List<OfficeCategory> GetCategories();
	}
}
