using System;

namespace Microsoft.SharePoint.Upgrade;

[Flags]
public enum SPContentDatabaseIntegrityCheckOptions
{
	None = 0,
	CalledFromHealthRule = 1,
	ExtendedAdminCheck = 2,
	ShowLocation = 4,
	CalledFromBackend = 8
}
