using System;
using System.Collections.Generic;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200022D RID: 557
	internal interface INotificationManager
	{
		// Token: 0x06001D7D RID: 7549
		string SendPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web);
	}
}
