using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration.Backup;

[Guid("A1415D38-3CEB-4FA3-B89F-AFE7F80A41A8")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPBackupRestoreJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private SPBackupRestoreSettings m_Settings;

	[Persisted]
	private string m_RequestedBy;

	[Persisted]
	private SPRunningJobStatus m_status = SPRunningJobStatus.Initialized;

	[Persisted]
	private bool m_bIsRunning;

	[Persisted]
	private string m_FailureMessage;

	[Persisted]
	private Dictionary<Guid, SPRestoreRenameObject> m_RestoreRenameList = new Dictionary<Guid, SPRestoreRenameObject>();

	[ThreadStatic]
	private static bool s_isRunningOnCurrentThread;

	public override string DisplayName => SPResource.GetString("BackupRestoreTimerJobName");

	public new SPRunningJobStatus Status => m_status;

	public bool IsRunning => m_bIsRunning;

	public SPBackupRestoreSettings BackupRestoreSettings => m_Settings;

	public SPRestoreRenameObject this[Guid id] => m_RestoreRenameList[id];

	public string FailureMessage => m_FailureMessage;

	public override string Description => SPResource.GetString("BackupRestoreJobDefinitionDesctiption");

	internal static bool IsRunningOnCurrentThread => s_isRunningOnCurrentThread;

	public SPBackupRestoreJobDefinition()
	{
	}

	public SPBackupRestoreJobDefinition(SPBackupRestoreSettings settings)
		: base("Backup/Restore", SPFarm.Local.TimerService, null, SPJobLockType.Job)
	{
		if (!SPAdvApi32.IsServiceRunning(SPConstants.AdminServiceName))
		{
			throw new SPException(SPResource.GetString("AdminServiceNotStarted"));
		}
		m_RequestedBy = SPBackupRestore.GetRequestedBy();
		m_Settings = settings;
	}

	public override void Execute(Guid targetInstanceId)
	{
		try
		{
			try
			{
				s_isRunningOnCurrentThread = true;
				ExecuteInternal();
			}
			finally
			{
				s_isRunningOnCurrentThread = false;
			}
		}
		catch
		{
			s_isRunningOnCurrentThread = false;
			throw;
		}
	}

	private void ExecuteInternal()
	{
		m_FailureMessage = null;
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		if (Thread.CurrentThread.CurrentCulture.DisplayName != BackupRestoreSettings.CurrentCulture.DisplayName)
		{
			Thread.CurrentThread.CurrentCulture = BackupRestoreSettings.CurrentCulture;
		}
		if (Thread.CurrentThread.CurrentUICulture.DisplayName != BackupRestoreSettings.CurrentUICulture.DisplayName)
		{
			Thread.CurrentThread.CurrentUICulture = BackupRestoreSettings.CurrentUICulture;
		}
		try
		{
			if (BackupRestoreSettings is SPRestoreSettings && (IsRunning || Status == SPRunningJobStatus.Failed || !string.IsNullOrEmpty(FailureMessage)))
			{
				throw new SPException(SPResource.GetString("RestoreTimerJobRestarted"));
			}
			Run();
		}
		catch
		{
			SPBackupRestoreConsole.Abort();
			throw;
		}
		finally
		{
			UpdateJobIds();
			Thread.CurrentThread.CurrentCulture = currentCulture;
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
		}
	}

	public bool ContainsRenameObject(Guid backupId)
	{
		return m_RestoreRenameList.ContainsKey(backupId);
	}

	public void AddRestoreRenameObject(Guid backupId, SPRestoreRenameObject renameObject)
	{
		m_RestoreRenameList.Add(backupId, renameObject);
	}

	public override void Update()
	{
		foreach (SPRestoreRenameObject value in m_RestoreRenameList.Values)
		{
			value.updatePassword();
		}
		base.Update();
	}

	private void UpdateJobIds()
	{
		SPBackupRestoreConfigurationSettings sPBackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
		try
		{
			sPBackupRestoreConfigurationSettings.PreviousFarmBackupJobId = base.Id;
			sPBackupRestoreConfigurationSettings.Update();
		}
		catch (Exception)
		{
		}
	}

	private void RestoreRename(Guid guid, SPBackupRestoreObject node)
	{
		SPBackupRestoreObjectCollection restoreRenameList = SPBackupRestoreConsole.GetRestoreRenameList(guid, node);
		int num = 0;
		while (restoreRenameList != null && num < restoreRenameList.Count)
		{
			SPBackupRestoreObject sPBackupRestoreObject = restoreRenameList[num];
			if (m_RestoreRenameList.ContainsKey(sPBackupRestoreObject.Id))
			{
				SPRestoreRenameObject sPRestoreRenameObject = m_RestoreRenameList[sPBackupRestoreObject.Id];
				if (sPRestoreRenameObject.Dictionary != null)
				{
					IDictionaryEnumerator dictionaryEnumerator = sPRestoreRenameObject.Dictionary.GetEnumerator();
					while (dictionaryEnumerator.MoveNext())
					{
						sPBackupRestoreObject.Rename((string)dictionaryEnumerator.Key, (string)dictionaryEnumerator.Value);
					}
				}
			}
			num++;
		}
		SPBackupRestoreObjectCollection userNamePasswordList = SPBackupRestoreConsole.GetUserNamePasswordList(guid, node);
		int num2 = 0;
		while (userNamePasswordList != null && num2 < userNamePasswordList.Count)
		{
			SPBackupRestoreObject sPBackupRestoreObject2 = userNamePasswordList[num2];
			if (m_RestoreRenameList.ContainsKey(sPBackupRestoreObject2.Id))
			{
				SPRestoreRenameObject sPRestoreRenameObject2 = m_RestoreRenameList[sPBackupRestoreObject2.Id];
				sPBackupRestoreObject2.Information.SetUserNamePassword(sPRestoreRenameObject2.UserName, sPRestoreRenameObject2.Password);
			}
			num2++;
		}
	}

	private void Run()
	{
		Guid empty = Guid.Empty;
		try
		{
			empty = SPBackupRestoreConsole.CreateBackupRestore(m_Settings);
		}
		catch
		{
			SPBackupRestoreConsole.Abort();
			empty = SPBackupRestoreConsole.CreateBackupRestore(m_Settings);
		}
		SPBackupRestoreObjectCollection sPBackupRestoreObjectCollection = SPBackupRestoreConsole.FindItems(empty, m_Settings.IndividualItem);
		SPBackupRestoreObject sPBackupRestoreObject = null;
		if (sPBackupRestoreObjectCollection.Count == 0)
		{
			m_status = SPRunningJobStatus.Failed;
			Update();
			throw new SPException(SPResource.GetString("BackupItemNotFound", m_Settings.IndividualItem));
		}
		if (sPBackupRestoreObjectCollection.Count > 1)
		{
			m_status = SPRunningJobStatus.Failed;
			Update();
			throw new SPException(SPResource.GetString("BackupItemNotFound", m_Settings.IndividualItem));
		}
		if (sPBackupRestoreObjectCollection.Count == 1)
		{
			sPBackupRestoreObject = sPBackupRestoreObjectCollection[0];
		}
		if (!m_Settings.IsBackup)
		{
			RestoreRename(empty, sPBackupRestoreObject);
		}
		SPBackupRestoreConfigurationSettings sPBackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
		sPBackupRestoreConfigurationSettings.CurrentBackupXml = null;
		sPBackupRestoreConfigurationSettings.Update();
		m_bIsRunning = true;
		Update();
		if (SPBackupRestoreConsole.SetActive(empty))
		{
			SPBackupRestoreConsole.CurrentlyRunning.BackupRestore.RequestedBy = m_RequestedBy;
			if (SPBackupRestoreConsole.Run(empty, sPBackupRestoreObject))
			{
				m_status = SPRunningJobStatus.Succeeded;
				m_bIsRunning = false;
				Update();
				UpdateProgress(100);
				return;
			}
			m_status = SPRunningJobStatus.Failed;
			m_bIsRunning = false;
			Update();
			if (m_Settings.IsBackup)
			{
				throw new SPException(SPResource.GetString("BackupFailed"));
			}
			throw new SPException(SPResource.GetString("RestoreFailed"));
		}
		m_status = SPRunningJobStatus.Failed;
		m_bIsRunning = false;
		Update();
		throw new SPException(SPResource.GetString("BackupRestoreRunning"));
	}
}
