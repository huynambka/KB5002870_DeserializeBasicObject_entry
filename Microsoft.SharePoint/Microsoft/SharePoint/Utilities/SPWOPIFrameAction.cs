using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002161 RID: 8545
	[ClientCallableType]
	public enum SPWOPIFrameAction
	{
		// Token: 0x0400D98F RID: 55695
		View,
		// Token: 0x0400D990 RID: 55696
		Edit,
		// Token: 0x0400D991 RID: 55697
		MobileView,
		// Token: 0x0400D992 RID: 55698
		InteractivePreview,
		// Token: 0x0400D993 RID: 55699
		Syndicate,
		// Token: 0x0400D994 RID: 55700
		LegacyWebService
	}
}
