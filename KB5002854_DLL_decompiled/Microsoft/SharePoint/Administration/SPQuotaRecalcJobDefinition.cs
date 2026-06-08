using System;
using System.Data.Common;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPQuotaRecalcJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-quota-storageRecalc";

	private static Guid CheckDatabaseShouldBeProcessedKillSwitchID = new Guid("c2e832b9-95cb-48d3-b412-55a9dccf775f");

	public override string DisplayName => SPResource.GetString("StorageRecalcJobTitle");

	public override string Description => SPResource.GetString("StorageRecalcJobDescription");

	public SPQuotaRecalcJobDefinition()
	{
	}

	public SPQuotaRecalcJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!SPKillSwitch.IsActivated(CheckDatabaseShouldBeProcessedKillSwitchID, "6/16/2017", "CheckDatabaseShouldBeProcessedKillSwitch") && !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
		{
			ULS.SendTraceTag(23459906u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Quota Recalc Job: database {0} should not be processed by timer jobs", db.Name);
			return;
		}
		EnsureCacheResetTimerJob(base.WebApplication);
		SPSiteSubscriptionCollection siteSubscriptions = db.SiteSubscriptions;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CheckSubscriptionStorageOnDatabase", TaggingUtilities.ReserveTag(6666113u), TaggingUtilities.ReserveTag(6666114u), TaggingUtilities.ReserveTag(6666115u), SPLogType.Diagnostic);
		foreach (SPSiteSubscription item in siteSubscriptions)
		{
			if (!SPKillSwitch.IsActivated(CheckDatabaseShouldBeProcessedKillSwitchID, "6/16/2017", "CheckDatabaseShouldBeProcessedKillSwitch") && jobState != null && jobState.ShouldStop)
			{
				ULS.SendTraceTag(23459907u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Quota Recalc Job: Exiting early because JobState = ShouldStop");
				return;
			}
			using SPTenantStore sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(item.Id.Id, useTenantStoreCache: false);
			if (sPTenantStore == null)
			{
				ULS.SendTraceTag(7434885u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Fun site missing for subscription {0}", item.Id.Id);
				continue;
			}
			Guid id = item.Id.Id;
			bool flag = false;
			bool lockedDueToUsageOverage = false;
			try
			{
				flag = item.IsAutoStorageLimitEnabled;
				if (SPCommonKillSwitches.RemoveStorageLockKillSwitchActivated())
				{
					lockedDueToUsageOverage = item.LockedDueToUsageOverage;
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(17916116u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fun site missing for subscription {0}. Unable to retreive property IsAutoStorageLimitEnabled.", id);
				goto end_IL_00ee;
			}
			if (db.SupportsStorageAutomaticMode)
			{
				FixUpQuotaLevels(db, id, flag, sPTenantStore);
			}
			CalcAndSaveDbStorageInfo(db, item, lockedDueToUsageOverage, sPTenantStore);
			SPQuotaJobHelper.CleanUpDatabaseCache(sPTenantStore);
			end_IL_00ee:;
		}
		sPReliabilityMonitor.Success();
	}

	private static void EnsureCacheResetTimerJob(SPWebApplication webApplication)
	{
		if (webApplication.JobDefinitions.GetValue(typeof(SPQuotaCacheResetJobDefinition), "job-quota-cachereset") == null)
		{
			SPQuotaCacheResetJobDefinition sPQuotaCacheResetJobDefinition = new SPQuotaCacheResetJobDefinition("job-quota-cachereset", webApplication);
			sPQuotaCacheResetJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes");
			sPQuotaCacheResetJobDefinition.Update();
		}
	}

	private void FixUpQuotaLevels(SPContentDatabase db, Guid subscriptionId, bool isAutoStorageLimitEnabled, SPTenantStore store)
	{
		SPListItem sPListItem = SPQuotaJobHelper.CreateOrGetStorageDatabaseRecord(db, store);
		if (sPListItem == null)
		{
			return;
		}
		bool autoStorageStatus = SPQuotaJobHelper.GetAutoStorageStatus(sPListItem);
		if (autoStorageStatus == isAutoStorageLimitEnabled)
		{
			ULS.SendTraceTag(7434886u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Storage managment mode for subscription {0} is already up to date on db {1} and set as {2}", subscriptionId, db.Id, isAutoStorageLimitEnabled);
			return;
		}
		if (!isAutoStorageLimitEnabled)
		{
			SPQuotaJobHelper.SetAutoStorageStatus(sPListItem, isAutomaticEnabled: false);
			ULS.SendTraceTag(7434887u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Turning off auto for subscription {0} in db {1}", subscriptionId, db.Id);
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("FixDiskQuotaLevels", TaggingUtilities.ReserveTag(7434888u), TaggingUtilities.ReserveTag(7434889u), TaggingUtilities.ReserveTag(7434890u), SPLogType.Diagnostic);
		try
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateQuotaForAutomatic(subscriptionId, 27487790694400L, 26816702054400L))
			{
				db.SqlSession.ExecuteScalar(sPSqlCommand);
				ULS.SendTraceTag(7434891u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updated to auto disk quota for subscription {1} on db {2}", subscriptionId, db.Id);
			}
			SPQuotaJobHelper.SetAutoStorageStatus(sPListItem, isAutomaticEnabled: true);
		}
		catch (DbException ex)
		{
			ULS.SendTraceTag(7434892u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error when updating disk quota on subscription {0} on db {1}. Message: {2}", subscriptionId, db.Id, ex.Message);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7434893u), ex);
			return;
		}
		sPReliabilityMonitor.Success();
	}

	private static void CalcAndSaveDbStorageInfo(SPContentDatabase db, SPSiteSubscription subscription, bool lockedDueToUsageOverage, SPTenantStore tenantStore, bool ignoreTimeout = false)
	{
		SPListItem sPListItem = SPQuotaJobHelper.CreateOrGetStorageDatabaseRecord(db, tenantStore);
		if (sPListItem == null)
		{
			ULS.SendTraceTag(7434894u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Record missing in subscription {0} and database {1} pair!", subscription.Id.Id, db.DatabaseId);
			return;
		}
		if (!SPCommonKillSwitches.IsStorageTracesKillSwitchActivated())
		{
			ULS.SendTraceTag(23626128u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Subscription: {0}, DiskUsed:{1}, QuotaAllocated:{2}", subscription.Id.Id, sPListItem["DiskUsed"], sPListItem["QuotaAssigned"]);
		}
		DateTime lastUpdateTime = SPQuotaJobHelper.GetLastUpdateTime(sPListItem);
		if (!(lastUpdateTime == SPQuotaJobHelper.SharePointMinDate) && !((DateTime.UtcNow - lastUpdateTime).TotalHours > 24.0) && !lockedDueToUsageOverage && !ignoreTimeout)
		{
			ULS.SendTraceTag(6850657u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Skipping subscription {0} and database {1} pair.", subscription.Id.Id, db.DatabaseId);
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SingleSubscriptionOnDatabase", TaggingUtilities.ReserveTag(6850653u), TaggingUtilities.ReserveTag(6850654u), TaggingUtilities.ReserveTag(6850655u), SPLogType.Diagnostic);
		try
		{
			SPSiteSubscriptionQuotaUsage subscriptionQuota = SPQuotaJobHelper.GetSubscriptionQuota(db, subscription.Id.Id);
			SPQuotaJobHelper.SetStorageInfo(sPListItem, subscriptionQuota);
			SPQuotaJobHelper.SetAutoStorageStatus(sPListItem, isAutomaticEnabled: false);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7952132u), ex);
			throw;
		}
	}
}
