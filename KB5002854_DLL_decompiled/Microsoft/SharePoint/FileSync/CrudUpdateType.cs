using System;

namespace Microsoft.SharePoint.FileSync;

[Flags]
internal enum CrudUpdateType
{
	None = 0,
	UpdateMove = 1,
	UpdateRename = 2,
	UpdateBitsCommit = 4,
	UpdateLastModifiedTime = 8
}
