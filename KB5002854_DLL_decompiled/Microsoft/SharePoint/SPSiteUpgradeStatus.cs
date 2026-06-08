using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UpgradeStatus")]
public enum SPSiteUpgradeStatus
{
	None,
	InProgress,
	Failed,
	Completed
}
