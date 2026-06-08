using System;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

[Flags]
internal enum LOCKTYPE
{
	NONE = 0,
	WRITE = 1,
	EXCLUSIVE = 2,
	ONLYONCE = 4
}
