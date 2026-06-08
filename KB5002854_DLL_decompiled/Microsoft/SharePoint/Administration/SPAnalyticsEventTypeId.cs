using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "EventTypeId", ManagedClientNamespace = "Microsoft.SharePoint.Client.Analytics", ScriptClientNamespace = "SP.Analytics")]
public enum SPAnalyticsEventTypeId
{
	None = 0,
	First = 1,
	View = 1,
	RecommendationView = 2,
	RecommendationClick = 3,
	Last = 3
}
