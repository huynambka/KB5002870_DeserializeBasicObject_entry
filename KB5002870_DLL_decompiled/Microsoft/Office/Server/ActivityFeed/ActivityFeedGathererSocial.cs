using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class ActivityFeedGathererSocial
{
	internal ActivityFeedGathererSocial(ActivityManager activityManager)
	{
	}

	internal void ExecuteActivityFeedJob(DateTime previousRunTime)
	{
	}
}
