using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("a160ec68-8624-4edc-8404-1ffededf44b7")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPFixSiteStorageMetricsJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-fix-site-storage-metrics";

	private const string DBInfoSiteIdToStartField = "StorageMetricsJobSiteIdToStart";

	internal const string DBInfoLastProcessedTimeField = "StorageMetricsJobLastProcessedTime";

	private const string DBInfoSiteQuotaIncrementSizeField = "StorageMetricsJobSiteQuotaIncrementSize";

	public override string DisplayName => "Fix Site Storage Metrics";

	public override bool EnableBackup => true;

	public SPFixSiteStorageMetricsJobDefinition()
	{
	}

	public SPFixSiteStorageMetricsJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || !db.SupportsNewStorageMetricsColumns)
		{
			return;
		}
		if (!db.AcquireUnsafeHighActivityLock("SPFixSiteStorageMetricsJobDefinition"))
		{
			ULS.SendTraceTag(5792007u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Skipping SPFixSiteStorageMetricsJobDefinition job for database {0}, because it was unable to acquire HighActivityLock.", db.Name);
			return;
		}
		try
		{
			string databaseInformation = db.GetDatabaseInformation("StorageMetricsJobLastProcessedTime");
			long.TryParse(databaseInformation, out var result);
			string databaseInformation2 = db.GetDatabaseInformation("StorageMetricsJobSiteIdToStart");
			long num = 0L;
			if (base.Properties["StorageMetricsJobLastProcessedTime"] is long)
			{
				num = (long)base.Properties["StorageMetricsJobLastProcessedTime"];
			}
			if ((string.IsNullOrEmpty(databaseInformation) || result != 0) && num <= result && string.IsNullOrEmpty(databaseInformation2))
			{
				return;
			}
			long siteQuotaIncrementalSize = 0L;
			if (base.Properties["StorageMetricsJobSiteQuotaIncrementSize"] is long)
			{
				siteQuotaIncrementalSize = (long)base.Properties["StorageMetricsJobSiteQuotaIncrementSize"];
			}
			Guid.TryParse(databaseInformation2, out var result2);
			SPSiteQuery sPSiteQuery = new SPSiteQuery(db);
			sPSiteQuery.SiteIdStart = result2;
			sPSiteQuery.DatabaseIdStart = db.Id;
			SPSiteInfoCollection sPSiteInfoCollection = sPSiteQuery.Execute();
			int num2 = 0;
			foreach (SPSiteInfo item in sPSiteInfoCollection)
			{
				ULS.SendTraceTag(5792008u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Currently fixing storage metrics of the site (ID = {0}).", item.SiteId.ToString());
				if (!FixSiteStorageMetrics(item.SiteId, siteQuotaIncrementalSize))
				{
					return;
				}
				if (++num2 >= base.FetchLimit)
				{
					db.SetDatabaseInformation("StorageMetricsJobSiteIdToStart", item.SiteId.ToString());
					db.SetDatabaseInformation("StorageMetricsJobLastProcessedTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
					ULS.SendTraceTag(5792009u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.Execute: Batch finished on content database {0}. DatabaseInformation: StorageMetricsJobSiteIdToStart: {1} ", db.Id.ToString(), item.SiteId.ToString());
					num2 = 0;
					if (jobState.ShouldStop || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
					{
						ULS.SendTraceTag(5792010u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.Execute: System asks for stop on content database {0}.", db.Id.ToString());
						return;
					}
				}
			}
			db.SetDatabaseInformation("StorageMetricsJobSiteIdToStart", null);
			db.SetDatabaseInformation("StorageMetricsJobLastProcessedTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
			ULS.SendTraceTag(5792011u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.Execute: Finished on content database {0}.", db.Id.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5792012u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.Execute: Exception: {0}", ex.ToString());
		}
		finally
		{
			db.ReleaseUnsafeHighActivityLock("SPFixSiteStorageMetricsJobDefinition");
		}
	}

	private bool FixSiteStorageMetrics(Guid siteId, long siteQuotaIncrementalSize)
	{
		try
		{
			long storageQuota;
			long storageUsed;
			bool isOverQuota;
			using (SPSite sPSite = new SPSite(siteId))
			{
				storageQuota = sPSite.StorageQuota;
				storageUsed = sPSite.StorageUsed;
				isOverQuota = sPSite.IsOverQuota;
				sPSite.RecalculateStorageMetrics();
				sPSite.RecalculateStorageUsed();
			}
			using SPSite sPSite2 = new SPSite(siteId);
			long storageUsed2 = sPSite2.StorageUsed;
			bool isOverQuota2 = sPSite2.IsOverQuota;
			ULS.SendTraceTag(5792013u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Successfully recalculated storage metrics and storage used. SiteId: {0}; Old used: {1}; New used: {2}; Quota: {3}; Quota to increase: {4}", siteId, storageUsed, storageUsed2, storageQuota, siteQuotaIncrementalSize);
			if (isOverQuota2 && !isOverQuota && siteQuotaIncrementalSize != 0)
			{
				if (sPSite2.RootWeb.WebTemplateId == 21)
				{
					long num = storageUsed2 + siteQuotaIncrementalSize;
					num = ((num < 0) ? 0 : num);
					sPSite2.Quota.StorageMaximumLevel = num;
					ULS.SendTraceTag(5792014u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Quota increased for mysite. SiteId: {0}; New Quota: {1}", siteId, num);
				}
				else
				{
					ULS.SendTraceTag(5792015u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Skipping increasing quota for non-mysite. SiteId: {0};", siteId);
				}
			}
		}
		catch (SqlException ex)
		{
			switch (ex.Number)
			{
			case -2:
			case 2:
			case 17:
			case 3906:
			case 17142:
				ULS.SendTraceTag(5792016u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Failure on site: {0}; Exception: {1}", siteId, ex);
				return false;
			default:
				ULS.SendTraceTag(5792017u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Failure on site: {0}; Exception: {1}", siteId, ex);
				break;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(5792018u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFixSiteStorageMetricsJobDefinition.FixSiteStorageMetrics: Failure on site: {0}; Exception: {1}", siteId, ex2);
		}
		return true;
	}
}
