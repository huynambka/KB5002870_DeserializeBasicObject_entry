using System;

namespace Microsoft.SharePoint.Utilities.Sql;

[Flags]
public enum PartitionOptions
{
	None = 0,
	ShouldBackupAndRestore = 1,
	PreserveIdentity = 2,
	ReassignIdentity = 4,
	ShouldDelete = 8,
	ShouldDeleteOnlyOnMigrate = 0x10,
	AlwaysBackupRestoreAndMigrate = 9,
	AlwaysBRAndMWithIdentity = 0xB,
	AlwaysBRAndMWithoutIdentity = 0xD,
	ShouldDeleteWithIdentity = 0xA,
	ShouldDeleteWithoutIdentity = 0xC,
	AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate = 0x19
}
