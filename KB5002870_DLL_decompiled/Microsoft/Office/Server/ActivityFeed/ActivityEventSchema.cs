namespace Microsoft.Office.Server.ActivityFeed;

internal class ActivityEventSchema
{
	internal enum Index
	{
		ActivityEventId = 1,
		ActivityTypeId = 4,
		CreationTime = 5,
		EntityId = 3,
		EntityTypeId = 2,
		IsRolledUp = 8,
		ItemPrivacy_Consolidated = 9,
		LastUpdateTime = 6,
		PartitionId = 0,
		TemplateVariable = 7
	}

	internal const string AccountName = "AccountName";

	internal const string ActivityEventId = "ActivityEventId";

	internal const string ActivityTypeId = "ActivityTypeId";

	internal const string BatchSizeParam = "@batchSize";

	internal const string CreationTime = "CreationTime";

	internal const string EntityId = "EntityId";

	internal const string EntityTypeId = "EntityTypeId";

	internal const string Id = "Id";

	internal const int Index_ActivityEventId_Consolidated = 1;

	internal const int Index_ActivityEventId_Published = 0;

	internal const int Index_ActivityTypeId_Consolidated = 4;

	internal const int Index_ActivityTypeId_Published = 4;

	internal const int Index_EntityId_Consolidated = 3;

	internal const int Index_EntityId_Published = 3;

	internal const int Index_PartitionId_Consolidated = 0;

	internal const int Index_PartitionId_Published = 0;

	internal const string IsRolledUp = "IsRolledUp";

	internal const string ItemPrivacy = "ItemPrivacy";

	internal const string LastUpdateTime = "LastUpdateTime";

	internal static readonly Microsoft.Office.Server.ActivityFeed.ActivityFeedSchemaMapping[] MappingConsolidated;

	internal static readonly Microsoft.Office.Server.ActivityFeed.ActivityFeedSchemaMapping[] MappingPublished;

	internal const string MinEventTimeParam = "@minEventTime";

	internal const string PartitionId = "PartitionId";

	internal const string PublisherEntityIdParam = "@publisherEntityId";

	internal const string PublisherPartitionIdParam = "@publisherPartitionId";

	internal const string SProc_DeleteConsolidated = "activityFeed_DeleteActivityEventsConsolidated";

	internal const string SProc_DeletePublished = "activityFeed_DeleteActivityEventsPublished";

	internal const string SProc_GetConsolidated = "activityFeed_GetActivityEventsConsolidated";

	internal const string SProc_GetLatestLastUpdateTimeConsolidated = "activityFeed_GetLatestLastUpdateTimeConsolidated";

	internal const string SProc_GetLatestLastUpdateTimePublished = "activityFeed_GetLatestLastUpdateTimePublished";

	internal const string SProc_GetPublished = "activityFeed_GetActivityEventsPublished";

	internal const string SProc_InsertConsolidated = "activityFeed_InsertActivityEventsConsolidated";

	internal const string SProc_InsertPublished = "activityFeed_InsertActivityEventsPublished";

	internal const string SProc_UpdateConsolidated = "activityFeed_UpdateActivityEventsConsolidated";

	internal const string SProc_UpdatePublished = "activityFeed_UpdateActivityEventsPublished";

	internal const string TemplateVariable = "TemplateVariable";

	internal const string UseStoredPreferencesParam = "@useStoredPreferences";

	internal const string ViewerEntityIdParam = "@viewerEntityId";

	internal const string ViewerPartitionIdParam = "@viewerPartitionId";

	internal const string ViewerRights = "@viewerRights";
}
