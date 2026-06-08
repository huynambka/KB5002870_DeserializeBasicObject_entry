namespace Microsoft.Office.Server.ActivityFeed;

internal class ActivityTypeSchema
{
	internal enum Index
	{
		ActivityTypeId = 1,
		ActivityTypeName = 3,
		ActivityTypeNameLocStringName = 5,
		ActivityTypeNameLocStringResourceFile = 4,
		AllowRollup = 9,
		ApplicationId = 2,
		CreatedBy = 14,
		CreationTime = 7,
		Description = 6,
		GatheringInterval = 12,
		IsConsolidated = 10,
		IsPublished = 11,
		IsSoftDeleted = 16,
		ItemTimeToLive = 13,
		LastUpdateTime = 8,
		ModifiedBy = 15,
		PartitionId = 0
	}

	internal const string ActivityTypeId = "ActivityTypeId";

	internal const string ActivityTypeName = "ActivityTypeName";

	internal const string ActivityTypeNameLocStringName = "ActivityTypeNameLocStringName";

	internal const string ActivityTypeNameLocStringResourceFile = "ActivityTypeNameLocStringResourceFile";

	internal const string AllowRollup = "AllowRollup";

	internal const string ApplicationId = "ApplicationId";

	internal const string CreatedBy = "CreatedBy";

	internal const string CreationTime = "CreationTime";

	internal const string Description = "Description";

	internal const string GatheringInterval = "GatheringInterval";

	internal const string IsConsolidated = "IsConsolidated";

	internal const string IsPublished = "IsPublished";

	internal const string IsSoftDeleted = "IsSoftDeleted";

	internal const string ItemTimeToLive = "ItemTimeToLive";

	internal const string LastUpdateTime = "LastUpdateTime";

	internal const string LogoUrl = "LogoUrl";

	internal static Microsoft.Office.Server.ActivityFeed.ActivityFeedSchemaMapping[] Mapping;

	internal const string ModifiedBy = "ModifiedBy";

	internal const string PartitionId = "PartitionId";

	internal const string SProc_Delete = "activityFeed_DeleteActivityTypes";

	internal const string SProc_Get = "activityFeed_GetActivityTypes";

	internal const string SProc_Insert = "activityFeed_InsertActivityTypes";

	internal const string SProc_Update = "activityFeed_UpdateActivityTypes";
}
