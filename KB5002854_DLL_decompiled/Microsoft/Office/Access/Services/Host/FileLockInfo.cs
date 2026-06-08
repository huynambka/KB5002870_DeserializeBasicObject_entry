using System;

namespace Microsoft.Office.Access.Services.Host;

[Flags]
internal enum FileLockInfo
{
	None = 0,
	Exclusive = 1
}
