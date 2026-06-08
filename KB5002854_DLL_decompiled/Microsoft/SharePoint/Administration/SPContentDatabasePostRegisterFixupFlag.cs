using System;

namespace Microsoft.SharePoint.Administration;

[Flags]
internal enum SPContentDatabasePostRegisterFixupFlag
{
	None = 0,
	ContentDatabaseObjectGeneralUpdate = 1,
	ProjectWebInstanceObjectGeneralUpdate = 2,
	RemoteBlobStorageSettingsUpdate = 4,
	DatabaseExtensionsPromote = 8
}
