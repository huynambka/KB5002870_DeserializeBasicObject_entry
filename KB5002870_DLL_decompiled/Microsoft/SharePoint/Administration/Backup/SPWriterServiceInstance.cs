using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration.Backup;

[Guid("6b2f4a34-a89a-4dec-9832-3effb43d9546")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPWriterServiceInstance : SPWindowsServiceInstance
{
	internal const string strVssAccessControlPath = "SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl";

	public static SPWriterServiceInstance Local => SPServer.Local.ServiceInstances.GetValue<SPWriterServiceInstance>();

	public SPWriterServiceInstance()
	{
	}

	public SPWriterServiceInstance(string name, SPServer server, SPWriterService service)
		: base(name, server, service)
	{
	}

	public bool IsEnabled()
	{
		bool flag = false;
		LogWssWriterEvents("Entering IsVssEnabled", 0);
		if (Status == SPObjectStatus.Online)
		{
			string username = SPAdministrationWebApplication.Local.ApplicationPool.Username;
			try
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl", writable: false);
				if (registryKey != null)
				{
					object value = registryKey.GetValue(username);
					if (value is int)
					{
						flag = (int)value != 0;
					}
				}
			}
			catch (SecurityException)
			{
				flag = false;
			}
		}
		LogWssWriterEvents("Leaving IsVssEnabled", flag ? 1 : 0);
		return flag;
	}

	public override void Provision()
	{
		ProvisionCore(bEnable: true);
		base.Provision();
	}

	public override void Unprovision()
	{
		ProvisionCore(bEnable: false);
		base.Unprovision();
	}

	internal void ProvisionInternal(SecureString sstrPassword)
	{
		LogWssWriterEvents("Entering ProvisionInternal", 0);
		ProvisionCore(bEnable: true);
		SPProcessIdentity processIdentity = (base.Service as SPWriterService).ProcessIdentity;
		processIdentity.ProvisionInternal(sstrPassword, isRunningInTimer: false);
		LogWssWriterEvents("Leaving ProvisionInternal", 0);
	}

	private bool ProvisionCore(bool bEnable)
	{
		bool flag = false;
		LogWssWriterEvents("Entering EnsureVssRegistration", flag ? 1 : 0);
		string username = SPAdministrationWebApplication.Local.ApplicationPool.Username;
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl", writable: true);
			if (registryKey == null)
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl");
				registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl", writable: true);
			}
			if (registryKey != null)
			{
				registryKey.SetValue(username, bEnable ? 1 : 0);
				flag = true;
			}
		}
		catch (SecurityException)
		{
			flag = false;
		}
		LogWssWriterEvents("Leaving EnsureVssRegistration", flag ? 1 : 0);
		return flag;
	}

	public static object[,] OnIdentify()
	{
		object[,] array = null;
		LogWssWriterEvents("Entering OnIdentify", (array != null) ? 1 : 0);
		try
		{
			SPVssBackupRestore sPVssBackupRestore = new SPVssBackupRestore(SPBackupRestoreSettings.GetBackupSettings(Path.GetTempPath(), "full"));
			SPWriterService service = null;
			SPWriterServiceInstance local = Local;
			if (local != null)
			{
				service = (SPWriterService)local.Service;
			}
			array = sPVssBackupRestore.CollectDb(service);
		}
		catch (Exception ex)
		{
			LogWssWriterEvents("Failed to query dbs", 2, 0);
			LogWssWriterEvents("Exception message : " + ex.Message, 0, 0);
			LogWssWriterEvents("Exception callstack : " + ex.StackTrace, 0, 0);
		}
		LogWssWriterEvents("Leaving OnIdentify", (array != null) ? 1 : 0);
		return array;
	}

	public static string OnPreBackup(object[,] components)
	{
		LogWssWriterEvents("OnPreBackup called, no action taken", 0);
		return null;
	}

	public static string OnPostRestore(object[,] components, bool bForceReattachDb)
	{
		bool flag = false;
		LogWssWriterEvents("Entering OnPostRestore, processing components", components.GetUpperBound(0) - components.GetLowerBound(0) + 1);
		try
		{
			SqlConnection.ClearAllPools();
			Thread.Sleep(1000 * (components.GetUpperBound(0) - components.GetLowerBound(0) + 1));
			for (int i = components.GetLowerBound(0); i <= components.GetUpperBound(0); i++)
			{
				if ((string)components[i, 3] != null && (string)components[i, 4] != null && (string)components[i, 5] != null)
				{
					if ((VssObjectType)components[i, 0] == VssObjectType.ConfigurationDatabase)
					{
						flag = true;
					}
					if ((VssObjectType)components[i, 0] == VssObjectType.GenericDatabase || (VssObjectType)components[i, 0] == VssObjectType.ConfigurationDatabase || (VssObjectType)components[i, 0] == VssObjectType.ContentDatabase)
					{
						WaitForDatabasesRestored((string)components[i, 3], (string)components[i, 4], (string)components[i, 5], 60, 1000);
					}
				}
			}
			Thread.Sleep(1000 * (components.GetUpperBound(0) - components.GetLowerBound(0) + 1));
			if (flag)
			{
				ProcessFarm(bForceReattachDb);
			}
			else
			{
				for (int j = components.GetLowerBound(0); j <= components.GetUpperBound(0); j++)
				{
					if ((VssObjectType)components[j, 0] == VssObjectType.ContentDatabase && (string)components[j, 3] != null && (string)components[j, 4] != null && (string)components[j, 5] != null)
					{
						ProcessOneContentDb((string)components[j, 3], (string)components[j, 4], (string)components[j, 5]);
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Exception happened during PostRestore: {0}", new object[1] { ex }), 0);
		}
		LogWssWriterEvents("Leaving OnPostRestore", flag ? 1 : 0);
		return null;
	}

	private static bool ReattachContentDb(SPContentDatabaseCollection contentDbCollection, SPContentDatabase contentDb)
	{
		string server = contentDb.Server;
		string name = contentDb.Name;
		string username = contentDb.Username;
		string password = contentDb.Password;
		int warningSiteCount = contentDb.WarningSiteCount;
		int maximumSiteCount = contentDb.MaximumSiteCount;
		int status = (int)contentDb.Status;
		bool flag = true;
		LogWssWriterEvents("Begining to reattach db " + server + "\\" + name, flag ? 1 : 0);
		try
		{
			Guid id = contentDb.Id;
			contentDbCollection.Delete(id);
			int addFlags = 6;
			contentDbCollection.Add(id, server, name, username, password, warningSiteCount, maximumSiteCount, status, provision: false, Guid.Empty, addFlags);
		}
		catch (Exception ex)
		{
			LogWssWriterEvents("Failed to reattach " + server + "\\" + name, 2, 0);
			LogWssWriterEvents("Exception message : " + ex.Message, 0, 0);
			LogWssWriterEvents("Exception callstack : " + ex.StackTrace, 0, 0);
			flag = false;
		}
		LogWssWriterEvents("Finished to reattach db " + server + "\\" + name, flag ? 1 : 0);
		return flag;
	}

	private static bool WaitForDatabasesRestored(string strServer, string strInstance, string strName, int cTryMax, int msecWait)
	{
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		LogWssWriterEvents("Begining to wait for db " + strServer + "\\" + strInstance + "\\" + strName, 0);
		SPSqlConnectionString sPSqlConnectionString = new SPSqlConnectionString(strServer, strInstance, strName);
		using (SqlCommand sqlCommand = new SqlCommand("SELECT name, DATABASEPROPERTYEX(name, 'Status') FROM sysdatabases WHERE name = @dbname AND DATABASEPROPERTYEX(name, 'Status')='ONLINE'"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.AddWithValue("@dbname", strName);
			SqlSession session = SqlSession.GetSession(sPSqlConnectionString.CorrespondingMaster);
			while (!flag2 && num < cTryMax)
			{
				try
				{
					using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
					if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0) && !sqlDataReader.IsDBNull(1))
					{
						flag = true;
						flag2 = true;
					}
				}
				catch (SqlException ex)
				{
					LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Sql Exception encountered trying connect to database {0}\\{1}\\{2}: {3}. Will retry after sleeping {4} milliseconds.", strServer, strInstance, strName, ex, msecWait), 0);
				}
				num++;
				Thread.Sleep(msecWait);
			}
		}
		LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Finished waiting for database {0}\\{1}\\{2}. Online = [{3}] after {4} retries.", strServer, strInstance, strName, flag, num), 0);
		return flag;
	}

	private static void ProcessOneContentDb(string strServer, string strInstance, string strName)
	{
		SPFarm local = SPFarm.Local;
		SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(local);
		LogWssWriterEvents("Entering ProcessOneContentDb " + strServer + "\\" + strInstance + "\\" + strName, 0);
		foreach (SPWebService item in sPWebServiceCollection)
		{
			foreach (SPWebApplication webApplication in item.WebApplications)
			{
				if ((object)webApplication == null)
				{
					continue;
				}
				SPContentDatabaseCollection contentDatabases = webApplication.ContentDatabases;
				foreach (SPContentDatabase item2 in contentDatabases)
				{
					if (string.Compare(strServer, ((SPDatabase)item2).Server.Address, ignoreCase: true, CultureInfo.InvariantCulture) == 0 && string.Compare(strInstance, item2.ServiceInstance.Name, ignoreCase: true, CultureInfo.InvariantCulture) == 0 && string.Compare(strName, item2.Name, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
					{
						ReattachContentDb(contentDatabases, item2);
						break;
					}
				}
			}
		}
		LogWssWriterEvents("Leaving ProcessOneContentDb " + strServer + "\\" + strInstance + "\\" + strName, 0);
	}

	private static void ProcessFarm(bool bForceReattachDb)
	{
		LogWssWriterEvents("Entering ProcessAllContentDb", 0);
		SPConfigurationDatabase.Local.RefreshAllConfigCache();
		SPFarm local = SPFarm.Local;
		SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(local);
		foreach (SPWebService item in sPWebServiceCollection)
		{
			foreach (SPWebApplication webApplication in item.WebApplications)
			{
				if ((object)webApplication == null || !bForceReattachDb || !(webApplication is SPAdministrationWebApplication))
				{
					continue;
				}
				SPContentDatabaseCollection contentDatabases = webApplication.ContentDatabases;
				SPContentDatabase[] array = new SPContentDatabase[contentDatabases.Count];
				int num = 0;
				foreach (SPContentDatabase item2 in contentDatabases)
				{
					array[num++] = item2;
				}
				for (num = 0; num < array.Length; num++)
				{
					ReattachContentDb(contentDatabases, array[num]);
				}
			}
		}
		LogWssWriterEvents("Leaving ProcessAllContentDb", 0);
	}

	public static void LogWssWriterEvents(string strMessage, int iData)
	{
		LogWssWriterEvents(strMessage, 0, iData);
	}

	public static void LogWssWriterEvents(string strMessage, int iErrorLevel, int iData)
	{
		string path = Path.GetTempPath() + "wsswriter.log";
		StreamWriter streamWriter = File.AppendText(path);
		string text = DateTime.Now.ToString("u", CultureInfo.InvariantCulture);
		if (iErrorLevel > 0)
		{
			streamWriter.WriteLine(text + " : ERROR >>> " + strMessage + ", " + iData.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			streamWriter.WriteLine(text + " : " + strMessage + ", " + iData.ToString(CultureInfo.InvariantCulture));
		}
		streamWriter.Flush();
		streamWriter.Close();
	}
}
