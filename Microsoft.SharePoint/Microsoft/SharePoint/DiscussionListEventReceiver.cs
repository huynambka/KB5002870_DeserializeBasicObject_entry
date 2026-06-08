using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020019E9 RID: 6633
	internal sealed class DiscussionListEventReceiver : SPItemEventReceiver
	{
		// Token: 0x06010B7E RID: 68478 RVA: 0x00676EF4 File Offset: 0x006750F4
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

		// Token: 0x06010B7F RID: 68479 RVA: 0x00676F40 File Offset: 0x00675140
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

		// Token: 0x06010B80 RID: 68480 RVA: 0x00676F80 File Offset: 0x00675180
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
}
