using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[Flags]
[SubsetCallableType]
internal enum SPFeatureFlags
{
	None = 0,
	SiteDeployedSolution = 1,
	WebDeployedSolution = 2
}
