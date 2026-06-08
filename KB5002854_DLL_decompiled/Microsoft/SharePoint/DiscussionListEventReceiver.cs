namespace Microsoft.SharePoint;

internal sealed class DiscussionListEventReceiver : SPItemEventReceiver
{
	public override void ItemAdded(SPItemEventProperties properties)
	{
		SPWeb web = properties.Web;
		SPListItem listItem = properties.ListItem;
		if (web == null || listItem == null)
		{
			return;
		}
		base.EventFiringEnabled = false;
		try
		{
			DiscussionListHelpers.HandleDiscussionItemAdded(web, listItem);
		}
		finally
		{
			base.EventFiringEnabled = true;
		}
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		SPListItem listItem = properties.ListItem;
		if (listItem == null)
		{
			return;
		}
		base.EventFiringEnabled = false;
		try
		{
			DiscussionListHelpers.HandleDiscussionItemUpdated(listItem);
		}
		finally
		{
			base.EventFiringEnabled = true;
		}
	}

	public override void ItemDeleted(SPItemEventProperties properties)
	{
		SPWeb web = properties.Web;
		SPList list = properties.List;
		SPListItem listItem = properties.ListItem;
		if (web == null || list == null || listItem == null)
		{
			return;
		}
		base.EventFiringEnabled = false;
		try
		{
			DiscussionListHelpers.HandleDiscussionItemDeleted(web, list, listItem);
		}
		finally
		{
			base.EventFiringEnabled = true;
		}
	}
}
