using System;

namespace Microsoft.SharePoint.Administration;

[Flags]
public enum SPDatabaseMigrationOptions
{
	None = 0,
	Overwrite = 1,
	CleanupOnFailure = 2,
	UseLinkedSqlServer = 4
}
