using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ScheduledItemEventReceiver : SPItemEventReceiver
{
	public override void ItemAdded(SPItemEventProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.AfterProperties, "properties.AfterProperties");
		ULS.SendTraceTag(913322849u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ScheduledItemEventReceiver:ItemUpdating for item '{0}", properties.BeforeUrl);
		object obj = properties.AfterProperties["vti_doclibmodstat"];
		if (obj == null || Convert.ToInt32(obj, CultureInfo.InvariantCulture) != 0)
		{
			return;
		}
		EventReceiverUtility.RunItemEventReceiver("ScheduledItemEventReceiver.ItemUpdating", properties, delegate(SPListItem item)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			if (item != null && (int)item.FileSystemObjectType == 0)
			{
				ScheduledItem scheduledItem = PublishingPage.TryGetPublishingPage(item);
				if (scheduledItem != null)
				{
					if (!ScheduledItem.GetIsSchedulingEnabledOnList(item.ParentList))
					{
						scheduledItem = null;
					}
				}
				else
				{
					scheduledItem = ScheduledItem.GetScheduledItemNoThrow(item);
				}
				if (scheduledItem != null)
				{
					bool autoApproved = false;
					scheduledItem.Schedule(setModerationStatus: false, allowApprove: false, string.Empty, out autoApproved);
					if (!autoApproved)
					{
						properties.AfterProperties["vti_doclibmodstat"] = 4;
						ULS.SendTraceTag(913322850u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Overriding approval with scheduling on item '{0}'", properties.BeforeUrl);
					}
				}
			}
		});
	}
}
