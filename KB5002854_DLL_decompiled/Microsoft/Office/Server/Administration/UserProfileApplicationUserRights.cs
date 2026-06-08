using System;

namespace Microsoft.Office.Server.Administration;

[Flags]
internal enum UserProfileApplicationUserRights : ulong
{
	All = 0xFuL,
	BlockDefaultDocLibAccess = 0x20uL,
	CreatePersonalSite = 2uL,
	None = 0uL,
	UseMicrobloggingAndFollowing = 8uL,
	UsePersonalFeatures = 1uL,
	UseSocialFeatures = 4uL
}
