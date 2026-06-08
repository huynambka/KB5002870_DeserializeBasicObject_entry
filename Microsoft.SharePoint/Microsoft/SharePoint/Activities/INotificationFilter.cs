using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001F9 RID: 505
	internal interface INotificationFilter
	{
		// Token: 0x06001C1C RID: 7196
		bool FilterOutNotification(SPListItem spListItem);
	}
}
