using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPFeatureScope
{
	ScopeInvalid = -1,
	Farm,
	WebApplication,
	Site,
	Web
}
