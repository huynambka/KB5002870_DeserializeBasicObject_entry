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

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C99 RID: 3225
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("6b2f4a34-a89a-4dec-9832-3effb43d9546")]
	internal class SPWriterServiceInstance : SPWindowsServiceInstance
	{
		// Token: 0x06008A47 RID: 35399 RVA: 0x003D2E9D File Offset: 0x003D109D
		public SPWriterServiceInstance()
		{
		}

		// Token: 0x06008A48 RID: 35400 RVA: 0x003D2EA5 File Offset: 0x003D10A5
		public SPWriterServiceInstance(string name, SPServer server, SPWriterService service)
			: base(name, server, service)
		{
		}

		// Token: 0x1700294E RID: 10574
		// (get) Token: 0x06008A49 RID: 35401 RVA: 0x003D2EB0 File Offset: 0x003D10B0
		public static SPWriterServiceInstance Local
		{
			get
			{
				return SPServer.Local.ServiceInstances.GetValue<SPWriterServiceInstance>();
			}
		}

		// Token: 0x06008A4A RID: 35402 RVA: 0x003D2EC4 File Offset: 0x003D10C4
		public bool IsEnabled()
		{
			bool flag = false;
			SPWriterServiceInstance.LogWssWriterEvents("Entering IsVssEnabled", 0);
			if (this.Status == SPObjectStatus.Online)
			{
				string username = SPAdministrationWebApplication.Local.ApplicationPool.Username;
				try
				{
					RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl", false);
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
			SPWriterServiceInstance.LogWssWriterEvents("Leaving IsVssEnabled", flag ? 1 : 0);
			return flag;
		}

		// Token: 0x06008A4B RID: 35403 RVA: 0x003D2F50 File Offset: 0x003D1150
		public override void Provision()
		{
			this.ProvisionCore(true);
			base.Provision();
		}

		// Token: 0x06008A4C RID: 35404 RVA: 0x003D2F60 File Offset: 0x003D1160
		public override void Unprovision()
		{
			this.ProvisionCore(false);
			base.Unprovision();
		}

		// Token: 0x06008A4D RID: 35405 RVA: 0x003D2F70 File Offset: 0x003D1170
		internal void ProvisionInternal(SecureString sstrPassword)
		{
			SPWriterServiceInstance.LogWssWriterEvents("Entering ProvisionInternal", 0);
			this.ProvisionCore(true);
			SPProcessIdentity processIdentity = (base.Service as SPWriterService).ProcessIdentity;
			processIdentity.ProvisionInternal(sstrPassword, false);
			SPWriterServiceInstance.LogWssWriterEvents("Leaving ProvisionInternal", 0);
		}

		// Token: 0x06008A4E RID: 35406 RVA: 0x003D2FB4 File Offset: 0x003D11B4
		private bool ProvisionCore(bool bEnable)
		{
			bool flag = false;
			SPWriterServiceInstance.LogWssWriterEvents("Entering EnsureVssRegistration", flag ? 1 : 0);
			string username = SPAdministrationWebApplication.Local.ApplicationPool.Username;
			try
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl", true);
				if (registryKey == null)
				{
					Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl");
					registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl", true);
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
			SPWriterServiceInstance.LogWssWriterEvents("Leaving EnsureVssRegistration", flag ? 1 : 0);
			return flag;
		}

		// Token: 0x06008A4F RID: 35407 RVA: 0x003D305C File Offset: 0x003D125C
		public static object[,] OnIdentify()
		{
			object[,] array = null;
			SPWriterServiceInstance.LogWssWriterEvents("Entering OnIdentify", (array == null) ? 0 : 1);
			try
			{
				SPVssBackupRestore spvssBackupRestore = new SPVssBackupRestore(SPBackupRestoreSettings.GetBackupSettings(Path.GetTempPath(), "full"));
				SPWriterService spwriterService = null;
				SPWriterServiceInstance local = SPWriterServiceInstance.Local;
				if (local != null)
				{
					spwriterService = (SPWriterService)local.Service;
				}
				array = spvssBackupRestore.CollectDb(spwriterService);
			}
			catch (Exception ex)
			{
				SPWriterServiceInstance.LogWssWriterEvents("Failed to query dbs", 2, 0);
				SPWriterServiceInstance.LogWssWriterEvents("Exception message : " + ex.Message, 0, 0);
				SPWriterServiceInstance.LogWssWriterEvents("Exception callstack : " + ex.StackTrace, 0, 0);
			}
			SPWriterServiceInstance.LogWssWriterEvents("Leaving OnIdentify", (array == null) ? 0 : 1);
			return array;
		}

		// Token: 0x06008A50 RID: 35408 RVA: 0x003D311C File Offset: 0x003D131C
		public static string OnPreBackup(object[,] components)
		{
			SPWriterServiceInstance.LogWssWriterEvents("OnPreBackup called, no action taken", 0);
			return null;
		}

		// Token: 0x06008A51 RID: 35409 RVA: 0x003D312C File Offset: 0x003D132C
		public static string OnPostRestore(object[,] components, bool bForceReattachDb)
		{
			bool flag = false;
			SPWriterServiceInstance.LogWssWriterEvents("Entering OnPostRestore, processing components", components.GetUpperBound(0) - components.GetLowerBound(0) + 1);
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
							SPWriterServiceInstance.WaitForDatabasesRestored((string)components[i, 3], (string)components[i, 4], (string)components[i, 5], 60, 1000);
						}
					}
				}
				Thread.Sleep(1000 * (components.GetUpperBound(0) - components.GetLowerBound(0) + 1));
				if (flag)
				{
					SPWriterServiceInstance.ProcessFarm(bForceReattachDb);
				}
				else
				{
					for (int j = components.GetLowerBound(0); j <= components.GetUpperBound(0); j++)
					{
						if ((VssObjectType)components[j, 0] == VssObjectType.ContentDatabase && (string)components[j, 3] != null && (string)components[j, 4] != null && (string)components[j, 5] != null)
						{
							SPWriterServiceInstance.ProcessOneContentDb((string)components[j, 3], (string)components[j, 4], (string)components[j, 5]);
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Exception happened during PostRestore: {0}", new object[] { ex }), 0);
			}
			SPWriterServiceInstance.LogWssWriterEvents("Leaving OnPostRestore", flag ? 1 : 0);
			return null;
		}

		// Token: 0x06008A52 RID: 35410 RVA: 0x003D3340 File Offset: 0x003D1540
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
			SPWriterServiceInstance.LogWssWriterEvents("Begining to reattach db " + server + "\\" + name, flag ? 1 : 0);
			try
			{
				Guid id = contentDb.Id;
				contentDbCollection.Delete(id);
				int num = 6;
				contentDbCollection.Add(id, server, name, username, password, warningSiteCount, maximumSiteCount, status, false, Guid.Empty, num);
			}
			catch (Exception ex)
			{
				SPWriterServiceInstance.LogWssWriterEvents("Failed to reattach " + server + "\\" + name, 2, 0);
				SPWriterServiceInstance.LogWssWriterEvents("Exception message : " + ex.Message, 0, 0);
				SPWriterServiceInstance.LogWssWriterEvents("Exception callstack : " + ex.StackTrace, 0, 0);
				flag = false;
			}
			SPWriterServiceInstance.LogWssWriterEvents("Finished to reattach db " + server + "\\" + name, flag ? 1 : 0);
			return flag;
		}

		// Token: 0x06008A53 RID: 35411 RVA: 0x003D3454 File Offset: 0x003D1654
		private static bool WaitForDatabasesRestored(string strServer, string strInstance, string strName, int cTryMax, int msecWait)
		{
			bool flag = false;
			bool flag2 = false;
			int num = 0;
			SPWriterServiceInstance.LogWssWriterEvents(string.Concat(new string[] { "Begining to wait for db ", strServer, "\\", strInstance, "\\", strName }), 0);
			SPSqlConnectionString spsqlConnectionString = new SPSqlConnectionString(strServer, strInstance, strName);
			using (SqlCommand sqlCommand = new SqlCommand("SELECT name, DATABASEPROPERTYEX(name, 'Status') FROM sysdatabases WHERE name = @dbname AND DATABASEPROPERTYEX(name, 'Status')='ONLINE'"))
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.AddWithValue("@dbname", strName);
				SqlSession session = SqlSession.GetSession(spsqlConnectionString.CorrespondingMaster);
				while (!flag2 && num < cTryMax)
				{
					try
					{
						using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
						{
							if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0) && !sqlDataReader.IsDBNull(1))
							{
								flag = true;
								flag2 = true;
							}
						}
					}
					catch (SqlException ex)
					{
						SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Sql Exception encountered trying connect to database {0}\\{1}\\{2}: {3}. Will retry after sleeping {4} milliseconds.", new object[] { strServer, strInstance, strName, ex, msecWait }), 0);
					}
					num++;
					Thread.Sleep(msecWait);
				}
			}
			SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Finished waiting for database {0}\\{1}\\{2}. Online = [{3}] after {4} retries.", new object[] { strServer, strInstance, strName, flag, num }), 0);
			return flag;
		}

		// Token: 0x06008A54 RID: 35412 RVA: 0x003D35FC File Offset: 0x003D17FC
		private static void ProcessOneContentDb(string strServer, string strInstance, string strName)
		{
			SPFarm local = SPFarm.Local;
			SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(local);
			SPWriterServiceInstance.LogWssWriterEvents(string.Concat(new string[] { "Entering ProcessOneContentDb ", strServer, "\\", strInstance, "\\", strName }), 0);
			foreach (SPWebService spwebService in spwebServiceCollection)
			{
				foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
				{
					if (spwebApplication != null)
					{
						SPContentDatabaseCollection contentDatabases = spwebApplication.ContentDatabases;
						foreach (SPContentDatabase spcontentDatabase in contentDatabases)
						{
							if (string.Compare(strServer, spcontentDatabase.Server.Address, true, CultureInfo.InvariantCulture) == 0 && string.Compare(strInstance, spcontentDatabase.ServiceInstance.Name, true, CultureInfo.InvariantCulture) == 0 && string.Compare(strName, spcontentDatabase.Name, true, CultureInfo.InvariantCulture) == 0)
							{
								SPWriterServiceInstance.ReattachContentDb(contentDatabases, spcontentDatabase);
								break;
							}
						}
					}
				}
			}
			SPWriterServiceInstance.LogWssWriterEvents(string.Concat(new string[] { "Leaving ProcessOneContentDb ", strServer, "\\", strInstance, "\\", strName }), 0);
		}

		// Token: 0x06008A55 RID: 35413 RVA: 0x003D37B0 File Offset: 0x003D19B0
		private static void ProcessFarm(bool bForceReattachDb)
		{
			SPWriterServiceInstance.LogWssWriterEvents("Entering ProcessAllContentDb", 0);
			SPConfigurationDatabase.Local.RefreshAllConfigCache();
			SPFarm local = SPFarm.Local;
			SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(local);
			foreach (SPWebService spwebService in spwebServiceCollection)
			{
				foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
				{
					if (spwebApplication != null && bForceReattachDb && spwebApplication is SPAdministrationWebApplication)
					{
						SPContentDatabaseCollection contentDatabases = spwebApplication.ContentDatabases;
						SPContentDatabase[] array = new SPContentDatabase[contentDatabases.Count];
						int i = 0;
						foreach (SPContentDatabase spcontentDatabase in contentDatabases)
						{
							array[i++] = spcontentDatabase;
						}
						for (i = 0; i < array.Length; i++)
						{
							SPWriterServiceInstance.ReattachContentDb(contentDatabases, array[i]);
						}
					}
				}
			}
			SPWriterServiceInstance.LogWssWriterEvents("Leaving ProcessAllContentDb", 0);
		}

		// Token: 0x06008A56 RID: 35414 RVA: 0x003D38F4 File Offset: 0x003D1AF4
		public static void LogWssWriterEvents(string strMessage, int iData)
		{
			SPWriterServiceInstance.LogWssWriterEvents(strMessage, 0, iData);
		}

		// Token: 0x06008A57 RID: 35415 RVA: 0x003D3900 File Offset: 0x003D1B00
		public static void LogWssWriterEvents(string strMessage, int iErrorLevel, int iData)
		{
			string text = Path.GetTempPath() + "wsswriter.log";
			StreamWriter streamWriter = File.AppendText(text);
			string text2 = DateTime.Now.ToString("u", CultureInfo.InvariantCulture);
			if (iErrorLevel > 0)
			{
				streamWriter.WriteLine(string.Concat(new string[]
				{
					text2,
					" : ERROR >>> ",
					strMessage,
					", ",
					iData.ToString(CultureInfo.InvariantCulture)
				}));
			}
			else
			{
				streamWriter.WriteLine(string.Concat(new string[]
				{
					text2,
					" : ",
					strMessage,
					", ",
					iData.ToString(CultureInfo.InvariantCulture)
				}));
			}
			streamWriter.Flush();
			streamWriter.Close();
		}

		// Token: 0x04004DD9 RID: 19929
		internal const string strVssAccessControlPath = "SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl";
	}
}
