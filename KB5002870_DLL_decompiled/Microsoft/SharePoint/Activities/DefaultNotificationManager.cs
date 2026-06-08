using System.Collections.Generic;
using Microsoft.SharePoint.MicroService;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;

namespace Microsoft.SharePoint.Activities;

internal class DefaultNotificationManager : INotificationManager
{
	public string SendPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web)
	{
		return NotificationManager.SendPushNotification(activityEvent, recipients, web);
	}
}
