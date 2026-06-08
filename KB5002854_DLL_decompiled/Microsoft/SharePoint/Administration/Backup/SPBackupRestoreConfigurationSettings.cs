using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[Guid("2A3FB569-7520-4651-8FC4-E9F4F5887688")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBackupRestoreConfigurationSettings : SPPersistedObject
{
	private delegate object GetObjectDelegated();

	[Persisted]
	private string m_PreviousBackupLocation;

	[Persisted]
	private string m_CurrentBackupLocation;

	[Persisted]
	private bool m_IsBackup = true;

	[Persisted]
	private string m_CurrentBackupXml;

	[Persisted]
	private bool m_CurrentlyRunning;

	[Persisted]
	private int m_BackupThreads = 3;

	[Persisted]
	private int m_RestoreThreads = 3;

	[Persisted]
	private Guid m_PreviousSiteCollectionBackupJobId;

	[Persisted]
	private Guid m_PreviousFarmBackupJobId;

	[Persisted]
	private Guid m_PreviousExportJobId;

	private bool m_Instantiated;

	private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	public bool IsCurrentlyRunning
	{
		get
		{
			return m_CurrentlyRunning;
		}
		internal set
		{
			m_CurrentlyRunning = value;
		}
	}

	public string CurrentBackupLocation
	{
		get
		{
			return m_CurrentBackupLocation;
		}
		internal set
		{
			m_CurrentBackupLocation = value;
		}
	}

	public bool CurrentIsBackup
	{
		get
		{
			return m_IsBackup;
		}
		internal set
		{
			m_IsBackup = value;
		}
	}

	public int BackupThreads
	{
		get
		{
			return m_BackupThreads;
		}
		set
		{
			if (value < 1 || value > 10)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (m_BackupThreads != value)
			{
				Details["BackupThreads"] = Convert.ToString(value);
				m_BackupThreads = value;
			}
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
				throw new ArgumentOutOfRangeException();
			}
			if (m_RestoreThreads != value)
			{
				Details["RestoreThreads"] = Convert.ToString(value);
				m_RestoreThreads = value;
			}
		}
	}

	private Dictionary<string, string> Details => m_Details.Value;

	public string CurrentBackupXml
	{
		get
		{
			return m_CurrentBackupXml;
		}
		internal set
		{
			m_CurrentBackupXml = value;
		}
	}

	public string PreviousBackupLocation
	{
		get
		{
			return m_PreviousBackupLocation;
		}
		internal set
		{
			if (!string.IsNullOrEmpty(value) && m_PreviousBackupLocation != value)
			{
				Details["BackupLocation"] = value;
				m_PreviousBackupLocation = value;
			}
		}
	}

	internal Guid PreviousSiteCollectionBackupJobId
	{
		get
		{
			return m_PreviousSiteCollectionBackupJobId;
		}
		set
		{
			m_PreviousSiteCollectionBackupJobId = value;
		}
	}

	internal Guid PreviousFarmBackupJobId
	{
		get
		{
			return m_PreviousFarmBackupJobId;
		}
		set
		{
			m_PreviousFarmBackupJobId = value;
		}
	}

	internal Guid PreviousExportJobId
	{
		get
		{
			return m_PreviousExportJobId;
		}
		set
		{
			m_PreviousExportJobId = value;
		}
	}

	public SPBackupRestoreConfigurationSettings()
	{
	}

	private SPBackupRestoreConfigurationSettings(SPFarm farm)
		: base(string.Empty, farm)
	{
		m_PreviousBackupLocation = string.Empty;
		m_Instantiated = true;
	}

	public static SPBackupRestoreConfigurationSettings CreateSettings(SPFarm farm)
	{
		if (farm == null)
		{
			return null;
		}
		SPBackupRestoreConsole.ValidateUser();
		SPPersistedObject sPPersistedObject = (SPPersistedObject)RunGetObjectRetries(() => farm.GetObject(string.Empty, farm.Id, typeof(SPBackupRestoreConfigurationSettings)));
		if (sPPersistedObject == null)
		{
			SPConfigurationDatabase.Local.InvalidateNameCache(new SPBackupRestoreConfigurationSettings(farm));
			sPPersistedObject = (SPPersistedObject)RunGetObjectRetries(() => farm.GetObject(string.Empty, farm.Id, typeof(SPBackupRestoreConfigurationSettings)));
		}
		if (sPPersistedObject == null)
		{
			sPPersistedObject = new SPBackupRestoreConfigurationSettings(farm);
		}
		return (SPBackupRestoreConfigurationSettings)sPPersistedObject;
	}

	private static object RunGetObjectRetries(GetObjectDelegated getObjectDelegate)
	{
		object result = null;
		int num = 10;
		int num2 = 1;
		bool flag = true;
		do
		{
			try
			{
				result = getObjectDelegate();
			}
			catch (Exception ex)
			{
				if (flag)
				{
					int delay = SPProvisioningAssistant.GetDelay(num2);
					ULS.SendTraceTag(1731488098u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "The object could not be retrieved. Trying again in {0} milliseconds in case this is just a temporary failure " + ex.StackTrace, delay);
					Thread.Sleep(delay);
					num2++;
					flag = num2 <= num;
					continue;
				}
				throw;
			}
			break;
		}
		while (flag);
		return result;
	}

	public void ClearPreviousBackupLocation()
	{
		m_PreviousBackupLocation = string.Empty;
	}

	protected override void OnDeserialization()
	{
		m_Instantiated = true;
		base.OnDeserialization();
	}

	public override void Update()
	{
		if (!m_Instantiated)
		{
			throw new SPException(SPResource.GetString("SPBackupRestoreConfigurationSettingsNotInstantiated"));
		}
		base.Update();
		if (Details.Count != 0)
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.BackupRestore.Settings.Update", "BackupRestore Settings", Details);
		}
	}
}
