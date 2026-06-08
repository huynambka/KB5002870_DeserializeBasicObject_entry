using System;

namespace Microsoft.Office.Audit.Schema.SLAPI.MailSubmission
{
	// Token: 0x02000341 RID: 833
	public enum FilterPolicyType
	{
		// Token: 0x04001D3A RID: 7482
		None,
		// Token: 0x04001D3B RID: 7483
		MailFlowRule,
		// Token: 0x04001D3C RID: 7484
		SafeSender,
		// Token: 0x04001D3D RID: 7485
		BlockedSender,
		// Token: 0x04001D3E RID: 7486
		AdvancedSpamFilteringOption,
		// Token: 0x04001D3F RID: 7487
		SenderDomainAllowList,
		// Token: 0x04001D40 RID: 7488
		SenderDomainBlockList
	}
}
