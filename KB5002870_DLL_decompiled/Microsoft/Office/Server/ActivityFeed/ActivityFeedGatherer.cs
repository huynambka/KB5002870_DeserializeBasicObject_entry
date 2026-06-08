using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ActivityFeedGatherer
{
	internal ActivityFeedGatherer(Microsoft.Office.Server.Administration.UserProfileApplication upa, Guid partitionId)
	{
	}

	internal ActivityFeedGatherer(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionId)
	{
	}

	internal ActivityFeedGatherer(Microsoft.Office.Server.Administration.UserProfileApplication upa)
	{
	}

	internal ActivityFeedGatherer(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy)
	{
	}

	internal ActivityFeedGatherer()
	{
	}

	internal ActivityFeedGatherer(ActivityManager am)
	{
	}

	internal static void GetLatestLastUpdateTime(ActivityManager am, out DateTime latestLUTConsolidated, out DateTime latestLUTPublished)
	{
	}

	internal static void GetUsersColleaguesAndRights(ActivityManager am, UserProfileChangeCollection changeColl, int startIndex, out Dictionary<long, MinimalPerson> owners, out Dictionary<long, List<MinimalPerson>> colleaguesOfOwners, out int numChangesProcessed)
	{
	}

	public static void GetUsersColleaguesAndRights(ActivityManager am, List<long> bulkRecordIds, out Dictionary<long, MinimalPerson> owners, out Dictionary<long, List<MinimalPerson>> colleaguesOfOwners)
	{
	}

	public static void MulticastActivityEvents(ActivityManager objManager, List<ActivityEvent> eventsToTryToMulticast, Dictionary<long, List<MinimalPerson>> colleaguesOfOwners, out Dictionary<long, List<ActivityEvent>> eventsConsolidatedPerOwner)
	{
	}

	public static void BatchWriteActivityEvents(List<ActivityEvent> events, int startIndex, int numToWrite)
	{
	}

	public static void CollectActivityEventsToConsolidate(Dictionary<long, List<ActivityEvent>> eventsConsolidatedPerOwner, out List<ActivityEvent> eventsConsolidated)
	{
	}

	internal static void ActivateActivityFeedsInPartition(Microsoft.Office.Server.Administration.UserProfileApplication upa, Guid partitionId)
	{
	}

	internal static void ActivateActivityFeedsInPartition(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionId)
	{
	}

	internal static void ActivateActivityFeedsInPartition(ActivityManager am)
	{
	}

	internal void ExecuteActivityFeedJob()
	{
	}

	internal static void ExecuteActivityFeedJob(ActivityManager am)
	{
	}

	internal static void ActivateActivityFeedsCleanupInPartition(Microsoft.Office.Server.Administration.UserProfileApplication upa, Guid partitionId)
	{
	}

	internal void ExecuteActivityFeedCleanupJob()
	{
	}

	internal static void ExecuteActivityFeedCleanupJob(ActivityManager am)
	{
	}
}
