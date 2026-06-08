using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType]
internal enum AppStatus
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
