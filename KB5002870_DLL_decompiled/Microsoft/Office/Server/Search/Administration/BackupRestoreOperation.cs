namespace Microsoft.Office.Server.Search.Administration;

internal enum BackupRestoreOperation
{
	None,
	Pause,
	Resume,
	Backup,
	Restore,
	Unprovision,
	Provision,
	Dismount,
	Mount,
	FirstPhase,
	SecondPhase,
	UnprovisionComponents
}
