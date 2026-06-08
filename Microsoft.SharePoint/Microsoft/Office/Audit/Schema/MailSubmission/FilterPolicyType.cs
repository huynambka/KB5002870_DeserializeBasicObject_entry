using System;

namespace Microsoft.Office.Audit.Schema.MailSubmission
{
	// Token: 0x0200033C RID: 828
	public enum FilterPolicyType
	{
		// Token: 0x04001CFF RID: 7423
		None,
		// Token: 0x04001D00 RID: 7424
		MailFlowRule,
		// Token: 0x04001D01 RID: 7425
		SafeSender,
		// Token: 0x04001D02 RID: 7426
		BlockedSender,
		// Token: 0x04001D03 RID: 7427
		AdvancedSpamFilteringOption,
		// Token: 0x04001D04 RID: 7428
		SenderDomainAllowList,
		// Token: 0x04001D05 RID: 7429
		SenderDomainBlockList
	}
}
