using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002142 RID: 8514
	[SubsetCallableType]
	[Flags]
	public enum SPRedirectFlags
	{
		// Token: 0x0400D927 RID: 55591
		Default = 0,
		// Token: 0x0400D928 RID: 55592
		CheckUrl = 0,
		// Token: 0x0400D929 RID: 55593
		Static = 1,
		// Token: 0x0400D92A RID: 55594
		Trusted = 2,
		// Token: 0x0400D92B RID: 55595
		RelativeToLayoutsPage = 5,
		// Token: 0x0400D92C RID: 55596
		[Obsolete("Please use globalized pages in the root layouts directory instead.")]
		RelativeToLocalizedLayoutsPage = 13,
		// Token: 0x0400D92D RID: 55597
		UseSource = 16,
		// Token: 0x0400D92E RID: 55598
		DoNotEndResponse = 32,
		// Token: 0x0400D92F RID: 55599
		DoNotEncodeUrl = 64,
		// Token: 0x0400D930 RID: 55600
		DoNotInitWeb = 128,
		// Token: 0x0400D931 RID: 55601
		AttemptMDSNavigate = 256,
		// Token: 0x0400D932 RID: 55602
		RetainUrlHash = 512,
		// Token: 0x0400D933 RID: 55603
		ForceNonMDSRedirect = 1024,
		// Token: 0x0400D934 RID: 55604
		AllowWebRelativeSource = 2048
	}
}
