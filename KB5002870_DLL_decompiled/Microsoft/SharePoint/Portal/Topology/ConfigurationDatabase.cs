using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities.Win32;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ConfigurationDatabase
{
	private SPFarm m_Farm;

	private SqlConnectionString m_SqlConnectionString;

	internal static ConfigurationDatabase Local => new ConfigurationDatabase(DefaultSqlConnectionString, SPFarm.Local);

	internal static SqlConnectionString DefaultSqlConnectionString
	{
		get
		{
			string text = null;
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					using SafeRegistryKey safeRegistryKey = SafeRegistry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\Secure\\ConfigDb");
					if (safeRegistryKey != null)
					{
						text = (string)safeRegistryKey.GetValue("dsn");
					}
					else if (PortalLog.ShouldLog(PortalLogLevel.Verbose))
					{
						PortalLog.LogStringTag(929593137u, ULSCat.msoulscat_SPS_AdministrationV2, "Configuration database registry key not found.");
					}
				}
			}
			catch
			{
				throw;
			}
			if (text != null)
			{
				return new SqlConnectionString(text);
			}
			return null;
		}
	}

	internal SPFarm Farm => m_Farm;

	public SqlConnectionString SqlConnectionString => m_SqlConnectionString;

	public bool Exists => SqlDatabaseManager.FromConnectionString(m_SqlConnectionString).Exists;

	public ConfigurationDatabaseStatus Status
	{
		get
		{
			ConfigurationDatabaseStatus result = ConfigurationDatabaseStatus.Online;
			try
			{
				SPFarm.Open((string)m_SqlConnectionString);
			}
			catch
			{
				result = ConfigurationDatabaseStatus.Offline;
			}
			return result;
		}
	}

	public Version SchemaVersion
	{
		get
		{
			SPFarm val = SPFarm.Open((string)m_SqlConnectionString);
			return val.BuildVersion;
		}
	}

	public Version PortalSchemaVersion => SchemaVersion;

	public long DatabaseVersion => ((SPPersistedObject)m_Farm).Version;

	internal ConfigurationDatabase(string server, string database)
	{
		m_SqlConnectionString = new SqlConnectionString(server, database);
		m_Farm = SPFarm.Open((string)m_SqlConnectionString);
	}

	internal ConfigurationDatabase(string connectionString)
	{
		m_SqlConnectionString = new SqlConnectionString(connectionString);
		m_Farm = SPFarm.Open((string)m_SqlConnectionString);
	}

	private ConfigurationDatabase(string connectionString, SPFarm farm)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)farm)
		{
			throw new ArgumentNullException("farm");
		}
		m_SqlConnectionString = new SqlConnectionString(connectionString);
		m_Farm = farm;
	}

	public void Install()
	{
		SPFarm.Create((string)m_SqlConnectionString);
	}
}
