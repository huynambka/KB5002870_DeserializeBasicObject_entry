namespace Microsoft.Office.Server.ActivityFeed;

internal class ActivityTemplateSchema
{
	internal enum Index
	{
		ActivityTemplateId = 1,
		ActivityTypeId = 2,
		CreatedBy = 8,
		CreationTime = 3,
		IsMultivalued = 7,
		LastUpdateTime = 4,
		ModifiedBy = 9,
		PartitionId = 0,
		TitleFormatLocStringName = 5,
		TitleFormatLocStringResourceFile = 6
	}

	internal const string ActivityTemplateId = "ActivityTemplateId";

	internal const string ActivityTypeId = "ActivityTypeId";

	internal const string CreatedBy = "CreatedBy";

	internal const string CreationTime = "CreationTime";

	internal const string IsMultivalued = "IsMultivalued";

	internal const string LastUpdateTime = "LastUpdateTime";

	internal static Microsoft.Office.Server.ActivityFeed.ActivityFeedSchemaMapping[] Mapping;

	internal const string ModifiedBy = "ModifiedBy";

	internal const string PartitionId = "PartitionId";

	internal const string SProc_Delete = "activityFeed_DeleteActivityTemplates";

	internal const string SProc_Get = "activityFeed_GetActivityTemplates";

	internal const string SProc_Insert = "activityFeed_InsertActivityTemplates";

	internal const string SProc_Update = "activityFeed_UpdateActivityTemplates";

	internal const string TitleFormatLocStringName = "TitleFormatLocStringName";

	internal const string TitleFormatLocStringResourceFile = "TitleFormatLocStringResourceFile";
}
