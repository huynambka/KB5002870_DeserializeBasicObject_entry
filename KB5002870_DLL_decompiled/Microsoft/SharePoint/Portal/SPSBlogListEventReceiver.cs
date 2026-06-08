using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPSBlogListEventReceiver : SPItemEventReceiver
{
	private static void AddBlogNotification(SPItemEventProperties properties, bool bAdd)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (!properties.List.EnableModeration)
		{
			if (bAdd)
			{
				FeedNotificationUtils.AddNewBlogNotification(properties.Web, properties.ListItem, properties.ListItem.Title);
			}
			return;
		}
		SPItemEventDataCollection afterProperties = properties.AfterProperties;
		if (afterProperties == null)
		{
			return;
		}
		string text = (string)afterProperties["_ModerationStatus"];
		if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result))
		{
			if (result != 0)
			{
				return;
			}
			SPModerationStatusType status = properties.ListItem.ModerationInformation.Status;
			if (bAdd || (int)status != 0)
			{
				string text2 = (string)afterProperties["Title"];
				if (string.IsNullOrEmpty(text2))
				{
					text2 = properties.ListItem.Title;
				}
				FeedNotificationUtils.AddNewBlogNotification(properties.Web, properties.ListItem, text2);
			}
		}
		else
		{
			ULS.SendTraceTag(1950371u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "SPSBlogListEventReceiver.AddBlogNotification(): Invalid moderation status value: {0}", text);
		}
	}

	public override void ItemAdded(SPItemEventProperties properties)
	{
		AddBlogNotification(properties, bAdd: true);
		((SPItemEventReceiver)this).ItemAdded(properties);
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		AddBlogNotification(properties, bAdd: false);
		((SPItemEventReceiver)this).ItemUpdating(properties);
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemDeleting(properties);
	}
}
