using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal interface ISPCorporateCatalogProxy
{
	List<InternalAppStateInfo> GetAppStateInfoCollection(Guid webApplicationId, Guid subscriptionId);
}
