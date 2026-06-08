using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AA9 RID: 2729
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("a160ec68-8624-4edc-8404-1ffededf44b7")]
	internal class SPFixSiteStorageMetricsJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060073E4 RID: 29668 RVA: 0x003552AF File Offset: 0x003534AF
		public SPFixSiteStorageMetricsJobDefinition()
		{
		}

		// Token: 0x060073E5 RID: 29669 RVA: 0x003552B7 File Offset: 0x003534B7
		public SPFixSiteStorageMetricsJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17002190 RID: 8592
		// (get) Token: 0x060073E6 RID: 29670 RVA: 0x003552C1 File Offset: 0x003534C1
		public override string DisplayName
		{
			get
			{
				return "Fix Site Storage Metrics";
			}
		}

		// Token: 0x060073E7 RID: 29671 RVA: 0x003552C8 File Offset: 0x003534C8
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
			{
				return;
			}
			if (!db.SupportsNewStorageMetricsColumns)
			{
				return;
			}
			if (!db.AcquireUnsafeHighActivityLock("SPFixSiteStorageMetricsJobDefinition", "HighActivityLock"))
			{
				ULS.SendTraceTag(5792007U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Skipping SPFixSiteStorageMetricsJobDefinition job for database {0}, because it was unable to acquire HighActivityLock.", new object[] { db.Name });
				return;
			}
			try
			{
				string databaseInformation = db.GetDatabaseInformation("StorageMetricsJobLastProcessedTime");
				long num;
				long.TryParse(databaseInformation, out num);
				string databaseInformation2 = db.GetDatabaseInformation("StorageMetricsJobSiteIdToStart");
				long num2 = 0L;
				if (base.Properties["StorageMetricsJobLastProcessedTime"] is long)
				{
					num2 = (long)base.Properties["StorageMetricsJobLastProcessedTime"];
				}
				if ((!string.IsNullOrEmpty(databaseInformation) && num == 0L) || num2 > num || !string.IsNullOrEmpty(databaseInformation2))
				{
					long num3 = 0L;
					if (base.Properties["StorageMetricsJobSiteQuotaIncrementSize"] is long)
					{
						num3 = (long)base.Properties["StorageMetricsJobSiteQuotaIncrementSize"];
					}
					Guid guid;
					Guid.TryParse(databaseInformation2, out guid);
					SPSiteInfoCollection spsiteInfoCollection = new SPSiteQuery(db)
					{
						SiteIdStart = guid,
						DatabaseIdStart = db.Id
					}.Execute();
					int num4 = 0;
					foreach (SPSiteInfo spsiteInfo in spsiteInfoCollection)
					{
						ULS.SendTraceTag(5792008U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Currently fixing storage metrics of the site (ID = {0}).", new object[] { spsiteInfo.SiteId.ToString() });
						if (!this.FixSiteStorageMetrics(spsiteInfo.SiteId, num3))
						{
							return;
						}
						if ((long)(++num4) >= base.FetchLimit)
						{
							db.SetDatabaseInformation("StorageMetricsJobSiteIdToStart", spsiteInfo.SiteId.ToString());
							db.SetDatabaseInformation("StorageMetricsJobLastProcessedTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
							ULS.SendTraceTag(5792009U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.Execute: Batch finished on content database {0}. DatabaseInformation: StorageMetricsJobSiteIdToStart: {1} ", new object[]
							{
								db.Id.ToString(),
								spsiteInfo.SiteId.ToString()
							});
							num4 = 0;
							if (jobState.ShouldStop || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
							{
								ULS.SendTraceTag(5792010U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.Execute: System asks for stop on content database {0}.", new object[] { db.Id.ToString() });
								return;
							}
						}
					}
					db.SetDatabaseInformation("StorageMetricsJobSiteIdToStart", null);
					db.SetDatabaseInformation("StorageMetricsJobLastProcessedTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
					ULS.SendTraceTag(5792011U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.Execute: Finished on content database {0}.", new object[] { db.Id.ToString() });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5792012U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.Execute: Exception: {0}", new object[] { ex.ToString() });
			}
			finally
			{
				db.ReleaseUnsafeHighActivityLock("SPFixSiteStorageMetricsJobDefinition", "HighActivityLock");
			}
		}

		// Token: 0x17002191 RID: 8593
		// (get) Token: 0x060073E8 RID: 29672 RVA: 0x00355678 File Offset: 0x00353878
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060073E9 RID: 29673 RVA: 0x0035567C File Offset: 0x0035387C
		private bool FixSiteStorageMetrics(Guid siteId, long siteQuotaIncrementalSize)
		{
			try
			{
				long storageQuota;
				long storageUsed;
				bool isOverQuota;
				using (SPSite spsite = new SPSite(siteId))
				{
					storageQuota = spsite.StorageQuota;
					storageUsed = spsite.StorageUsed;
					isOverQuota = spsite.IsOverQuota;
					spsite.RecalculateStorageMetrics();
					spsite.RecalculateStorageUsed();
				}
				using (SPSite spsite2 = new SPSite(siteId))
				{
					long storageUsed2 = spsite2.StorageUsed;
					bool isOverQuota2 = spsite2.IsOverQuota;
					ULS.SendTraceTag(5792013U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Successfully recalculated storage metrics and storage used. SiteId: {0}; Old used: {1}; New used: {2}; Quota: {3}; Quota to increase: {4}", new object[] { siteId, storageUsed, storageUsed2, storageQuota, siteQuotaIncrementalSize });
					if (isOverQuota2 && !isOverQuota && siteQuotaIncrementalSize != 0L)
					{
						if (spsite2.RootWeb.WebTemplateId == 21)
						{
							long num = storageUsed2 + siteQuotaIncrementalSize;
							num = ((num < 0L) ? 0L : num);
							spsite2.Quota.StorageMaximumLevel = num;
							ULS.SendTraceTag(5792014U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Quota increased for mysite. SiteId: {0}; New Quota: {1}", new object[] { siteId, num });
						}
						else
						{
							ULS.SendTraceTag(5792015U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Skipping increasing quota for non-mysite. SiteId: {0};", new object[] { siteId });
						}
					}
				}
			}
			catch (SqlException ex)
			{
				int number = ex.Number;
				if (number <= 2)
				{
					if (number != -2 && number != 2)
					{
						goto IL_01C6;
					}
				}
				else if (number != 17 && number != 3906 && number != 17142)
				{
					goto IL_01C6;
				}
				ULS.SendTraceTag(5792016U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Failure on site: {0}; Exception: {1}", new object[] { siteId, ex });
				return false;
				IL_01C6:
				ULS.SendTraceTag(5792017U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Failure on site: {0}; Exception: {1}", new object[] { siteId, ex });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(5792018U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Failure on site: {0}; Exception: {1}", new object[] { siteId, ex2 });
			}
			return true;
		}

		// Token: 0x0400430D RID: 17165
		internal const string DefaultName = "job-fix-site-storage-metrics";

		// Token: 0x0400430E RID: 17166
		private const string DBInfoSiteIdToStartField = "StorageMetricsJobSiteIdToStart";

		// Token: 0x0400430F RID: 17167
		internal const string DBInfoLastProcessedTimeField = "StorageMetricsJobLastProcessedTime";

		// Token: 0x04004310 RID: 17168
		private const string DBInfoSiteQuotaIncrementSizeField = "StorageMetricsJobSiteQuotaIncrementSize";
	}
}
