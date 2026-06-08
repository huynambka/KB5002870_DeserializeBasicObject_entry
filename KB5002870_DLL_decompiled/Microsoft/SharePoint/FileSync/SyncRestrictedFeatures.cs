using System;

namespace Microsoft.SharePoint.FileSync;

[Flags]
internal enum SyncRestrictedFeatures
{
	None = 0,
	ForceCheckOut = 1,
	RequiredColumn = 2,
	ContentApproval = 4,
	Irm = 8,
	ExcludeFromOfflineClient = 0x10,
	DraftItemSecurity = 0x20,
	ItemLevelPermissions = 0x40,
	Permissions = 0x80,
	All = -1
}
