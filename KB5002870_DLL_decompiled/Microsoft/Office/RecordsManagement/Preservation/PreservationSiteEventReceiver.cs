using System;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Preservation;

internal class PreservationSiteEventReceiver : SPItemEventReceiver
{
	internal const string ReceiverName = "PreservationSiteEventReceiver";

	public override void ItemAdding(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemAdding(properties);
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.ListItem == null)
		{
			PreservationUtility.HandleCopyOnWrite(properties, deleteItemEvent: false, deleteAttachmentEvent: false);
		}
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemDeleting(properties);
		if (SPComplianceUtility.IsItemDeletingEventTriggeredByCrossLibraryMove(properties))
		{
			ULS.SendTraceTag(587232792u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Skip preservation for cross library move");
		}
		else
		{
			PreservationUtility.HandleCopyOnWrite(properties, deleteItemEvent: true, deleteAttachmentEvent: false);
		}
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemUpdating(properties);
		PreservationUtility.HandleCopyOnWrite(properties, deleteItemEvent: false, deleteAttachmentEvent: false);
	}

	public override void ItemVersionDeleting(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemVersionDeleting(properties);
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("PreservationSiteEventReceiver");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			HoldSettings holdSettings = new HoldSettings(properties.Site);
			if (holdSettings.IsOnHold(properties.RelativeWebUrl, PreservationUtility.GetCreatedDate(properties.ListItem), PreservationUtility.GetModifiedDate(properties.ListItem)))
			{
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.CannotDeleteVersionOfItemOnHold);
			}
		});
	}

	public override void ItemAttachmentDeleting(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemAttachmentDeleting(properties);
		PreservationUtility.HandleCopyOnWrite(properties, deleteItemEvent: false, deleteAttachmentEvent: true);
	}
}
