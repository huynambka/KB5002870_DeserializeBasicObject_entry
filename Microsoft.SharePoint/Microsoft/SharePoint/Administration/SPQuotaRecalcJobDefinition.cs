using System;
using System.Data.Common;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006C0 RID: 1728
	internal class SPQuotaRecalcJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060043C5 RID: 17349 RVA: 0x00218BC7 File Offset: 0x00216DC7
		public SPQuotaRecalcJobDefinition()
		{
		}

		// Token: 0x060043C6 RID: 17350 RVA: 0x00218BCF File Offset: 0x00216DCF
		public SPQuotaRecalcJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x060043C7 RID: 17351 RVA: 0x00218BD9 File Offset: 0x00216DD9
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("StorageRecalcJobTitle", new object[0]);
			}
		}

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x060043C8 RID: 17352 RVA: 0x00218BEB File Offset: 0x00216DEB
		public override string Description
		{
			get
			{
				return SPResource.GetString("StorageRecalcJobDescription", new object[0]);
			}
		}

		// Token: 0x060043C9 RID: 17353 RVA: 0x00218C00 File Offset: 0x00216E00
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!SPKillSwitch.IsActivated(SPQuotaRecalcJobDefinition.CheckDatabaseShouldBeProcessedKillSwitchID, "6/16/2017", "CheckDatabaseShouldBeProcessedKillSwitch") && !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
			{
				ULS.SendTraceTag(23459906U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Quota Recalc Job: database {0} should not be processed by timer jobs", new object[] { db.Name });
				return;
			}
			SPQuotaRecalcJobDefinition.EnsureCacheResetTimerJob(base.WebApplication);
			SPSiteSubscriptionCollection siteSubscriptions = db.SiteSubscriptions;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CheckSubscriptionStorageOnDatabase", TaggingUtilities.ReserveTag(6666113U), TaggingUtilities.ReserveTag(6666114U), TaggingUtilities.ReserveTag(6666115U), SPLogType.Diagnostic, null))
			{
				foreach (object obj in siteSubscriptions)
				{
					SPSiteSubscription spsiteSubscription = (SPSiteSubscription)obj;
					if (!SPKillSwitch.IsActivated(SPQuotaRecalcJobDefinition.CheckDatabaseShouldBeProcessedKillSwitchID, "6/16/2017", "CheckDatabaseShouldBeProcessedKillSwitch") && jobState != null && jobState.ShouldStop)
					{
						ULS.SendTraceTag(23459907U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Quota Recalc Job: Exiting early because JobState = ShouldStop");
						return;
					}
					using (SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(spsiteSubscription.Id.Id, false))
					{
						if (sptenantStore == null)
						{
							ULS.SendTraceTag(7434885U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Fun site missing for subscription {0}", new object[] { spsiteSubscription.Id.Id });
						}
						else
						{
							Guid id = spsiteSubscription.Id.Id;
							bool flag = false;
							bool flag2 = false;
							try
							{
								flag = spsiteSubscription.IsAutoStorageLimitEnabled;
								if (SPCommonKillSwitches.RemoveStorageLockKillSwitchActivated())
								{
									flag2 = spsiteSubscription.LockedDueToUsageOverage;
								}
							}
							catch (FileNotFoundException)
							{
								ULS.SendTraceTag(17916116U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fun site missing for subscription {0}. Unable to retreive property IsAutoStorageLimitEnabled.", new object[] { id });
								continue;
							}
							if (db.SupportsStorageAutomaticMode)
							{
								this.FixUpQuotaLevels(db, id, flag, sptenantStore);
							}
							SPQuotaRecalcJobDefinition.CalcAndSaveDbStorageInfo(db, spsiteSubscription, flag2, sptenantStore, false);
							SPQuotaJobHelper.CleanUpDatabaseCache(sptenantStore);
						}
					}
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x060043CA RID: 17354 RVA: 0x00218E5C File Offset: 0x0021705C
		private static void EnsureCacheResetTimerJob(SPWebApplication webApplication)
		{
			if (webApplication.JobDefinitions.GetValue(typeof(SPQuotaCacheResetJobDefinition), "job-quota-cachereset") == null)
			{
				new SPQuotaCacheResetJobDefinition("job-quota-cachereset", webApplication)
				{
					Schedule = SPSchedule.FromString("every 1 minutes")
				}.Update();
			}
		}

		// Token: 0x060043CB RID: 17355 RVA: 0x00218EB0 File Offset: 0x002170B0
		private void FixUpQuotaLevels(SPContentDatabase db, Guid subscriptionId, bool isAutoStorageLimitEnabled, SPTenantStore store)
		{
			SPListItem splistItem = SPQuotaJobHelper.CreateOrGetStorageDatabaseRecord(db, store);
			if (splistItem == null)
			{
				return;
			}
			bool autoStorageStatus = SPQuotaJobHelper.GetAutoStorageStatus(splistItem);
			if (autoStorageStatus == isAutoStorageLimitEnabled)
			{
				ULS.SendTraceTag(7434886U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Storage managment mode for subscription {0} is already up to date on db {1} and set as {2}", new object[] { subscriptionId, db.Id, isAutoStorageLimitEnabled });
				return;
			}
			if (!isAutoStorageLimitEnabled)
			{
				SPQuotaJobHelper.SetAutoStorageStatus(splistItem, false);
				ULS.SendTraceTag(7434887U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Turning off auto for subscription {0} in db {1}", new object[] { subscriptionId, db.Id });
				return;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("FixDiskQuotaLevels", TaggingUtilities.ReserveTag(7434888U), TaggingUtilities.ReserveTag(7434889U), TaggingUtilities.ReserveTag(7434890U), SPLogType.Diagnostic, null))
			{
				try
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateQuotaForAutomatic(new Guid?(subscriptionId), new long?(27487790694400L), new long?(26816702054400L)))
					{
						db.SqlSession.ExecuteScalar(spsqlCommand);
						ULS.SendTraceTag(7434891U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updated to auto disk quota for subscription {1} on db {2}", new object[] { subscriptionId, db.Id });
					}
					SPQuotaJobHelper.SetAutoStorageStatus(splistItem, true);
				}
				catch (DbException ex)
				{
					ULS.SendTraceTag(7434892U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error when updating disk quota on subscription {0} on db {1}. Message: {2}", new object[] { subscriptionId, db.Id, ex.Message });
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7434893U), ex, null);
					return;
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x060043CC RID: 17356 RVA: 0x002190A8 File Offset: 0x002172A8
		private static void CalcAndSaveDbStorageInfo(SPContentDatabase db, SPSiteSubscription subscription, bool lockedDueToUsageOverage, SPTenantStore tenantStore, bool ignoreTimeout = false)
		{
			SPListItem splistItem = SPQuotaJobHelper.CreateOrGetStorageDatabaseRecord(db, tenantStore);
			if (splistItem == null)
			{
				ULS.SendTraceTag(7434894U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Record missing in subscription {0} and database {1} pair!", new object[]
				{
					subscription.Id.Id,
					db.DatabaseId
				});
				return;
			}
			if (!SPCommonKillSwitches.IsStorageTracesKillSwitchActivated())
			{
				ULS.SendTraceTag(23626128U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Subscription: {0}, DiskUsed:{1}, QuotaAllocated:{2}", new object[]
				{
					subscription.Id.Id,
					splistItem["DiskUsed"],
					splistItem["QuotaAssigned"]
				});
			}
			DateTime lastUpdateTime = SPQuotaJobHelper.GetLastUpdateTime(splistItem);
			if (!(lastUpdateTime == SPQuotaJobHelper.SharePointMinDate) && (DateTime.UtcNow - lastUpdateTime).TotalHours <= 24.0 && !lockedDueToUsageOverage && !ignoreTimeout)
			{
				ULS.SendTraceTag(6850657U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Skipping subscription {0} and database {1} pair.", new object[]
				{
					subscription.Id.Id,
					db.DatabaseId
				});
				return;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SingleSubscriptionOnDatabase", TaggingUtilities.ReserveTag(6850653U), TaggingUtilities.ReserveTag(6850654U), TaggingUtilities.ReserveTag(6850655U), SPLogType.Diagnostic, null))
			{
				try
				{
					SPSiteSubscriptionQuotaUsage subscriptionQuota = SPQuotaJobHelper.GetSubscriptionQuota(db, subscription.Id.Id);
					SPQuotaJobHelper.SetStorageInfo(splistItem, subscriptionQuota);
					SPQuotaJobHelper.SetAutoStorageStatus(splistItem, false);
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7952132U), ex, null);
					throw;
				}
			}
		}

		// Token: 0x04002B3D RID: 11069
		internal const string DefaultName = "job-quota-storageRecalc";

		// Token: 0x04002B3E RID: 11070
		private static Guid CheckDatabaseShouldBeProcessedKillSwitchID = new Guid("c2e832b9-95cb-48d3-b412-55a9dccf775f");
	}
}
