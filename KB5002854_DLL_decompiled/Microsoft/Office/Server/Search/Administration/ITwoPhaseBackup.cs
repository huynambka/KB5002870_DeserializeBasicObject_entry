using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Search.Administration;

internal interface ITwoPhaseBackup
{
	void StartFirstPhaseBackup(SPBackupInformation args);

	void WaitFirstPhaseBackupComplete(SPBackupInformation args);

	void StartSecondPhaseBackup(SPBackupInformation args);

	void WaitSecondPhaseBackupComplete(SPBackupInformation args);

	void AbortBackup(SPBackupInformation args);
}
