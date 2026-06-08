namespace Microsoft.Office.Server.UserProfiles.PowerShell;

internal class ImportExportStrings
{
	internal const string AttachingDBString = "Attaching transfer database";

	internal const string CopyTableString = "Copying data for table {0}";

	internal const string CreatingDBString = "Creating transfer database";

	internal const string DeletingDBString = "Deleting transfer database";

	internal const string DetachingDBString = "Detaching transfer database";

	internal const string ExecutionTimeString = "Execution time: {0}";

	internal const string ExportingDataString = "Exporting data";

	internal const string ImportingDataString = "Importing data";

	internal const string MissingSiteSubString = "Site subscription {0} does not exist in the source database";

	internal const string UnexpectedSiteSubString = "Site subscription {0} already exists in the target database";

	internal const string UpdatingTenantsToHiddenState = "Updating all Tenants to Hidden state in the transfer database";

	internal const string UserProfilePowerShell_InvalidDatabase = "The Database parameter must be set properly.";

	internal const string UserProfilePowerShell_InvalidSubscriptionIDs = "The SubscriptionIDs parameter is null or empty.";

	internal const string UserProfilePowerShell_SubscriptionIDsCountMismatch = "You must specify the same number of subscriptionIDs and target site subscriptionIDs";

	internal const string VersionMismatch = "The database being imported has a different schema version than the target database.";

	internal const string VersionMissing = "The database does not have a version in the versions table.";
}
