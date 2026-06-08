using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Flags]
[Obsolete]
internal enum DatabaseOptions
{
	Default = 0,
	ArithAbort = 1,
	LogTruncation = 2
}
