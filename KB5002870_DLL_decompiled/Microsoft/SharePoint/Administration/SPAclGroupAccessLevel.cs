using System;

namespace Microsoft.SharePoint.Administration;

[Flags]
[Serializable]
internal enum SPAclGroupAccessLevel
{
	None = 0,
	WSSWPG_ReadExecute = 1,
	WSSWPG_Full = 2,
	WSSWPG_GroupMask = 3,
	LocalUsers_ReadExecute = 4,
	ValidFlagsMask = 7,
	SecureAdminAccess = 0,
	ApplicationFolder = 1,
	UserCodeAssemblyCache = 2,
	AppBinFolder = 5,
	SiteMapCacheFolder = 2
}
