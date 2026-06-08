using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000054 RID: 84
	internal class ProjectQueueDatabaseMonitorPendingJobInfo : SPSimpleUsageEvent
	{
		// Token: 0x06000359 RID: 857 RVA: 0x00077116 File Offset: 0x00075316
		public ProjectQueueDatabaseMonitorPendingJobInfo(Guid pSiteId, int pPendingCount, DateTime pQueryDateTime)
		{
			this.SiteId = pSiteId;
			this.PendingCount = pPendingCount;
			this.QueryDateTime = pQueryDateTime;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00077133 File Offset: 0x00075333
		internal ProjectQueueDatabaseMonitorPendingJobInfo()
		{
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600035B RID: 859 RVA: 0x0007713C File Offset: 0x0007533C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteId", this.SiteId },
					{ "PendingCount", this.PendingCount },
					{ "QueryDateTime", this.QueryDateTime }
				};
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00077192 File Offset: 0x00075392
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectQueueDatabaseMonitorPendingJobInfo", this.PropertyDictionary);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000771A4 File Offset: 0x000753A4
		public static void WriteLog(Guid pSiteId, int pPendingCount, DateTime pQueryDateTime)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectQueueDatabaseMonitorPendingJobInfo", new Dictionary<string, object>
			{
				{ "SiteId", pSiteId },
				{ "PendingCount", pPendingCount },
				{ "QueryDateTime", pQueryDateTime }
			});
		}

		// Token: 0x04000189 RID: 393
		internal Guid SiteId;

		// Token: 0x0400018A RID: 394
		internal int PendingCount;

		// Token: 0x0400018B RID: 395
		internal DateTime QueryDateTime;
	}
}
