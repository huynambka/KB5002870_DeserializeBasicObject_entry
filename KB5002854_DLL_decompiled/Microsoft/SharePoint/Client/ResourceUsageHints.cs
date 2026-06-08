using System;

namespace Microsoft.SharePoint.Client;

[Flags]
public enum ResourceUsageHints
{
	None = 0,
	LongOperation = 1
}
