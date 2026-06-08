using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Search.Administration;

internal class TwoPhaseBackupHelper
{
	public static void StartFirstPhaseBackupChildren(SPBackupInformation args)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)args).Children)
		{
			SPBackupRestoreObject val = child;
			if (val.IBackupRestore is ITwoPhaseBackup twoPhaseBackup)
			{
				SPBackupRestoreInformation information = val.Information;
				SPBackupInformation args2 = (SPBackupInformation)(object)((information is SPBackupInformation) ? information : null);
				twoPhaseBackup.StartFirstPhaseBackup(args2);
			}
		}
	}

	public static void WaitFirstPhaseBackupCompleteChildren(SPBackupInformation args)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)args).Children)
		{
			SPBackupRestoreObject val = child;
			if (val.IBackupRestore is ITwoPhaseBackup twoPhaseBackup)
			{
				SPBackupRestoreInformation information = val.Information;
				SPBackupInformation args2 = (SPBackupInformation)(object)((information is SPBackupInformation) ? information : null);
				twoPhaseBackup.WaitFirstPhaseBackupComplete(args2);
			}
		}
	}

	public static void StartSecondPhaseBackupChildren(SPBackupInformation args)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)args).Children)
		{
			SPBackupRestoreObject val = child;
			if (val.IBackupRestore is ITwoPhaseBackup twoPhaseBackup)
			{
				SPBackupRestoreInformation information = val.Information;
				SPBackupInformation args2 = (SPBackupInformation)(object)((information is SPBackupInformation) ? information : null);
				twoPhaseBackup.StartSecondPhaseBackup(args2);
			}
		}
	}

	public static void WaitSecondPhaseBackupCompleteChildren(SPBackupInformation args)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)args).Children)
		{
			SPBackupRestoreObject val = child;
			if (val.IBackupRestore is ITwoPhaseBackup twoPhaseBackup)
			{
				SPBackupRestoreInformation information = val.Information;
				SPBackupInformation args2 = (SPBackupInformation)(object)((information is SPBackupInformation) ? information : null);
				twoPhaseBackup.WaitSecondPhaseBackupComplete(args2);
			}
		}
	}

	public static void AbortBackupChildren(SPBackupInformation args)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)args).Children)
		{
			SPBackupRestoreObject val = child;
			if (val.IBackupRestore is ITwoPhaseBackup twoPhaseBackup)
			{
				SPBackupRestoreInformation information = val.Information;
				SPBackupInformation args2 = (SPBackupInformation)(object)((information is SPBackupInformation) ? information : null);
				try
				{
					twoPhaseBackup.AbortBackup(args2);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1718051637u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while aborting backup {0}", ex.ToString());
				}
			}
		}
	}
}
