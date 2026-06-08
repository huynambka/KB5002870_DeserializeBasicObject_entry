using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200142B RID: 5163
	[Obsolete("This member is obsolete.", false)]
	[SubsetCallableType]
	[SubsetCallableIncludeObsoleteMember]
	public enum SPFileConversionResult
	{
		// Token: 0x04008461 RID: 33889
		Success,
		// Token: 0x04008462 RID: 33890
		AlreadyCompleted,
		// Token: 0x04008463 RID: 33891
		Pending,
		// Token: 0x04008464 RID: 33892
		AccessDenied,
		// Token: 0x04008465 RID: 33893
		NotAvailable,
		// Token: 0x04008466 RID: 33894
		Blocked,
		// Token: 0x04008467 RID: 33895
		BackendUnavailable,
		// Token: 0x04008468 RID: 33896
		Failure
	}
}
