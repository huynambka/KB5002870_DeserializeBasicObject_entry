using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(IsBeta = true)]
internal enum SPChangeActivityType
{
	NoActivity,
	Hashtag,
	Spotlight,
	Comment
}
