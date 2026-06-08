using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200134D RID: 4941
	[ClientCallableType(Name = "PolicyTipUserAction")]
	[SubsetCallableType]
	internal enum SPPolicyTipUserAction
	{
		// Token: 0x0400745F RID: 29791
		Override,
		// Token: 0x04007460 RID: 29792
		ReportFalsePositive
	}
}
