namespace Microsoft.SharePoint.Administration;

public enum SPWebApplicationMigrationFailure
{
	Failure,
	SqlException,
	ContentDatabaseLoadException,
	ContentDatabaseMigrateException,
	SiteLoadException,
	SiteMigrateException,
	UserLoadException,
	UserMigrateException,
	CallbackSetupFailure,
	CallbackSetupException,
	CallbackException,
	PermissionAddException,
	PermissionMissingException,
	PermissionRemoveException,
	SiteRecrawlEventNotSet
}
