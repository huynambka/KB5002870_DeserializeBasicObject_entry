using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Preservation;

internal class TenantHoldListEventReceiver : SPListEventReceiver
{
	internal const string ReceiverName = "TenantHoldListEventReceiver";

	public override void ListDeleting(SPListEventProperties properties)
	{
		((SPListEventReceiver)this).ListDeleting(properties);
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("TenantHoldListEventReceiver");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			if (!Utility.IsInContentDeploymentContext() && !CheckSiteIsProvisionedKillSwitch.IsInWebProvisioning(properties.Web))
			{
				SPSite site = properties.Web.Site;
				if (SPComplianceUtility.IsGlobalHoldFlightEnabled(properties.Web.Site) && properties.Web.TenantHoldEnabled)
				{
					HoldSettings holdSettings = new HoldSettings(site);
					if (!holdSettings.IsOnHold(properties.List.ParentWebUrl))
					{
						SPSiteSubscription siteSubscription = properties.Web.Site.SiteSubscription;
						if (siteSubscription != null)
						{
							TenantHoldSettings tenantHoldSettings = new TenantHoldSettings(siteSubscription);
							List<HoldInfo> excludedHolds = holdSettings.GetExcludedHolds();
							if (!PreservationUtility.IsExcluded(properties.Web, tenantHoldSettings, excludedHolds) && tenantHoldSettings.HasHold(properties.Web.Site))
							{
								if (properties.List.ItemCount > 0)
								{
									((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
									((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.DeleteListOnHoldError);
									ULS.SendTraceTag(18494290u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Deletion of list [{0}] was prevented because it is not empty.", properties.ListTitle);
								}
								else
								{
									ULS.SendTraceTag(18494291u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Deletion of list [{0}] was allowed because it is empty.", properties.ListTitle);
								}
							}
						}
					}
				}
			}
		});
	}
}
