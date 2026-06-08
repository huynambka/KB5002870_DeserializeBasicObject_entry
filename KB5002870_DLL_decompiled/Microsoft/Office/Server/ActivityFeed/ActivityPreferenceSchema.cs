namespace Microsoft.Office.Server.ActivityFeed;

internal class ActivityPreferenceSchema
{
	internal enum Index
	{
		ActivityTypeId = 2,
		EntityId = 1,
		PartitionId = 0
	}

	internal const string ActivityTypeId = "ActivityTypeId";

	internal const string EntityId = "EntityId";

	internal static Microsoft.Office.Server.ActivityFeed.ActivityFeedSchemaMapping[] Mapping;

	internal const string PartitionId = "PartitionId";

	internal const string SProc_Delete = "activityFeed_DeleteIfExistsActivityPreference";

	internal const string SProc_Get = "activityFeed_GetActivityPreferences";

	internal const string SProc_Insert = "activityFeed_InsertIfNotExistsActivityPreference";
}
