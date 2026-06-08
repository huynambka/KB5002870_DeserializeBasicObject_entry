namespace Microsoft.SharePoint.Client;

public enum AppInstanceStatus
{
	InvalidStatus = 0,
	Installing = 1,
	Canceling = 7,
	Uninstalling = 4,
	Installed = 5,
	Upgrading = 8,
	Initialized = 9,
	UpgradeCanceling = 10,
	Disabling = 11,
	Disabled = 12,
	SecretRolling = 13,
	Recycling = 14,
	Recycled = 15,
	Restoring = 16,
	RestoreCanceling = 17
}
