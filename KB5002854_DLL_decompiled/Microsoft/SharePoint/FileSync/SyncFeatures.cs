using System;

namespace Microsoft.SharePoint.FileSync;

[Flags]
internal enum SyncFeatures
{
	None = 0,
	SharingLevelOld = 1,
	SpecialFolders = 2,
	ParsableFileEnumeration = 4,
	SharingLevel = 8,
	EncodeUrls = 0x10
}
