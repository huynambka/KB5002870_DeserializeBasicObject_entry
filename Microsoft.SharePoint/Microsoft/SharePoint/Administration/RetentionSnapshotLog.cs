using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000096 RID: 150
	internal class RetentionSnapshotLog : SPSimpleUsageEvent
	{
		// Token: 0x060004A3 RID: 1187 RVA: 0x0007EF38 File Offset: 0x0007D138
		public RetentionSnapshotLog(Guid pSiteSubscriptionId, DateTime pRetentionStartTime, DateTime pRetentionEndTime, int pDeleteItemCount, int pTagDeleteItemCount, int pApplyTagItemCount, int pResetTagItemCount, int pDelayedDeletionItemsCount, int pDaysBetweenLastRun, int pStartReviewItemCount, int pCompleteReviewItemCount)
		{
			this.SiteSubscriptionId = pSiteSubscriptionId;
			this.RetentionStartTime = pRetentionStartTime;
			this.RetentionEndTime = pRetentionEndTime;
			this.DeleteItemCount = pDeleteItemCount;
			this.TagDeleteItemCount = pTagDeleteItemCount;
			this.ApplyTagItemCount = pApplyTagItemCount;
			this.ResetTagItemCount = pResetTagItemCount;
			this.DelayedDeletionItemsCount = pDelayedDeletionItemsCount;
			this.DaysBetweenLastRun = pDaysBetweenLastRun;
			this.StartReviewItemCount = pStartReviewItemCount;
			this.CompleteReviewItemCount = pCompleteReviewItemCount;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0007EFA0 File Offset: 0x0007D1A0
		internal RetentionSnapshotLog()
		{
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0007EFA8 File Offset: 0x0007D1A8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteSubscriptionId", this.SiteSubscriptionId },
					{ "RetentionStartTime", this.RetentionStartTime },
					{ "RetentionEndTime", this.RetentionEndTime },
					{ "DeleteItemCount", this.DeleteItemCount },
					{ "TagDeleteItemCount", this.TagDeleteItemCount },
					{ "ApplyTagItemCount", this.ApplyTagItemCount },
					{ "ResetTagItemCount", this.ResetTagItemCount },
					{ "DelayedDeletionItemsCount", this.DelayedDeletionItemsCount },
					{ "DaysBetweenLastRun", this.DaysBetweenLastRun },
					{ "StartReviewItemCount", this.StartReviewItemCount },
					{ "CompleteReviewItemCount", this.CompleteReviewItemCount }
				};
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0007F0AE File Offset: 0x0007D2AE
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("RetentionSnapshotLog", this.PropertyDictionary);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0007F0C0 File Offset: 0x0007D2C0
		public static void WriteLog(Guid pSiteSubscriptionId, DateTime pRetentionStartTime, DateTime pRetentionEndTime, int pDeleteItemCount, int pTagDeleteItemCount, int pApplyTagItemCount, int pResetTagItemCount, int pDelayedDeletionItemsCount, int pDaysBetweenLastRun, int pStartReviewItemCount, int pCompleteReviewItemCount)
		{
			SPSimpleUsageEventLog.WriteLog("RetentionSnapshotLog", new Dictionary<string, object>
			{
				{ "SiteSubscriptionId", pSiteSubscriptionId },
				{ "RetentionStartTime", pRetentionStartTime },
				{ "RetentionEndTime", pRetentionEndTime },
				{ "DeleteItemCount", pDeleteItemCount },
				{ "TagDeleteItemCount", pTagDeleteItemCount },
				{ "ApplyTagItemCount", pApplyTagItemCount },
				{ "ResetTagItemCount", pResetTagItemCount },
				{ "DelayedDeletionItemsCount", pDelayedDeletionItemsCount },
				{ "DaysBetweenLastRun", pDaysBetweenLastRun },
				{ "StartReviewItemCount", pStartReviewItemCount },
				{ "CompleteReviewItemCount", pCompleteReviewItemCount }
			});
		}

		// Token: 0x040003E8 RID: 1000
		internal Guid SiteSubscriptionId;

		// Token: 0x040003E9 RID: 1001
		internal DateTime RetentionStartTime;

		// Token: 0x040003EA RID: 1002
		internal DateTime RetentionEndTime;

		// Token: 0x040003EB RID: 1003
		internal int DeleteItemCount;

		// Token: 0x040003EC RID: 1004
		internal int TagDeleteItemCount;

		// Token: 0x040003ED RID: 1005
		internal int ApplyTagItemCount;

		// Token: 0x040003EE RID: 1006
		internal int ResetTagItemCount;

		// Token: 0x040003EF RID: 1007
		internal int DelayedDeletionItemsCount;

		// Token: 0x040003F0 RID: 1008
		internal int DaysBetweenLastRun;

		// Token: 0x040003F1 RID: 1009
		internal int StartReviewItemCount;

		// Token: 0x040003F2 RID: 1010
		internal int CompleteReviewItemCount;
	}
}
