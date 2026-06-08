namespace Microsoft.Office.Server.ActivityFeed;

internal class ActivityApplicationSchema
{
	internal enum Index
	{
		ApplicationId = 1,
		ApplicationName = 2,
		CreatedBy = 6,
		CreationTime = 4,
		Description = 3,
		IsSoftDeleted = 8,
		LastUpdateTime = 5,
		ModifiedBy = 7,
		PartitionId = 0
	}

	internal const string ApplicationId = "ApplicationId";

	internal const string ApplicationName = "ApplicationName";

	internal const string CreatedBy = "CreatedBy";

	internal const string CreationTime = "CreationTime";

	internal const string Description = "Description";

	internal const string IsSoftDeleted = "IsSoftDeleted";

	internal const string LastUpdateTime = "LastUpdateTime";

	internal static Microsoft.Office.Server.ActivityFeed.ActivityFeedSchemaMapping[] Mapping;

	internal const string ModifiedBy = "ModifiedBy";

	internal const string PartitionId = "PartitionId";

	internal const string SProc_Get = "activityFeed_GetActivityApplications";

	internal const string SProc_Insert = "activityFeed_InsertActivityApplications";

	internal const string SProc_Update = "activityFeed_UpdateActivityApplications";
}
