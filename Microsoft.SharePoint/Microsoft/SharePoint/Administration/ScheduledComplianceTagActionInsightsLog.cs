using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000A4 RID: 164
	internal class ScheduledComplianceTagActionInsightsLog : SPSimpleUsageEvent
	{
		// Token: 0x060004E9 RID: 1257 RVA: 0x00080E0C File Offset: 0x0007F00C
		public ScheduledComplianceTagActionInsightsLog(Guid pTenantId, Guid pTagId, string pTagName, bool pAutoDelete, bool pBlockDelete, bool pBlockEdit, int pTagDuration, string pReviewerEmail)
		{
			this.TenantId = pTenantId;
			this.TagId = pTagId;
			this.TagName = pTagName;
			this.AutoDelete = pAutoDelete;
			this.BlockDelete = pBlockDelete;
			this.BlockEdit = pBlockEdit;
			this.TagDuration = pTagDuration;
			this.ReviewerEmail = pReviewerEmail;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00080E5C File Offset: 0x0007F05C
		internal ScheduledComplianceTagActionInsightsLog()
		{
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x00080E64 File Offset: 0x0007F064
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "TenantId", this.TenantId },
					{ "TagId", this.TagId },
					{ "TagName", this.TagName },
					{ "AutoDelete", this.AutoDelete },
					{ "BlockDelete", this.BlockDelete },
					{ "BlockEdit", this.BlockEdit },
					{ "TagDuration", this.TagDuration },
					{ "ReviewerEmail", this.ReviewerEmail }
				};
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00080F1E File Offset: 0x0007F11E
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ScheduledComplianceTagActionInsightsLog", this.PropertyDictionary);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00080F30 File Offset: 0x0007F130
		public static void WriteLog(Guid pTenantId, Guid pTagId, string pTagName, bool pAutoDelete, bool pBlockDelete, bool pBlockEdit, int pTagDuration, string pReviewerEmail)
		{
			SPSimpleUsageEventLog.WriteLog("ScheduledComplianceTagActionInsightsLog", new Dictionary<string, object>
			{
				{ "TenantId", pTenantId },
				{ "TagId", pTagId },
				{ "TagName", pTagName },
				{ "AutoDelete", pAutoDelete },
				{ "BlockDelete", pBlockDelete },
				{ "BlockEdit", pBlockEdit },
				{ "TagDuration", pTagDuration },
				{ "ReviewerEmail", pReviewerEmail }
			});
		}

		// Token: 0x0400047B RID: 1147
		internal Guid TenantId;

		// Token: 0x0400047C RID: 1148
		internal Guid TagId;

		// Token: 0x0400047D RID: 1149
		internal string TagName;

		// Token: 0x0400047E RID: 1150
		internal bool AutoDelete;

		// Token: 0x0400047F RID: 1151
		internal bool BlockDelete;

		// Token: 0x04000480 RID: 1152
		internal bool BlockEdit;

		// Token: 0x04000481 RID: 1153
		internal int TagDuration;

		// Token: 0x04000482 RID: 1154
		internal string ReviewerEmail;
	}
}
