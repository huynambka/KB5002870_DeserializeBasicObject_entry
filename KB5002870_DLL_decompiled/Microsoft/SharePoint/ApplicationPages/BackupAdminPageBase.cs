using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.ApplicationPages;

public class BackupAdminPageBase : OperationsPage
{
	public const string g_QueryStringGuid = "guid";

	public const string g_QueryStringDir = "dir";

	private bool m_ShowAdminServerStatus = true;

	private SPBackupRestoreJobDefinition backupRestoreJobDef;

	private SPJobHistory m_JobHistory;

	protected bool IsAdminServiceRunning => SPAdvApi32.IsServiceRunning(SPConstants.AdminServiceName);

	protected bool IsBoxAdmin => SPFarm.CurrentUserIsBoxAdministrator();

	protected bool IsTimerServiceRunning => SPAdvApi32.IsServiceRunning(SPConstants.TimerServiceName);

	protected bool ShowAdminServerStatus
	{
		get
		{
			return m_ShowAdminServerStatus;
		}
		set
		{
			m_ShowAdminServerStatus = value;
		}
	}

	internal SPBackupRestoreJobDefinition BackupRestoreJobDef
	{
		get
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			if ((SPPersistedObject)(object)backupRestoreJobDef == (SPPersistedObject)null)
			{
				backupRestoreJobDef = (SPBackupRestoreJobDefinition)SPFarm.Local.GetObject("Backup/Restore", ((SPPersistedObject)SPFarm.Local.TimerService).Id, typeof(SPBackupRestoreJobDefinition));
			}
			return backupRestoreJobDef;
		}
	}

	protected bool IsBackupStatusPage
	{
		get
		{
			if (!(this is BackupStatusPage))
			{
				return this is SiteBackupExportStatus;
			}
			return true;
		}
	}

	protected bool HasBackupJobDef => (SPPersistedObject)(object)BackupRestoreJobDef != (SPPersistedObject)null;

	protected bool IsBackupJobRunning
	{
		get
		{
			if (HasBackupJobDef)
			{
				return BackupRestoreJobDef.IsRunning;
			}
			return false;
		}
	}

	protected SPRunningJobStatus BackupJobStatus
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (!HasBackupJobDef)
			{
				if (JobHistory != null)
				{
					return JobHistory.Status;
				}
				return (SPRunningJobStatus)1;
			}
			return BackupRestoreJobDef.Status;
		}
	}

	protected string BackupJobFailureMessage
	{
		get
		{
			if (!HasBackupJobDef && JobHistory != null && !IsBackupJobRunning)
			{
				return JobHistory.ErrorMessage;
			}
			return string.Empty;
		}
	}

	protected SPJobHistory JobHistory
	{
		get
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Expected O, but got Unknown
			if (m_JobHistory == null)
			{
				SPBackupRestoreConfigurationSettings val = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
				Guid previousFarmBackupJobId = val.PreviousFarmBackupJobId;
				using IEnumerator<SPJobHistory> enumerator = new SPJobHistoryEnumerator(SPFarm.Local, (HistoryScope)0, previousFarmBackupJobId, 1u);
				if (!enumerator.MoveNext())
				{
					return null;
				}
				m_JobHistory = enumerator.Current;
			}
			return m_JobHistory;
		}
	}

	protected static string LocalizeBackupMethod(SPBackupMethodType backupMethod)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		return (int)backupMethod switch
		{
			1 => SPResource.GetString("SPBackupMethodTypeFull", new object[0]), 
			2 => SPResource.GetString("SPBackupMethodTypeDifferential", new object[0]), 
			_ => SPResource.GetString("SPBackupMethodTypeNone", new object[0]), 
		};
	}

	protected static string LocalizeRestoreMethod(SPRestoreMethodType restoreMethod)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		return (int)restoreMethod switch
		{
			1 => SPResource.GetString("SPRestoreMethodTypeOverwrite", new object[0]), 
			2 => SPResource.GetString("SPRestoreMethodTypeNew", new object[0]), 
			_ => SPResource.GetString("SPRestoreMethodTypeNone", new object[0]), 
		};
	}

	protected static string LocalizeCurrentPhase(SPBackupRestorePhaseType currentPhase, int warningCount, int errorCount)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected I4, but got Unknown
		switch (currentPhase - -2)
		{
		case 0:
			return string.Empty;
		case 1:
			return SPResource.GetString("BackupRestorePhaseNotStarted", new object[0]);
		case 2:
			return SPResource.GetString("BackupRestorePhaseStarting", new object[0]);
		case 3:
			return SPResource.GetString("BackupRestorePhaseOnPrepareBackup", new object[0]);
		case 6:
			return SPResource.GetString("BackupRestorePhaseOnPreRestore", new object[0]);
		case 4:
			return SPResource.GetString("BackupRestorePhaseOnBackup", new object[0]);
		case 7:
			return SPResource.GetString("BackupRestorePhaseOnRestore", new object[0]);
		case 5:
			return SPResource.GetString("BackupRestorePhaseOnBackupComplete", new object[0]);
		case 8:
			return SPResource.GetString("BackupRestorePhaseOnPostRestore", new object[0]);
		case 9:
			if (warningCount > 0 && errorCount > 0)
			{
				return SPResource.GetString("BackupRestorePhaseDoneWithErrorsAndWarnings", new object[0]);
			}
			if (warningCount > 0)
			{
				return SPResource.GetString("BackupRestorePhaseDoneWithWarnings", new object[0]);
			}
			if (errorCount > 0)
			{
				return SPResource.GetString("BackupRestorePhaseDoneWithErrors", new object[0]);
			}
			return SPResource.GetString("BackupRestorePhaseDone", new object[0]);
		case 11:
			return SPResource.GetString("BackupRestorePhaseError", new object[0]);
		case 10:
			return SPResource.GetString("BackupRestorePhaseAbort", new object[0]);
		default:
			return SPResource.GetString("BackupRestorePhaseUnknown", new object[0]);
		}
	}

	protected static void ValidateBackupPath(string dir, InputFormCustomValidator val, ServerValidateEventArgs e)
	{
		if (string.IsNullOrEmpty(dir))
		{
			e.IsValid = false;
			((BaseValidator)(object)val).ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("BackupDirEmpty", new object[0]));
			return;
		}
		e.IsValid = IsValidDirectory(dir);
		if (!e.IsValid)
		{
			if (((Control)(object)val).Page is SiteBackupExportPageBase)
			{
				((BaseValidator)(object)val).ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("ExportDirNotFound", new object[1] { dir }));
				return;
			}
			((BaseValidator)(object)val).ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("BackupDirNotFound", new object[3]
			{
				dir,
				Environment.UserDomainName,
				Environment.UserName
			}));
			return;
		}
		try
		{
			SecurityContext val2 = SecurityContext.RevertToSelf();
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(dir);
				directoryInfo.GetFiles();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			e.IsValid = false;
			((BaseValidator)(object)val).ErrorMessage = ex.Message;
		}
	}

	protected static void ValidateDifferentialBackup(string dir, BaseValidator val, ServerValidateEventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		bool flag = false;
		SPBackupRestoreHistory val2 = SPBackupRestoreHistoryCollection.Get(dir);
		SPBackupRestoreHistoryList history = val2.History;
		if (history != null)
		{
			for (int i = 0; i < history.Count; i++)
			{
				if (flag)
				{
					break;
				}
				SPBackupRestoreHistoryObject val3 = history[i];
				if (val3.IsBackup && (int)val3.BackupMethod == 1)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			e.IsValid = false;
			val.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("FullBackupNotFound", new object[0]));
		}
	}

	protected static bool IsValidDirectory(string dir)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(dir))
		{
			try
			{
				SecurityContext val = SecurityContext.RevertToSelf();
				try
				{
					bool flag = dir.Length == 2 && dir.EndsWith(":", StringComparison.CurrentCulture);
					result = Directory.Exists(dir) && !flag;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch
			{
			}
		}
		return result;
	}

	protected static bool DirectoryIsLogicalDrive(string dir)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(dir))
		{
			throw new SPException(SPResource.GetString("BackupDirEmpty", new object[0]));
		}
		if (dir.Length == 2 && dir.EndsWith(":", StringComparison.CurrentCulture))
		{
			return true;
		}
		if (dir.Length == 3 && dir.EndsWith(":\\", StringComparison.CurrentCulture))
		{
			return true;
		}
		return false;
	}
}
