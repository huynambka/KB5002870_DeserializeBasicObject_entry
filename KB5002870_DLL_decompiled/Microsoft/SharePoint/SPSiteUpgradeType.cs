using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UpgradeType")]
[SubsetCallableType]
public enum SPSiteUpgradeType
{
	BuildUpgrade,
	VersionUpgrade
}
