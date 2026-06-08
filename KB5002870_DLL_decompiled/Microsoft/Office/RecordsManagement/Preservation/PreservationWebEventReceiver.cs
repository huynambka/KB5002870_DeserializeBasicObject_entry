using System;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Preservation;

internal class PreservationWebEventReceiver : SPWebEventReceiver
{
	internal const string ReceiverName = "PreservationWebEventReceiver";

	public override void WebDeleting(SPWebEventProperties properties)
	{
		((SPWebEventReceiver)this).WebDeleting(properties);
		bool flag = true;
		if (!properties.CheckComplianceFlags || 1 == 0)
		{
			return;
		}
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("PreservationWebEventReceiver");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			if (!Utility.IsInContentDeploymentContext())
			{
				SPSite site = properties.Web.Site;
				HoldSettings holdSettings = new HoldSettings(site);
				if (holdSettings.IsAnyParentOnHold(properties.ServerRelativeUrl))
				{
					((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
					((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationDeleteWebErrorMsg);
				}
			}
		});
	}

	public override void WebMoving(SPWebEventProperties properties)
	{
		((SPWebEventReceiver)this).WebMoving(properties);
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("PreservationWebEventReceiver");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			SPSite site = properties.Web.Site;
			HoldSettings holdSettings = new HoldSettings(site);
			if ((holdSettings.IsOnHold(properties.ServerRelativeUrl) || holdSettings.IsAnySubwebOnHold(properties.ServerRelativeUrl)) && !string.Equals(properties.ServerRelativeUrl, properties.NewServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
			{
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationMoveSiteErrorMsg);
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
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("PreservationWebEventReceiver");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			if (!Utility.IsInContentDeploymentContext())
			{
				SPSite site = properties.Web.Site;
				HoldSettings holdSettings = new HoldSettings(site);
				if (holdSettings.IsAnySubwebOnHold(properties.ServerRelativeUrl))
				{
					((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
					((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationDeleteSiteErrorMsg);
				}
			}
		});
	}

	public override void SiteMovingFromGeoLocation(SPWebEventProperties properties)
	{
		((SPWebEventReceiver)this).SiteMovingFromGeoLocation(properties);
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("PreservationWebEventReceiver");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			SPSite site = properties.Web.Site;
			HoldSettings holdSettings = new HoldSettings(site);
			if (holdSettings.IsAnySubwebOnHold(properties.ServerRelativeUrl))
			{
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationMoveSiteCrossGeoErrorMsg);
			}
		});
	}
}
