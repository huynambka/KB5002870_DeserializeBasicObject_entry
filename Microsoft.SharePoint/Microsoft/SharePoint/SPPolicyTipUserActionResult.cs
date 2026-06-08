using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200134E RID: 4942
	[SubsetCallableType]
	[ClientCallableType(Name = "PolicyTipUserActionResult")]
	internal enum SPPolicyTipUserActionResult
	{
		// Token: 0x04007462 RID: 29794
		None,
		// Token: 0x04007463 RID: 29795
		FalsePositiveReported,
		// Token: 0x04007464 RID: 29796
		Overridden,
		// Token: 0x04007465 RID: 29797
		FalsePositiveReportedAndOverridden
	}
}
