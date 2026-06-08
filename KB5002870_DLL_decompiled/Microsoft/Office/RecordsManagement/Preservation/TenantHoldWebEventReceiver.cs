using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.RecordsManagement.Preservation;

internal class TenantHoldWebEventReceiver : SPWebEventReceiver
{
	internal const string ReceiverName = "TenantHoldWebEventReceiver";

	private static readonly Guid SkipBlockWebMovingKillSwitch = new Guid("BEE2683A-778B-4523-8F8B-007D1C29C7BE");

	public static bool ShouldUseSkipBlockWebMovingKillSwitch()
	{
		return !SPKillSwitch.IsActivated(SkipBlockWebMovingKillSwitch, "6/29/2017", "SkipBlockWebMovingKillSwitch");
	}

	public override void WebDeleting(SPWebEventProperties properties)
	{
		((SPWebEventReceiver)this).WebDeleting(properties);
		bool flag = true;
		if (!properties.CheckComplianceFlags || 1 == 0)
		{
			return;
		}
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("TenantHoldWebEventReceiver");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			if (!Utility.IsInContentDeploymentContext())
			{
				SPSite site = properties.Web.Site;
				if (SPComplianceUtility.IsGlobalHoldFlightEnabled(site) && properties.Web.TenantHoldEnabled)
				{
					HoldSettings holdSettings = new HoldSettings(site);
					if (!holdSettings.IsOnHold(properties.Web.ServerRelativeUrl))
					{
						TenantHoldSettings tenantHoldSettings = null;
						if (site.SiteSubscription != null)
						{
							tenantHoldSettings = new TenantHoldSettings(site.SiteSubscription);
						}
						List<HoldInfo> excludedHolds = holdSettings.GetExcludedHolds();
						if (!PreservationUtility.IsExcluded(properties.Web, tenantHoldSettings, excludedHolds) && tenantHoldSettings.HasHold(site))
						{
							((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
							((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationDeleteWebErrorMsg);
						}
					}
				}
			}
		});
	}

	public override void WebMoving(SPWebEventProperties properties)
	{
		((SPWebEventReceiver)this).WebMoving(properties);
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("TenantHoldWebEventReceiver");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			if (!Utility.IsInContentDeploymentContext() && !ShouldUseSkipBlockWebMovingKillSwitch())
			{
				SPSite site = properties.Web.Site;
				bool flag = SPComplianceUtility.IsGlobalHoldFlightEnabled(site);
				if (flag && properties.Web.TenantHoldEnabled && flag)
				{
					HoldSettings holdSettings = new HoldSettings(site);
					if (!holdSettings.IsOnHold(properties.Web.ServerRelativeUrl))
					{
						TenantHoldSettings tenantHoldSettings = null;
						if (site.SiteSubscription != null)
						{
							tenantHoldSettings = new TenantHoldSettings(site.SiteSubscription);
						}
						List<HoldInfo> excludedHolds = holdSettings.GetExcludedHolds();
						if (!PreservationUtility.IsExcluded(properties.Web, tenantHoldSettings, excludedHolds) && tenantHoldSettings.HasHold(site))
						{
							((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
							((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationDeleteWebErrorMsg);
						}
					}
				}
			}
		});
	}

	public override void SiteDeleting(SPWebEventProperties properties)
	{
		((SPWebEventReceiver)this).SiteDeleting(properties);
		bool flag = true;
		if (!properties.CheckComplianceFlags || 1 == 0)
		{
			return;
		}
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("TenantHoldWebEventReceiver");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			if (!Utility.IsInContentDeploymentContext())
			{
				SPSite site = properties.Web.Site;
				if (SPComplianceUtility.IsGlobalHoldFlightEnabled(site) && properties.Web.TenantHoldEnabled)
				{
					HoldSettings holdSettings = new HoldSettings(site);
					if (!holdSettings.IsOnHold(properties.Web.ServerRelativeUrl))
					{
						TenantHoldSettings tenantHoldSettings = null;
						if (site.SiteSubscription != null)
						{
							tenantHoldSettings = new TenantHoldSettings(site.SiteSubscription);
						}
						List<HoldInfo> excludedHolds = holdSettings.GetExcludedHolds();
						if (!PreservationUtility.IsExcluded(properties.Web, tenantHoldSettings, excludedHolds) && tenantHoldSettings.HasHold(site))
						{
							((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
							((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationDeleteSiteErrorMsg);
						}
					}
				}
			}
		});
	}
}
