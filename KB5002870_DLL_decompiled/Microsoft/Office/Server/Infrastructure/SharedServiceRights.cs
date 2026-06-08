using System;

namespace Microsoft.Office.Server.Infrastructure;

[Flags]
[Obsolete("This enum is obsolete.")]
[Serializable]
public enum SharedServiceRights : ulong
{
	All = 0x3FuL,
	CreatePersonalSite = 2uL,
	ManageAnalytics = 0x20uL,
	ManageAudiences = 8uL,
	ManageUserProfiles = 4uL,
	None = 0uL,
	SetPermissions = 0x10uL,
	UsePersonalFeatures = 1uL
}
