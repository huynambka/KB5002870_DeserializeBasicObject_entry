namespace Microsoft.SharePoint.Administration;

internal class SPPrincipalMigrationEventCounter
{
	public int ContentDatabaseCount;

	public int SPSiteCount;

	public int SPSiteSuccess;

	public int SPSitesSkipped;

	public int SPSitesNotInContentDb;

	public int SPSitesCouldNotUnlock;

	public int SPSitesMigrationError;

	public int UserNotInSourceFormatCount;

	public int UserAlreadyMigrated;

	public int UserUnhandledCount;

	public int UserSucceededCount;

	public int UserFailedCount;

	public int UserPendingCount;

	public int UserSkipped;

	public int UserIgnoredCount;
}
