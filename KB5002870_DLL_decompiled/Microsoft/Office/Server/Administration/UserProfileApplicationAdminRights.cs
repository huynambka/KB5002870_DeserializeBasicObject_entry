using System;

namespace Microsoft.Office.Server.Administration;

[Flags]
internal enum UserProfileApplicationAdminRights : ulong
{
	All = 0x3FuL,
	CrawlPeopleData = 8uL,
	ManageAudiences = 2uL,
	ManagePermissions = 4uL,
	ManageProfiles = 1uL,
	ManageSocialData = 0x10uL,
	ManageTenants = 0x20uL,
	None = 0uL
}
