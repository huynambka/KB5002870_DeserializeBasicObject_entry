namespace Microsoft.SharePoint.Client;

public enum AppStatus
{
	InvalidStatus,
	Installing,
	Canceling,
	Uninstalling,
	Installed,
	Upgrading,
	Initialized,
	UpgradeCanceling,
	Disabling,
	Disabled,
	SecretRolling,
	Recycling,
	Recycled,
	Restoring,
	RestoreCanceling
}
