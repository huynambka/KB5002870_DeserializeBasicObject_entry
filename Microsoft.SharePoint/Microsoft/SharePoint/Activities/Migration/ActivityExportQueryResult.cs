using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities.Migration
{
	// Token: 0x0200022A RID: 554
	internal class ActivityExportQueryResult
	{
		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x001C7543 File Offset: 0x001C5743
		// (set) Token: 0x06001D6A RID: 7530 RVA: 0x001C754B File Offset: 0x001C574B
		internal IList<ActivityExportImportData> Activities { get; private set; }

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001D6B RID: 7531 RVA: 0x001C7554 File Offset: 0x001C5754
		// (set) Token: 0x06001D6C RID: 7532 RVA: 0x001C755C File Offset: 0x001C575C
		internal string SkipToken { get; private set; }

		// Token: 0x06001D6D RID: 7533 RVA: 0x001C7565 File Offset: 0x001C5765
		internal ActivityExportQueryResult(IList<ActivityExportImportData> activities, string skipToken)
		{
			this.Activities = activities;
			this.SkipToken = skipToken;
		}
	}
}
