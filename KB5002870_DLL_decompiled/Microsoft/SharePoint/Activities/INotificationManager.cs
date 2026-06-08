using System.Collections.Generic;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;

namespace Microsoft.SharePoint.Activities;

internal interface INotificationManager
{
	string SendPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web);
}
