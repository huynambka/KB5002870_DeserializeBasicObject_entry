using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000123 RID: 291
	internal class RetentionSnapshotLog : BaseSlapiEvent
	{
		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x00092954 File Offset: 0x00090B54
		// (set) Token: 0x06000E0F RID: 3599 RVA: 0x0009295C File Offset: 0x00090B5C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime RetentionStartTime { get; private set; }

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x00092965 File Offset: 0x00090B65
		// (set) Token: 0x06000E11 RID: 3601 RVA: 0x0009296D File Offset: 0x00090B6D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime RetentionEndTime { get; private set; }

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x00092976 File Offset: 0x00090B76
		// (set) Token: 0x06000E13 RID: 3603 RVA: 0x0009297E File Offset: 0x00090B7E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int DeleteItemCount { get; private set; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x00092987 File Offset: 0x00090B87
		// (set) Token: 0x06000E15 RID: 3605 RVA: 0x0009298F File Offset: 0x00090B8F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TagDeleteItemCount { get; private set; }

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x00092998 File Offset: 0x00090B98
		// (set) Token: 0x06000E17 RID: 3607 RVA: 0x000929A0 File Offset: 0x00090BA0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ApplyTagItemCount { get; private set; }

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x000929A9 File Offset: 0x00090BA9
		// (set) Token: 0x06000E19 RID: 3609 RVA: 0x000929B1 File Offset: 0x00090BB1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ResetTagItemCount { get; private set; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x000929BA File Offset: 0x00090BBA
		// (set) Token: 0x06000E1B RID: 3611 RVA: 0x000929C2 File Offset: 0x00090BC2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int DelayedDeletionItemsCount { get; private set; }

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x000929CB File Offset: 0x00090BCB
		// (set) Token: 0x06000E1D RID: 3613 RVA: 0x000929D3 File Offset: 0x00090BD3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int DaysBetweenLastRun { get; private set; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x000929DC File Offset: 0x00090BDC
		// (set) Token: 0x06000E1F RID: 3615 RVA: 0x000929E4 File Offset: 0x00090BE4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int StartReviewItemCount { get; private set; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x000929ED File Offset: 0x00090BED
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x000929F5 File Offset: 0x00090BF5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CompleteReviewItemCount { get; private set; }

		// Token: 0x06000E22 RID: 3618 RVA: 0x00092A00 File Offset: 0x00090C00
		public RetentionSnapshotLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("RetentionStartTime", out obj) && obj is DateTime)
			{
				this.RetentionStartTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("RetentionEndTime", out obj) && obj is DateTime)
			{
				this.RetentionEndTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("DeleteItemCount", out obj) && obj is int)
			{
				this.DeleteItemCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("TagDeleteItemCount", out obj) && obj is int)
			{
				this.TagDeleteItemCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ApplyTagItemCount", out obj) && obj is int)
			{
				this.ApplyTagItemCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ResetTagItemCount", out obj) && obj is int)
			{
				this.ResetTagItemCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("DelayedDeletionItemsCount", out obj) && obj is int)
			{
				this.DelayedDeletionItemsCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("DaysBetweenLastRun", out obj) && obj is int)
			{
				this.DaysBetweenLastRun = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("StartReviewItemCount", out obj) && obj is int)
			{
				this.StartReviewItemCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CompleteReviewItemCount", out obj) && obj is int)
			{
				this.CompleteReviewItemCount = (int)obj;
			}
		}
	}
}
