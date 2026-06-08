using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E19 RID: 7705
	[ClientCallableType]
	internal enum RemoveItemsFromSharedWithMeViewErrorCode
	{
		// Token: 0x0400C708 RID: 50952
		Success,
		// Token: 0x0400C709 RID: 50953
		InvalidListItem = -1,
		// Token: 0x0400C70A RID: 50954
		InvalidItemSharing = -2,
		// Token: 0x0400C70B RID: 50955
		UnableToRemoveItem = -3
	}
}
