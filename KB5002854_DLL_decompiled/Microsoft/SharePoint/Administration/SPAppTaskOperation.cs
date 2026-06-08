namespace Microsoft.SharePoint.Administration;

internal enum SPAppTaskOperation
{
	InvalidOperation,
	Deploy,
	Swap,
	CopyAndUpgrade,
	ReadOnly,
	DeprovisionOriginal,
	Restore,
	CreateBackup,
	RestoreFromBackupAndUpgradeAndRemove,
	UpgradeOriginal,
	SecretRoll,
	SecretRollOverwrite,
	RestoreFromRecycleBin
}
