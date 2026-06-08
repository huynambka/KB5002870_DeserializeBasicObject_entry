using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBackupRestoreConsoleObject
{
	private SPBackupRestore m_BackupRestore;

	private SPBackupRestoreHistory m_History;

	private DateTime m_LastAccessed;

	private string m_ThreadErrorMessage;

	internal DateTime LastAccessed => m_LastAccessed;

	internal SPBackupRestore BackupRestore
	{
		get
		{
			UpdateTime();
			return m_BackupRestore;
		}
	}

	internal SPBackupRestoreHistory History
	{
		get
		{
			UpdateTime();
			return m_History;
		}
	}

	public bool BackupWasConfigurationOnly
	{
		get
		{
			if (m_BackupRestore is SPRestore sPRestore)
			{
				return sPRestore.BackupWasConfigurationOnly;
			}
			return false;
		}
	}

	public bool IsBackup => m_BackupRestore.IsBackup;

	public uint WarningCount => m_BackupRestore.WarningCount;

	public uint ErrorCount => m_BackupRestore.ErrorCount;

	public Guid Id => m_BackupRestore.Id;

	public string Location
	{
		get
		{
			if (m_BackupRestore.BackupDevice != null)
			{
				return m_BackupRestore.BackupDevice.Location;
			}
			return string.Empty;
		}
	}

	public SPBackupMethodType BackupMethod => m_BackupRestore.BackupMethod;

	public string LocalizedBackupMethod => m_BackupRestore.BackupMethod switch
	{
		SPBackupMethodType.Full => SPResource.GetString("SPBackupMethodTypeFull"), 
		SPBackupMethodType.Differential => SPResource.GetString("SPBackupMethodTypeDifferential"), 
		_ => SPResource.GetString("SPBackupMethodTypeNone"), 
	};

	public SPRestoreMethodType RestoreMethod => m_BackupRestore.RestoreMethod;

	public string RequestedBy => m_BackupRestore.RequestedBy;

	public SPBackupRestorePhaseType CurrentPhase
	{
		get
		{
			UpdateTime();
			return m_BackupRestore.CurrentProcess;
		}
	}

	public int NumberOfItemsCompleted
	{
		get
		{
			UpdateTime();
			return m_BackupRestore.NumberOfItemsCompleted;
		}
	}

	public int TotalItems
	{
		get
		{
			UpdateTime();
			return m_BackupRestore.TotalBackupRestoreItems;
		}
	}

	public DateTime StartTime
	{
		get
		{
			UpdateTime();
			return m_BackupRestore.StartTime;
		}
	}

	public DateTime FinishTime
	{
		get
		{
			UpdateTime();
			return m_BackupRestore.FinishTime;
		}
	}

	public string Name => m_BackupRestore.Name;

	public string TopComponent => m_BackupRestore.TopComponent;

	public string ParentTopComponent
	{
		get
		{
			UpdateTime();
			return m_BackupRestore.ParentTopComponent;
		}
	}

	public bool IsFailure
	{
		get
		{
			UpdateTime();
			return m_BackupRestore.IsFailure;
		}
	}

	public string FailureMessage
	{
		get
		{
			UpdateTime();
			return m_BackupRestore.FailureMessage;
		}
	}

	public bool HasThreadError => !string.IsNullOrEmpty(m_ThreadErrorMessage);

	public string ThreadErrorMessage
	{
		get
		{
			return m_ThreadErrorMessage;
		}
		internal set
		{
			m_ThreadErrorMessage = value;
		}
	}

	public SPBackupRestoreSettings Settings
	{
		get
		{
			UpdateTime();
			return m_BackupRestore.Settings;
		}
	}

	internal SPBackupRestoreConsoleObject(SPBackupRestore backupRestore, SPBackupRestoreHistory history)
	{
		m_BackupRestore = backupRestore;
		m_History = history;
		m_LastAccessed = DateTime.UtcNow;
		m_ThreadErrorMessage = string.Empty;
	}

	private void UpdateTime()
	{
		m_LastAccessed = DateTime.UtcNow;
	}
}
