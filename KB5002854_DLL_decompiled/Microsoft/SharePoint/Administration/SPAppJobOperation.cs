namespace Microsoft.SharePoint.Administration;

public enum SPAppJobOperation
{
	InvalidOperation,
	Install,
	Uninstall,
	Upgrade,
	Disable,
	Restore,
	SecretRoll,
	Recycle,
	RestoreFromRecycleBin
}
