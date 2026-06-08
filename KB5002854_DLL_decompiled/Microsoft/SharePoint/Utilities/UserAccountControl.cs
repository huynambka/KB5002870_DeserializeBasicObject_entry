using System;

namespace Microsoft.SharePoint.Utilities;

[Flags]
internal enum UserAccountControl
{
	None = 0,
	Script = 1,
	AccountDisable = 2,
	HomeDirRequired = 4,
	LockOut = 8
}
