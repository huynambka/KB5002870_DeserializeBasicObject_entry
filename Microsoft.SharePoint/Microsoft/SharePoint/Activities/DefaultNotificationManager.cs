using System;
using System.Collections.Generic;
using Microsoft.SharePoint.MicroService;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200022F RID: 559
	internal class DefaultNotificationManager : INotificationManager
	{
		// Token: 0x06001D7F RID: 7551 RVA: 0x001C75E9 File Offset: 0x001C57E9
		public string SendPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web)
		{
			return NotificationManager.SendPushNotification(activityEvent, recipients, web);
		}
	}
}
