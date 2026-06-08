using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006C1 RID: 1729
	internal class SPQuotaSubscriptionNotificationJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060043CE RID: 17358 RVA: 0x00219289 File Offset: 0x00217489
		public SPQuotaSubscriptionNotificationJobDefinition()
		{
		}

		// Token: 0x060043CF RID: 17359 RVA: 0x00219291 File Offset: 0x00217491
		internal SPQuotaSubscriptionNotificationJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x060043D0 RID: 17360 RVA: 0x0021929B File Offset: 0x0021749B
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPSPQuotaSubscriptionNotificationJobTitle", new object[0]);
			}
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x060043D1 RID: 17361 RVA: 0x002192AD File Offset: 0x002174AD
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSPQuotaSubscriptionNotificationJobDescription", new object[0]);
			}
		}

		// Token: 0x060043D2 RID: 17362 RVA: 0x002192C0 File Offset: 0x002174C0
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("EvaluateSubscriptionOverallStorage", TaggingUtilities.ReserveTag(6666116U), TaggingUtilities.ReserveTag(6666117U), TaggingUtilities.ReserveTag(6666118U), SPLogType.Diagnostic, null))
			{
				foreach (object obj in db.SiteSubscriptions)
				{
					SPSiteSubscription spsiteSubscription = (SPSiteSubscription)obj;
					using (SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(spsiteSubscription.Id.Id, true))
					{
						if (sptenantStore != null && !(sptenantStore.DatabaseId != db.DatabaseId))
						{
							if (spsiteSubscription.DiskUsedMB > spsiteSubscription.StoragePurchasedMB)
							{
								ULS.SendTraceTag(6666119U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Subscription {0} is over quota! {1} GB used out of {2} GB purchased.", new object[]
								{
									spsiteSubscription.Id.Id,
									((double)spsiteSubscription.DiskUsedMB / 1024.0).ToString("F2"),
									((double)spsiteSubscription.StoragePurchasedMB / 1024.0).ToString("F2")
								});
								this.LockAndAlertSubscription(sptenantStore, db);
							}
							else if (SPCommonKillSwitches.RemoveStorageLockKillSwitchActivated() && spsiteSubscription.StoragePurchasedMB >= spsiteSubscription.DiskUsedMB && spsiteSubscription.LockedDueToUsageOverage)
							{
								ULS.SendTraceTag(6666120U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Unlocking subscription {0}. {1} GB used out of {2} GB purchased.", new object[]
								{
									spsiteSubscription.Id.Id,
									((double)spsiteSubscription.DiskUsedMB / 1024.0).ToString("F2"),
									((double)spsiteSubscription.StoragePurchasedMB / 1024.0).ToString("F2")
								});
								this.SetWriteLockOnSitesForSubscription(false, sptenantStore, db);
							}
						}
					}
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x060043D3 RID: 17363 RVA: 0x00219510 File Offset: 0x00217710
		private void LockAndAlertSubscription(SPTenantStore tenantStore, SPContentDatabase db)
		{
			SPSiteSubscription siteSubscription = tenantStore.SiteSubscription;
			if (SPQuotaSubscriptionNotificationJobDefinition.IsSubscriptionReadyForNextAlertEmail(tenantStore))
			{
				this.SendOverQuotaEmail(tenantStore);
			}
			if (SPCommonKillSwitches.RemoveStorageLockKillSwitchActivated())
			{
				double num = (double)siteSubscription.StoragePurchasedMB * 1.5;
				long num2 = siteSubscription.StoragePurchasedMB + 10995116277760L;
				if (!siteSubscription.LockedDueToUsageOverage && ((double)siteSubscription.DiskUsedMB > num || siteSubscription.DiskUsedMB > num2))
				{
					ULS.SendTraceTag(6666121U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Subscription {0} is over quota! {1} GB used. Above grace value of {2}GB or ceiling of {3}GB.", new object[]
					{
						siteSubscription.Id.Id,
						((double)siteSubscription.DiskUsedMB / 1024.0).ToString("F2"),
						(num / 1024.0).ToString("F2"),
						((double)num2 / 1024.0).ToString("F2")
					});
					this.SetWriteLockOnSitesForSubscription(true, tenantStore, db);
				}
			}
		}

		// Token: 0x060043D4 RID: 17364 RVA: 0x00219618 File Offset: 0x00217818
		private void SetWriteLockOnSitesForSubscription(bool shouldLockSubscription, SPTenantStore tenantStore, SPContentDatabase db)
		{
			if (SPCommonKillSwitches.RemoveStorageLockKillSwitchActivated())
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SetWriteLockBasedOnUsage", TaggingUtilities.ReserveTag(6666122U), TaggingUtilities.ReserveTag(6666123U), TaggingUtilities.ReserveTag(6666124U), SPLogType.Diagnostic, null))
				{
					SPSiteSubscription siteSubscription = tenantStore.SiteSubscription;
					int count = siteSubscription.GetDiskUsedDatabases().Count;
					if (shouldLockSubscription && count > 1)
					{
						ULS.SendTraceTag(6666125U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping setting writelock state on subscription {0}. Subscription has {1} content dbs.", new object[]
						{
							siteSubscription.Id.Id,
							count
						});
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6666126U), string.Format("Subscription {0} with multiple content DB's is using more storage than purchased. Contact the customer's TAM.", siteSubscription.Id.Id), null);
					}
					else
					{
						if ((VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.QuotaToUsage) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.QuotaToUsageLock)) || !shouldLockSubscription)
						{
							ULS.SendTraceTag(6666127U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Changing writelock state to {0} on subscription {1}.", new object[]
							{
								shouldLockSubscription,
								siteSubscription.Id.Id
							});
							siteSubscription.LockedDueToUsageOverage = shouldLockSubscription;
							SPSiteInfoCollection spsiteInfoCollection = new SPSiteQuery(db)
							{
								SiteSubscriptionId = new Guid?(siteSubscription.Id.Id)
							}.Execute();
							foreach (SPSiteInfo spsiteInfo in spsiteInfoCollection)
							{
								using (SPSite spsite = new SPSite(spsiteInfo.SiteId))
								{
									SPWebTemplate.WebTemplate webTemplateId = (SPWebTemplate.WebTemplate)spsite.RootWeb.WebTemplateId;
									bool flag = webTemplateId == (SPWebTemplate.WebTemplate)10043;
									bool flag2 = webTemplateId == SPWebTemplate.WebTemplate.TenantAdmin || webTemplateId == SPWebTemplate.WebTemplate.CentralAdmin;
									bool flag3 = webTemplateId == SPWebTemplate.WebTemplate.MySitePersonalWebTemplate;
									if (!flag && !flag2 && !flag3)
									{
										spsite.WriteLocked = shouldLockSubscription;
									}
								}
							}
						}
						spreliabilityMonitor.Success(null);
					}
				}
			}
		}

		// Token: 0x060043D5 RID: 17365 RVA: 0x00219858 File Offset: 0x00217A58
		private static bool IsSubscriptionReadyForNextAlertEmail(SPTenantStore tenantStore)
		{
			DateTime dateTime;
			return !DateTime.TryParse(tenantStore.GetProperty("LastSubscriptionQuotaNotification"), out dateTime) || (DateTime.UtcNow - dateTime).TotalHours > 24.0;
		}

		// Token: 0x060043D6 RID: 17366 RVA: 0x0021989C File Offset: 0x00217A9C
		private void SendOverQuotaEmail(SPTenantStore tenantStore)
		{
			SPSiteSubscription siteSubscription = tenantStore.SiteSubscription;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.QuotaToUsage))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SendSubscriptionOverQuotaEmail", TaggingUtilities.ReserveTag(6666128U), TaggingUtilities.ReserveTag(6666129U), TaggingUtilities.ReserveTag(6666130U), SPLogType.Diagnostic, null))
				{
					Guid id;
					using (SPSite tenantAdminSite = SPUtility.GetTenantAdminSite(siteSubscription))
					{
						if (tenantAdminSite == null)
						{
							string text = string.Format("No admin site found. Unable to send mail for subscription {0}", siteSubscription.Id.Id);
							ULS.SendTraceTag(6666131U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text);
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6666132U), text, null);
							return;
						}
						id = tenantAdminSite.ID;
					}
					try
					{
						SPQuotaEmail.SendOverQuotaEmail(id, true);
						ULS.SendTraceTag(6666133U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Sent over subscription purchased storage mail for subscription {0}", new object[] { siteSubscription.Id.Id });
						tenantStore.AddOrUpdateProperty("LastSubscriptionQuotaNotification", DateTime.UtcNow.ToString());
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						string text2 = string.Format("Unable to send subscription over purchased storage mail for subscription {0}", siteSubscription.Id.Id);
						ULS.SendTraceTag(6666134U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text2);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6666135U), ex, null);
					}
				}
			}
		}

		// Token: 0x04002B3F RID: 11071
		internal const string DefaultName = "job-quota-subscription-notification";

		// Token: 0x04002B40 RID: 11072
		private const double GraceOveragePercent = 1.5;

		// Token: 0x04002B41 RID: 11073
		private const long GraceOverageCeiling = 10995116277760L;
	}
}
