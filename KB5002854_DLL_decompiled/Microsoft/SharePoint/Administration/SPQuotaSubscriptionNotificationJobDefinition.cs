using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPQuotaSubscriptionNotificationJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-quota-subscription-notification";

	private const double GraceOveragePercent = 1.5;

	private const long GraceOverageCeiling = 10995116277760L;

	public override string DisplayName => SPResource.GetString("SPSPQuotaSubscriptionNotificationJobTitle");

	public override string Description => SPResource.GetString("SPSPQuotaSubscriptionNotificationJobDescription");

	public SPQuotaSubscriptionNotificationJobDefinition()
	{
	}

	internal SPQuotaSubscriptionNotificationJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("EvaluateSubscriptionOverallStorage", TaggingUtilities.ReserveTag(6666116u), TaggingUtilities.ReserveTag(6666117u), TaggingUtilities.ReserveTag(6666118u), SPLogType.Diagnostic);
		foreach (SPSiteSubscription siteSubscription in db.SiteSubscriptions)
		{
			using SPTenantStore sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(siteSubscription.Id.Id, useTenantStoreCache: true);
			if (sPTenantStore != null && !(sPTenantStore.DatabaseId != db.DatabaseId))
			{
				if (siteSubscription.DiskUsedMB > siteSubscription.StoragePurchasedMB)
				{
					ULS.SendTraceTag(6666119u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Subscription {0} is over quota! {1} GB used out of {2} GB purchased.", siteSubscription.Id.Id, ((double)siteSubscription.DiskUsedMB / 1024.0).ToString("F2"), ((double)siteSubscription.StoragePurchasedMB / 1024.0).ToString("F2"));
					LockAndAlertSubscription(sPTenantStore, db);
				}
				else if (SPCommonKillSwitches.RemoveStorageLockKillSwitchActivated() && siteSubscription.StoragePurchasedMB >= siteSubscription.DiskUsedMB && siteSubscription.LockedDueToUsageOverage)
				{
					ULS.SendTraceTag(6666120u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Unlocking subscription {0}. {1} GB used out of {2} GB purchased.", siteSubscription.Id.Id, ((double)siteSubscription.DiskUsedMB / 1024.0).ToString("F2"), ((double)siteSubscription.StoragePurchasedMB / 1024.0).ToString("F2"));
					SetWriteLockOnSitesForSubscription(shouldLockSubscription: false, sPTenantStore, db);
				}
			}
		}
		sPReliabilityMonitor.Success();
	}

	private void LockAndAlertSubscription(SPTenantStore tenantStore, SPContentDatabase db)
	{
		SPSiteSubscription siteSubscription = tenantStore.SiteSubscription;
		if (IsSubscriptionReadyForNextAlertEmail(tenantStore))
		{
			SendOverQuotaEmail(tenantStore);
		}
		if (SPCommonKillSwitches.RemoveStorageLockKillSwitchActivated())
		{
			double num = (double)siteSubscription.StoragePurchasedMB * 1.5;
			long num2 = siteSubscription.StoragePurchasedMB + 10995116277760L;
			if (!siteSubscription.LockedDueToUsageOverage && ((double)siteSubscription.DiskUsedMB > num || siteSubscription.DiskUsedMB > num2))
			{
				ULS.SendTraceTag(6666121u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Subscription {0} is over quota! {1} GB used. Above grace value of {2}GB or ceiling of {3}GB.", siteSubscription.Id.Id, ((double)siteSubscription.DiskUsedMB / 1024.0).ToString("F2"), (num / 1024.0).ToString("F2"), ((double)num2 / 1024.0).ToString("F2"));
				SetWriteLockOnSitesForSubscription(shouldLockSubscription: true, tenantStore, db);
			}
		}
	}

	private void SetWriteLockOnSitesForSubscription(bool shouldLockSubscription, SPTenantStore tenantStore, SPContentDatabase db)
	{
		if (!SPCommonKillSwitches.RemoveStorageLockKillSwitchActivated())
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SetWriteLockBasedOnUsage", TaggingUtilities.ReserveTag(6666122u), TaggingUtilities.ReserveTag(6666123u), TaggingUtilities.ReserveTag(6666124u), SPLogType.Diagnostic);
		SPSiteSubscription siteSubscription = tenantStore.SiteSubscription;
		int count = siteSubscription.GetDiskUsedDatabases().Count;
		if (shouldLockSubscription && count > 1)
		{
			ULS.SendTraceTag(6666125u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping setting writelock state on subscription {0}. Subscription has {1} content dbs.", siteSubscription.Id.Id, count);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6666126u), $"Subscription {siteSubscription.Id.Id} with multiple content DB's is using more storage than purchased. Contact the customer's TAM.");
			return;
		}
		if ((VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.QuotaToUsage) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.QuotaToUsageLock)) || !shouldLockSubscription)
		{
			ULS.SendTraceTag(6666127u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Changing writelock state to {0} on subscription {1}.", shouldLockSubscription, siteSubscription.Id.Id);
			siteSubscription.LockedDueToUsageOverage = shouldLockSubscription;
			SPSiteQuery sPSiteQuery = new SPSiteQuery(db);
			sPSiteQuery.SiteSubscriptionId = siteSubscription.Id.Id;
			SPSiteInfoCollection sPSiteInfoCollection = sPSiteQuery.Execute();
			foreach (SPSiteInfo item in sPSiteInfoCollection)
			{
				using SPSite sPSite = new SPSite(item.SiteId);
				SPWebTemplate.WebTemplate webTemplateId = (SPWebTemplate.WebTemplate)sPSite.RootWeb.WebTemplateId;
				bool flag = webTemplateId == (SPWebTemplate.WebTemplate)10043;
				bool flag2 = webTemplateId == SPWebTemplate.WebTemplate.TenantAdmin || webTemplateId == SPWebTemplate.WebTemplate.CentralAdmin;
				bool flag3 = webTemplateId == SPWebTemplate.WebTemplate.MySitePersonalWebTemplate;
				if (!flag && !flag2 && !flag3)
				{
					sPSite.WriteLocked = shouldLockSubscription;
				}
			}
		}
		sPReliabilityMonitor.Success();
	}

	private static bool IsSubscriptionReadyForNextAlertEmail(SPTenantStore tenantStore)
	{
		if (!DateTime.TryParse(tenantStore.GetProperty("LastSubscriptionQuotaNotification"), out var result))
		{
			return true;
		}
		return (DateTime.UtcNow - result).TotalHours > 24.0;
	}

	private void SendOverQuotaEmail(SPTenantStore tenantStore)
	{
		SPSiteSubscription siteSubscription = tenantStore.SiteSubscription;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.QuotaToUsage))
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SendSubscriptionOverQuotaEmail", TaggingUtilities.ReserveTag(6666128u), TaggingUtilities.ReserveTag(6666129u), TaggingUtilities.ReserveTag(6666130u), SPLogType.Diagnostic);
		Guid iD;
		using (SPSite sPSite = SPUtility.GetTenantAdminSite(siteSubscription))
		{
			if (sPSite == null)
			{
				string text = $"No admin site found. Unable to send mail for subscription {siteSubscription.Id.Id}";
				ULS.SendTraceTag(6666131u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6666132u), text);
				return;
			}
			iD = sPSite.ID;
		}
		try
		{
			SPQuotaEmail.SendOverQuotaEmail(iD, isTenantFull: true);
			ULS.SendTraceTag(6666133u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Sent over subscription purchased storage mail for subscription {0}", siteSubscription.Id.Id);
			tenantStore.AddOrUpdateProperty("LastSubscriptionQuotaNotification", DateTime.UtcNow.ToString());
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			string output = $"Unable to send subscription over purchased storage mail for subscription {siteSubscription.Id.Id}";
			ULS.SendTraceTag(6666134u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, output);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6666135u), ex);
		}
	}
}
