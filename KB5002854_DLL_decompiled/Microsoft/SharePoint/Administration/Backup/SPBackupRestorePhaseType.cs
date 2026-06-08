namespace Microsoft.SharePoint.Administration.Backup;

public enum SPBackupRestorePhaseType
{
	NotSelected = -2,
	NotStarted,
	Starting,
	OnPrepareBackup,
	OnBackup,
	OnBackupComplete,
	OnPreRestore,
	OnRestore,
	OnPostRestore,
	Done,
	Abort,
	Error
}
