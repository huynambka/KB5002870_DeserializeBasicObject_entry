using System;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x02000296 RID: 662
	[Flags]
	internal enum SPAuditSuppressionFlags
	{
		// Token: 0x04001647 RID: 5703
		None = 0,
		// Token: 0x04001648 RID: 5704
		SkipSharingPolicyAudit = 1,
		// Token: 0x04001649 RID: 5705
		SkipSharingEventsAudit = 2,
		// Token: 0x0400164A RID: 5706
		SkipFileAccessedAudit = 3
	}
}
