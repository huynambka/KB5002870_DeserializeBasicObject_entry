using System;

namespace Microsoft.SharePoint.FileSync;

[Flags]
internal enum ResyncSupportFlags
{
	None = 0,
	NonDeterministic = 1,
	Deterministic = 2
}
