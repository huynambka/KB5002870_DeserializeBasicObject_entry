using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006AA RID: 1706
	internal interface ISPCorporateCatalogProxy
	{
		// Token: 0x06004331 RID: 17201
		List<InternalAppStateInfo> GetAppStateInfoCollection(Guid webApplicationId, Guid subscriptionId);
	}
}
