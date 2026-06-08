using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRestoreSettings : SPBackupRestoreSettings
{
	[Persisted]
	private bool m_RestoreEntireFarm;

	private bool m_RestoreConfigurationDatabaseOnly;

	[Persisted]
	private SPRestoreMethodType m_RestoreMethod;

	[Persisted]
	private Guid m_BackupId = Guid.Empty;

	[Persisted]
	private int m_RestoreThreads = 3;

	[Persisted]
	private string m_FarmAdminLoginName;

	[Persisted]
	private SecureString m_FarmAdminPassword;

	[Persisted]
	private SecureString m_MasterPassphrase;

	[Persisted]
	private bool m_PreserveChangeLog;

	public SPRestoreMethodType RestoreMethod
	{
		get
		{
			return m_RestoreMethod;
		}
		set
		{
			m_RestoreMethod = value;
		}
	}

	public int RestoreThreads
	{
		get
		{
			return m_RestoreThreads;
		}
		set
		{
			if (value < 1 || value > 10)
			{
				throw new ArgumentException();
			}
			m_RestoreThreads = value;
		}
	}

	public Guid BackupId
	{
		get
		{
			return m_BackupId;
		}
		set
		{
			m_BackupId = value;
		}
	}

	public bool PreserveContentDatabaseChangeLog
	{
		get
		{
			return m_PreserveChangeLog;
		}
		set
		{
			m_PreserveChangeLog = value;
		}
	}

	internal bool RestoreConfigurationDatabaseOnly
	{
		get
		{
			return m_RestoreConfigurationDatabaseOnly;
		}
		set
		{
			m_RestoreConfigurationDatabaseOnly = value;
		}
	}

	internal bool RestoreEntireFarm
	{
		get
		{
			return m_RestoreEntireFarm;
		}
		set
		{
			m_RestoreEntireFarm = value;
		}
	}

	public string FarmAdminLoginName
	{
		get
		{
			if (string.IsNullOrEmpty(m_FarmAdminLoginName))
			{
				return null;
			}
			return m_FarmAdminLoginName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_FarmAdminLoginName = null;
			}
			else
			{
				m_FarmAdminLoginName = value;
			}
		}
	}

	public SecureString FarmAdminPassword
	{
		get
		{
			return m_FarmAdminPassword;
		}
		set
		{
			m_FarmAdminPassword = value;
		}
	}

	internal SecureString MasterPassphrase
	{
		get
		{
			return m_MasterPassphrase;
		}
		set
		{
			m_MasterPassphrase = value;
		}
	}

	public SPRestoreSettings()
	{
		SPBackupRestoreConfigurationSettings sPBackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
		if (sPBackupRestoreConfigurationSettings == null)
		{
			RestoreThreads = 1;
		}
		else
		{
			RestoreThreads = sPBackupRestoreConfigurationSettings.RestoreThreads;
		}
	}

	internal bool SetRestoreMethod(string restoreMethod)
	{
		bool result = true;
		try
		{
			m_RestoreMethod = SPBackupRestoreSettings.GetRestoreMethod(restoreMethod);
		}
		catch (ArgumentException)
		{
			m_RestoreMethod = SPRestoreMethodType.None;
			result = false;
		}
		return result;
	}

	internal override void LogSettings(SPBackupRestore br)
	{
		StringBuilder stringBuilder = new StringBuilder();
		base.LogSettings(br);
		stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[3]
		{
			SPResource.GetString("BackupStatusRestoreMethod"),
			m_RestoreMethod,
			Environment.NewLine
		}));
		if (!m_BackupId.Equals(Guid.Empty))
		{
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[3]
			{
				SPResource.GetString("BackupStatusBackupId"),
				m_BackupId,
				Environment.NewLine
			}));
		}
		if (RestoreEntireFarm)
		{
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}{1}", new object[2]
			{
				SPResource.GetString("RestoringEntireFarm"),
				Environment.NewLine
			}));
		}
		if (FarmAdminLoginName != null)
		{
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[3]
			{
				SPResource.GetString("FarmAccountLoginName"),
				FarmAdminLoginName,
				Environment.NewLine
			}));
		}
		stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[3]
		{
			SPResource.GetString("RestoreThreadCount"),
			m_RestoreThreads,
			Environment.NewLine
		}));
		stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[3]
		{
			SPResource.GetString("PreserveContentDatabaseChangeLog"),
			PreserveContentDatabaseChangeLog,
			Environment.NewLine
		}));
		br.Log(SPBackupRestoreLogSeverity.None, stringBuilder.ToString());
	}
}
