using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPQuotaCacheResetJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "job-quota-cachereset";

	internal static readonly Guid QuotaCacheResetWorkItemType = new Guid("307A4324-B357-4205-87CC-499D859D75F3");

	public override string DisplayName => SPResource.GetString("TimerJobTitleQuotaCacheReset");

	public override string Description => SPResource.GetString("TimerJobDescriptionQuotaCacheReset");

	public override bool AutoDeleteWorkItemWhenException => false;

	public override bool EnableBackup => true;

	public SPQuotaCacheResetJobDefinition()
	{
	}

	public SPQuotaCacheResetJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.None)
	{
	}

	public override Guid WorkItemType()
	{
		return QuotaCacheResetWorkItemType;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ResetStorageCacheAutoMode", TaggingUtilities.ReserveTag(7434882u), TaggingUtilities.ReserveTag(7434883u), TaggingUtilities.ReserveTag(7434884u), SPLogType.Diagnostic))
		{
			using SPSite sPSite = new SPSite(workItem.SiteId);
			if (sPSite.SiteSubscription == null || !SPGlobal.IsSPO)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9302144u), "Site subscription is missing or job is not running in SPO");
				return true;
			}
			using (SPTenantStore sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(sPSite.SiteSubscription.Id, useTenantStoreCache: true))
			{
				if (sPTenantStore != null)
				{
					SPQuotaJobHelper.SetBulkAutoStorageStatus(sPTenantStore, isAutomaticEnabled: false);
				}
			}
			sPReliabilityMonitor.Success();
		}
		return true;
	}
}
