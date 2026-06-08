using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPSharingGeneratedAlerts
{
	private static readonly string SharingGeneratedAlertItemId = "SharingGeneratedAlertItemId";

	private static bool IsFeatureEnabled(SPListItem item)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingGeneratedAlerts))
		{
			return item.ParentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary;
		}
		return false;
	}

	internal static void AddAlert(SPUser user, SPListItem item)
	{
		if (IsFeatureEnabled(item))
		{
			AddAlertForUser(user, item);
		}
	}

	internal static void AddAlert(List<SPUser> userList, SPListItem item)
	{
		if (!IsFeatureEnabled(item))
		{
			return;
		}
		foreach (SPUser user in userList)
		{
			AddAlertForUser(user, item);
		}
	}

	internal static void AddAlertForUser(SPUser user, SPListItem item)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Adding alert while sharing a document", TaggingUtilities.ReserveTag(7094623u), TaggingUtilities.ReserveTag(7094624u), TaggingUtilities.ReserveTag(7094625u));
		try
		{
			SPAlertCollection alerts = user.Alerts;
			SPAlert sPAlert = null;
			foreach (SPAlert item2 in alerts)
			{
				if (item2.Properties[SharingGeneratedAlertItemId] != null && item2.Properties[SharingGeneratedAlertItemId].ToString(CultureInfo.InvariantCulture) == item.ID.ToString(CultureInfo.InvariantCulture))
				{
					sPAlert = item2;
					break;
				}
			}
			if (sPAlert == null)
			{
				sPAlert = alerts.Add();
				sPAlert.AlertType = SPAlertType.Item;
				sPAlert.Item = item;
				sPAlert.Title = item["FileLeafRef"] as string;
				sPAlert.EventType = SPEventType.All;
				sPAlert.EventTypeBitmask = -1;
				sPAlert.Properties["EventTypeIndex"] = "-1";
				sPAlert.Properties["FilterIndex"] = "1";
				sPAlert.Filter = "<Query><Neq><Value type=\"string\">" + user.Name.ToLowerInvariant() + "</Value><FieldRef name=\"Editor/New\" /></Neq></Query>";
				sPAlert.AlertFrequency = SPAlertFrequency.Daily;
				sPAlert.DeliveryChannels = SPAlertDeliveryChannels.Email;
				sPAlert.AlertTemplate = item.ParentList.AlertTemplate;
				sPAlert.Properties[SharingGeneratedAlertItemId] = item.ID.ToString(CultureInfo.InvariantCulture);
				sPAlert.Update(bSendMail: false);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex.ToString());
			ULS.SendTraceTag(7094626u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding an alert failed for user: {0} with Exception: {1}", user, ex);
		}
	}
}
