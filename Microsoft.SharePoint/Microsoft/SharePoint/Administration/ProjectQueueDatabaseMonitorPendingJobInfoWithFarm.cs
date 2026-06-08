using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000055 RID: 85
	internal class ProjectQueueDatabaseMonitorPendingJobInfoWithFarm : SPSimpleUsageEvent
	{
		// Token: 0x0600035E RID: 862 RVA: 0x000771F5 File Offset: 0x000753F5
		public ProjectQueueDatabaseMonitorPendingJobInfoWithFarm(int pFarmId, string pFarmLabel, Guid pSiteId, string pSiteUrl, int pPendingCount, DateTime pQueryDateTime)
		{
			this.FarmId = pFarmId;
			this.FarmLabel = pFarmLabel;
			this.SiteId = pSiteId;
			this.SiteUrl = pSiteUrl;
			this.PendingCount = pPendingCount;
			this.QueryDateTime = pQueryDateTime;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0007722A File Offset: 0x0007542A
		internal ProjectQueueDatabaseMonitorPendingJobInfoWithFarm()
		{
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00077234 File Offset: 0x00075434
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "FarmId", this.FarmId },
					{ "FarmLabel", this.FarmLabel },
					{ "SiteId", this.SiteId },
					{ "SiteUrl", this.SiteUrl },
					{ "PendingCount", this.PendingCount },
					{ "QueryDateTime", this.QueryDateTime }
				};
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000772C2 File Offset: 0x000754C2
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectQueueDatabaseMonitorPendingJobInfoWithFarm", this.PropertyDictionary);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x000772D4 File Offset: 0x000754D4
		public static void WriteLog(int pFarmId, string pFarmLabel, Guid pSiteId, string pSiteUrl, int pPendingCount, DateTime pQueryDateTime)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectQueueDatabaseMonitorPendingJobInfoWithFarm", new Dictionary<string, object>
			{
				{ "FarmId", pFarmId },
				{ "FarmLabel", pFarmLabel },
				{ "SiteId", pSiteId },
				{ "SiteUrl", pSiteUrl },
				{ "PendingCount", pPendingCount },
				{ "QueryDateTime", pQueryDateTime }
			});
		}

		// Token: 0x0400018C RID: 396
		internal int FarmId;

		// Token: 0x0400018D RID: 397
		internal string FarmLabel;

		// Token: 0x0400018E RID: 398
		internal Guid SiteId;

		// Token: 0x0400018F RID: 399
		internal string SiteUrl;

		// Token: 0x04000190 RID: 400
		internal int PendingCount;

		// Token: 0x04000191 RID: 401
		internal DateTime QueryDateTime;
	}
}
