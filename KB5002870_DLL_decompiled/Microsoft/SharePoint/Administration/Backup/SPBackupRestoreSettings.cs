using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPBackupRestoreSettings : SPAutoSerializingObject
{
	[Persisted]
	private bool m_IsVerbose;

	[Persisted]
	private SPBackupMethodType m_BackupMethod;

	[Persisted]
	private string m_IndividualItem;

	[Persisted]
	private string m_BackupDevice;

	[Persisted]
	private Version m_BuildVersion;

	[Persisted]
	private string m_CurrentCulture;

	[Persisted]
	private string m_CurrentUICulture;

	[Persisted]
	private int m_iUpdateProgress;

	private SPPercentage m_UpdateProgress;

	[Persisted]
	private ushort m_CurrentDirectoryNumber;

	[Persisted]
	private bool m_ConfigurationOnly;

	public bool IsBackup => this is SPBackupSettings;

	public bool IsVerbose
	{
		get
		{
			return m_IsVerbose;
		}
		set
		{
			m_IsVerbose = value;
		}
	}

	public string BackupDevice
	{
		get
		{
			return m_BackupDevice;
		}
		set
		{
			m_BackupDevice = value;
		}
	}

	internal ushort CurrentDirectoryNumber
	{
		get
		{
			return m_CurrentDirectoryNumber;
		}
		set
		{
			m_CurrentDirectoryNumber = value;
		}
	}

	public string IndividualItem
	{
		get
		{
			return m_IndividualItem;
		}
		set
		{
			if (value == null)
			{
				m_IndividualItem = string.Empty;
			}
			else
			{
				m_IndividualItem = value;
			}
		}
	}

	public SPBackupMethodType BackupMethod
	{
		get
		{
			if (ConfigurationOnly)
			{
				return SPBackupMethodType.Full;
			}
			return m_BackupMethod;
		}
		set
		{
			m_BackupMethod = value;
		}
	}

	public bool ConfigurationOnly
	{
		get
		{
			return m_ConfigurationOnly;
		}
		set
		{
			m_ConfigurationOnly = value;
		}
	}

	internal Version BuildVersion
	{
		get
		{
			return m_BuildVersion;
		}
		set
		{
			m_BuildVersion = value;
		}
	}

	internal CultureInfo CurrentCulture
	{
		get
		{
			return new CultureInfo(m_CurrentCulture, useUserOverride: false);
		}
		set
		{
			if (value != null)
			{
				m_CurrentCulture = value.ToString();
			}
		}
	}

	internal CultureInfo CurrentUICulture
	{
		get
		{
			return new CultureInfo(m_CurrentUICulture, useUserOverride: false);
		}
		set
		{
			if (value != null)
			{
				m_CurrentUICulture = value.ToString();
			}
		}
	}

	public int UpdateProgress
	{
		get
		{
			return m_UpdateProgress.Value;
		}
		set
		{
			if (value == 0)
			{
				throw new SPException(SPResource.GetString("InvalidPercentage"));
			}
			m_iUpdateProgress = value;
			m_UpdateProgress.Value = value;
		}
	}

	internal SPBackupRestoreSettings()
	{
		m_BackupMethod = SPBackupMethodType.None;
		m_IndividualItem = string.Empty;
		m_iUpdateProgress = 5;
		m_UpdateProgress = new SPPercentage(m_iUpdateProgress);
		m_CurrentCulture = CultureInfo.CurrentCulture.ToString();
		m_CurrentUICulture = CultureInfo.CurrentUICulture.ToString();
	}

	internal bool SetBackupMethod(string backupMethod)
	{
		bool result = true;
		try
		{
			m_BackupMethod = GetBackupMethod(backupMethod);
		}
		catch (ArgumentException)
		{
			m_BackupMethod = SPBackupMethodType.None;
			result = false;
		}
		return result;
	}

	public virtual void Validate()
	{
		if (!IsBackup && !(this is SPRestoreSettings))
		{
			throw new SPException("This should be a SPRestoreSettings");
		}
	}

	internal virtual void LogSettings(SPBackupRestore br)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
		{
			SPResource.GetString("BackupRestoreSettings"),
			Environment.NewLine
		}));
		stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}{1}", new object[2]
		{
			IsBackup ? SPResource.GetString("Backup") : SPResource.GetString("Restore"),
			Environment.NewLine
		}));
		stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[3]
		{
			SPResource.GetString("BackupStatusBackupMethod"),
			m_BackupMethod,
			Environment.NewLine
		}));
		stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[3]
		{
			SPResource.GetString("BackupStatusTopComponent"),
			m_IndividualItem,
			Environment.NewLine
		}));
		stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[3]
		{
			SPResource.GetString("BackupStatusDirectory"),
			m_BackupDevice,
			Environment.NewLine
		}));
		stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[3]
		{
			SPResource.GetString("BackupConfigurationOnly"),
			m_ConfigurationOnly,
			Environment.NewLine
		}));
		stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}", new object[2]
		{
			SPResource.GetString("BackupUpdateProgress"),
			m_UpdateProgress
		}));
		br.Log(SPBackupRestoreLogSeverity.None, stringBuilder.ToString());
	}

	internal static SPBackupMethodType GetBackupMethod(string backupMethod)
	{
		return (SPBackupMethodType)Enum.Parse(typeof(SPBackupMethodType), backupMethod, ignoreCase: true);
	}

	internal static SPRestoreMethodType GetRestoreMethod(string restoreMethod)
	{
		return (SPRestoreMethodType)Enum.Parse(typeof(SPRestoreMethodType), restoreMethod, ignoreCase: true);
	}

	public static SPBackupSettings GetBackupSettings(string directory, string backupMethod)
	{
		SPBackupSettings sPBackupSettings = new SPBackupSettings(SPFarm.Local);
		if (!sPBackupSettings.SetBackupMethod(backupMethod))
		{
			throw new ArgumentException(SPResource.GetString("InvalidBackupMethod"));
		}
		sPBackupSettings.BackupDevice = directory;
		return sPBackupSettings;
	}

	public static SPRestoreSettings GetRestoreSettings(string directory, string restoreMethod)
	{
		SPRestoreSettings sPRestoreSettings = new SPRestoreSettings();
		if (!sPRestoreSettings.SetRestoreMethod(restoreMethod))
		{
			throw new ArgumentException(SPResource.GetString("InvalidRestoreMethod"));
		}
		sPRestoreSettings.BackupDevice = directory;
		return sPRestoreSettings;
	}
}
