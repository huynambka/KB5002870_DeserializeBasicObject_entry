using System;

namespace Microsoft.SharePoint.FileSync;

[Flags]
internal enum SyncRestrictedFeatureCheckType
{
	None = 0,
	RealTime = 1,
	NonRealTime = 2,
	All = -1
}
