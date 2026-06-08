using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum SPAddWorkItemFlags
{
	None = 0,
	UniqueByItemGuid = 1,
	UniqueByUserId = 2
}
