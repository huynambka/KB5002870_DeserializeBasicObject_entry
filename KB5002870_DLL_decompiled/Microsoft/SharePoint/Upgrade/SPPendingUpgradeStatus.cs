namespace Microsoft.SharePoint.Upgrade;

public enum SPPendingUpgradeStatus
{
	Unknown = -1,
	OK,
	NeedsUpgradeBackwardsCompatible,
	NeedsUpgrade,
	CannotUpgrade
}
