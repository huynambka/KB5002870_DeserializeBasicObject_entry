using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum AccessInformationOptions
{
	None = 0,
	ExcludeCurrentUser = 1,
	ExcludeSiteAdmin = 2,
	ExcludeSecurityGroups = 4,
	RetrievePermissionLevels = 8,
	RetrievePermissionLevelsForTeamSite = 0x10
}
