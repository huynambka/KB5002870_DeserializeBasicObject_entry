using System;
using System.Reflection;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal abstract class SPUnattachedContentDatabaseJobDefinition : SPJobDefinition
{
	[Persisted]
	private string m_RequestedBy;

	[Persisted]
	private SPRunningJobStatus m_status = SPRunningJobStatus.Initialized;

	[Persisted]
	private bool m_IsRunning;

	[Persisted]
	private string m_FailureMessage;

	[Persisted]
	private bool m_IsUnattached;

	[Persisted]
	private string m_DatabaseServer;

	[Persisted]
	private string m_DatabaseName;

	[Persisted]
	private string m_Username;

	[Persisted]
	private SPEncryptedString m_Password;

	private bool m_PasswordChanged;

	[Persisted]
	private string m_SiteCollectionUrl;

	private SPContentDatabase m_Database;

	public string RequestedBy => m_RequestedBy;

	internal string Password
	{
		get
		{
			if (!(m_Password == null))
			{
				return SPSecureString.ToString(m_Password.SecureStringValue);
			}
			return null;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (m_Password != null)
				{
					m_Password.Delete();
				}
				m_Password = null;
			}
			else
			{
				m_Password = new SPEncryptedString(null, this);
				m_Password.SetSecureStringValue(SPSecureString.FromString(value));
				m_PasswordChanged = true;
			}
		}
	}

	public new SPRunningJobStatus Status => m_status;

	public bool IsRunning => m_IsRunning;

	public bool IsUnattached => m_IsUnattached;

	public string SiteCollectionUrl => m_SiteCollectionUrl;

	public SPContentDatabase Database
	{
		get
		{
			if (m_Database != null)
			{
				return m_Database;
			}
			if (IsUnattached)
			{
				m_Database = SPContentDatabase.CreateUnattachedContentDatabase(m_DatabaseServer, m_DatabaseName, m_Username, Password);
			}
			else
			{
				SPSqlConnectionString.SplitServerAndInstance(m_DatabaseServer, out var server, out var instance);
				SPServer sPServer = base.Farm.Servers[server];
				SPDatabaseServiceInstance value = sPServer.ServiceInstances.GetValue<SPDatabaseServiceInstance>(instance);
				foreach (SPDatabase database in value.Databases)
				{
					if (database.Name == m_DatabaseName)
					{
						m_Database = (SPContentDatabase)database;
						break;
					}
				}
			}
			if (m_Database == null)
			{
				throw new SPException("Cannot find content database");
			}
			return m_Database;
		}
	}

	public string FailureMessage => m_FailureMessage;

	public SPUnattachedContentDatabaseJobDefinition()
	{
	}

	public SPUnattachedContentDatabaseJobDefinition(string name, SPSite site)
		: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_RequestedBy = SPBackupRestore.GetRequestedBy();
		m_SiteCollectionUrl = site.Url;
		SafeSqlConnectionStringBuilder connectionString = site.ContentDatabase.ConnectionString;
		m_DatabaseName = connectionString.InitialCatalog;
		m_DatabaseServer = connectionString.DataSource;
		if (!site.ContentDatabase.IsAttachedToFarm)
		{
			m_Username = connectionString.UserID;
			if (connectionString.Password != null)
			{
				Password = connectionString.Password;
			}
			m_IsUnattached = true;
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		m_FailureMessage = null;
		try
		{
			if (IsRunning || Status == SPRunningJobStatus.Failed || !string.IsNullOrEmpty(FailureMessage))
			{
				throw new SPException(SPResource.GetString("RestoreTimerJobRestarted"));
			}
			m_IsRunning = true;
			Update();
			Run();
			m_status = SPRunningJobStatus.Succeeded;
			UpdateProgress(100);
		}
		catch (Exception ex)
		{
			m_status = SPRunningJobStatus.Failed;
			m_FailureMessage = ex.Message;
			throw;
		}
		finally
		{
			m_IsRunning = false;
			Update();
			UpdateJobIds();
		}
	}

	public override void Update()
	{
		if (m_PasswordChanged)
		{
			m_Password.UpdateSecureStringValue(m_Password.SecureStringValue);
			m_PasswordChanged = false;
		}
		base.Update();
	}

	private void UpdateJobIds()
	{
		SPBackupRestoreConfigurationSettings sPBackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
		try
		{
			if (this is SPSiteCollectionBackupJobDefinition)
			{
				sPBackupRestoreConfigurationSettings.PreviousSiteCollectionBackupJobId = base.Id;
			}
			else if (this is SPExportJobDefinition)
			{
				sPBackupRestoreConfigurationSettings.PreviousExportJobId = base.Id;
			}
			sPBackupRestoreConfigurationSettings.Update();
		}
		catch
		{
		}
	}

	public abstract void Run();
}
