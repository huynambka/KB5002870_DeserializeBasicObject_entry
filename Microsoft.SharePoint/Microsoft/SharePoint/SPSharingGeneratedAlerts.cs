using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EC2 RID: 7874
	internal static class SPSharingGeneratedAlerts
	{
		// Token: 0x060137E8 RID: 79848 RVA: 0x0078A474 File Offset: 0x00788674
		private static bool IsFeatureEnabled(SPListItem item)
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingGeneratedAlerts) && item.ParentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary;
		}

		// Token: 0x060137E9 RID: 79849 RVA: 0x0078A4A2 File Offset: 0x007886A2
		internal static void AddAlert(SPUser user, SPListItem item)
		{
			if (SPSharingGeneratedAlerts.IsFeatureEnabled(item))
			{
				SPSharingGeneratedAlerts.AddAlertForUser(user, item);
			}
		}

		// Token: 0x060137EA RID: 79850 RVA: 0x0078A4B4 File Offset: 0x007886B4
		internal static void AddAlert(List<SPUser> userList, SPListItem item)
		{
			if (SPSharingGeneratedAlerts.IsFeatureEnabled(item))
			{
				foreach (SPUser spuser in userList)
				{
					SPSharingGeneratedAlerts.AddAlertForUser(spuser, item);
				}
			}
		}

		// Token: 0x060137EB RID: 79851 RVA: 0x0078A50C File Offset: 0x0078870C
		internal static void AddAlertForUser(SPUser user, SPListItem item)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Adding alert while sharing a document", TaggingUtilities.ReserveTag(7094623U), TaggingUtilities.ReserveTag(7094624U), TaggingUtilities.ReserveTag(7094625U), SPLogType.Engagement, null))
			{
				try
				{
					SPAlertCollection alerts = user.Alerts;
					SPAlert spalert = null;
					foreach (object obj in alerts)
					{
						SPAlert spalert2 = (SPAlert)obj;
						if (spalert2.Properties[SPSharingGeneratedAlerts.SharingGeneratedAlertItemId] != null && spalert2.Properties[SPSharingGeneratedAlerts.SharingGeneratedAlertItemId].ToString(CultureInfo.InvariantCulture) == item.ID.ToString(CultureInfo.InvariantCulture))
						{
							spalert = spalert2;
							break;
						}
					}
					if (spalert == null)
					{
						spalert = alerts.Add();
						spalert.AlertType = SPAlertType.Item;
						spalert.Item = item;
						spalert.Title = item["FileLeafRef"] as string;
						spalert.EventType = SPEventType.All;
						spalert.EventTypeBitmask = -1;
						spalert.Properties["EventTypeIndex"] = "-1";
						spalert.Properties["FilterIndex"] = "1";
						spalert.Filter = "<Query><Neq><Value type=\"string\">" + user.Name.ToLowerInvariant() + "</Value><FieldRef name=\"Editor/New\" /></Neq></Query>";
						spalert.AlertFrequency = SPAlertFrequency.Daily;
						spalert.DeliveryChannels = SPAlertDeliveryChannels.Email;
						spalert.AlertTemplate = item.ParentList.AlertTemplate;
						spalert.Properties[SPSharingGeneratedAlerts.SharingGeneratedAlertItemId] = item.ID.ToString(CultureInfo.InvariantCulture);
						spalert.Update(false);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex.ToString(), null);
					ULS.SendTraceTag(7094626U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding an alert failed for user: {0} with Exception: {1}", new object[] { user, ex });
				}
			}
		}

		// Token: 0x0400CBA9 RID: 52137
		private static readonly string SharingGeneratedAlertItemId = "SharingGeneratedAlertItemId";
	}
}
