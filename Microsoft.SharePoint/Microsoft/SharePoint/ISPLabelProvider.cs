using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x020014C9 RID: 5321
	internal interface ISPLabelProvider
	{
		// Token: 0x0600D7E9 RID: 55273
		ISPLabel GetLabelById(SPSiteSubscription siteSubscription, SPWebApplication webApplication, string labelId);
	}
}
