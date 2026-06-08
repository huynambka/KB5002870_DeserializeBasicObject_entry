using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.RecordsManagement.Preservation;

internal class TenantHoldSiteEventReceiver : SPItemEventReceiver
{
	internal const string ReceiverName = "TenantHoldSiteEventReceiver";

	private static Guid StopBlockVerisonDeleteOnExcludeSiteKillSwitch = new Guid("E57EB387-6170-4A60-9023-E9DA70D1B400");

	public static bool ShouldStopBlockVerisonDeleteOnExcludeSite()
	{
		return !SPKillSwitch.IsActivated(StopBlockVerisonDeleteOnExcludeSiteKillSwitch, "12/14/2017", "StopBlockVerisonDeleteOnExcludeSite");
	}

	public override void ItemAdding(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemAdding(properties);
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.ListItem == null)
		{
			PreservationUtility.HandleCopyOnWrite(properties, deleteItemEvent: false, deleteAttachmentEvent: false, isTenantHold: true);
		}
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemDeleting(properties);
		if (SPComplianceUtility.IsItemDeletingEventTriggeredByCrossLibraryMove(properties))
		{
			ULS.SendTraceTag(587232791u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Skip preservation for cross library move");
		}
		else
		{
			PreservationUtility.HandleCopyOnWrite(properties, deleteItemEvent: true, deleteAttachmentEvent: false, isTenantHold: true);
		}
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemUpdating(properties);
		PreservationUtility.HandleCopyOnWrite(properties, deleteItemEvent: false, deleteAttachmentEvent: false, isTenantHold: true);
	}

	public override void ItemVersionDeleting(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemVersionDeleting(properties);
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("TenantHoldSiteEventReceiver");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			SPSite site = properties.Site;
			if (SPComplianceUtility.IsGlobalHoldFlightEnabled(site) && properties.Web.TenantHoldEnabled)
			{
				DateTime createdDate = PreservationUtility.GetCreatedDate(properties.ListItem);
				DateTime modifiedDate = PreservationUtility.GetModifiedDate(properties.ListItem);
				HoldSettings holdSettings = new HoldSettings(site);
				if (!holdSettings.IsOnHold(properties.RelativeWebUrl, createdDate, modifiedDate))
				{
					SPSiteSubscription siteSubscription = properties.Site.SiteSubscription;
					if (siteSubscription != null)
					{
						TenantHoldSettings tenantHoldSettings = new TenantHoldSettings(siteSubscription);
						if (ShouldStopBlockVerisonDeleteOnExcludeSite())
						{
							List<HoldInfo> excludedHolds = holdSettings.GetExcludedHolds();
							if (!PreservationUtility.IsExcluded(properties.Web, tenantHoldSettings, excludedHolds) && tenantHoldSettings.IsOnHold(properties.ListItem, createdDate, modifiedDate))
							{
								((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
								((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.CannotDeleteVersionOfItemOnHold);
							}
						}
						else if (tenantHoldSettings.IsOnHold(properties.ListItem, createdDate, modifiedDate))
						{
							((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
							((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.CannotDeleteVersionOfItemOnHold);
						}
					}
				}
			}
		});
	}

	public override void ItemAttachmentDeleting(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemAttachmentDeleting(properties);
		PreservationUtility.HandleCopyOnWrite(properties, deleteItemEvent: false, deleteAttachmentEvent: true, isTenantHold: true);
	}
}
