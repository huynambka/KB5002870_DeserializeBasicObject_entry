using System;
using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class ActivityFeedGathererProfile
{
	internal ActivityFeedGathererProfile(ActivityManager objManager)
	{
	}

	internal static UserProfileChangeQuery CreateUserProfileQuery(ActivityManager actManager, long latestLastEventId, DateTime latestLastUpdateTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool GetUserEventsIDRange(ActivityManager am, DateTime previousRunTime, DateTime currentRunTime, out long minEventID, out long maxEventID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ExecuteActivityFeedJob(DateTime previousRunTime)
	{
	}

	internal void CreateChangeMarkerEvent()
	{
	}
}
