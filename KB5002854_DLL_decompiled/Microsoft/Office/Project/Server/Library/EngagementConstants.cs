namespace Microsoft.Office.Project.Server.Library;

public static class EngagementConstants
{
	public enum MigrateResPlanError
	{
		None,
		MissingResources,
		AccessDenied,
		DatabaseError,
		Unknown
	}

	public const string ErrorId = "ErrorId";

	public const string ErrorDesc = "ErrorDesc";

	public const string RESPLAN_IS_MIGRATED = "RESPLAN_IS_MIGRATED";

	public const string MIGRATED_REV_COUNTER = "MIGRATED_REV_COUNTER";

	public const string MIGRATION_ERROR_INFO = "MIGRATION_ERROR_INFO";
}
