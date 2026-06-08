using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum SPSiteDeleteFlags
{
	None = 0,
	DeleteADAccounts = 1,
	ImmediateDelete = 2,
	ExpireInRecycleBin = 4,
	DeleteIsForMigration = 8,
	CheckComplianceFlags = 0x10
}
