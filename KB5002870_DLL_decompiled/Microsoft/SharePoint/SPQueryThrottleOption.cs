using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPQueryThrottleOption
{
	Default,
	Override,
	Strict
}
