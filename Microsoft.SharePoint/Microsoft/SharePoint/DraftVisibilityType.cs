using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014D5 RID: 5333
	[ClientCallableType]
	[SubsetCallableType]
	public enum DraftVisibilityType
	{
		// Token: 0x04008864 RID: 34916
		Reader,
		// Token: 0x04008865 RID: 34917
		Author,
		// Token: 0x04008866 RID: 34918
		Approver
	}
}
