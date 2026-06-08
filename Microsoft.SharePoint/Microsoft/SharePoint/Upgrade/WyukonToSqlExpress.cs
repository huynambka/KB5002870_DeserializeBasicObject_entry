using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.ServiceProcess;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003058 RID: 12376
	internal class WyukonToSqlExpress
	{
		// Token: 0x170099FD RID: 39421
		// (get) Token: 0x0601DEE8 RID: 122600 RVA: 0x00A52DB4 File Offset: 0x00A50FB4
		internal bool DataSourceMigrated
		{
			get
			{
				return this.m_dataSourceMigrated;
			}
		}

		// Token: 0x170099FE RID: 39422
		// (get) Token: 0x0601DEE9 RID: 122601 RVA: 0x00A52DBC File Offset: 0x00A50FBC
		// (set) Token: 0x0601DEEA RID: 122602 RVA: 0x00A52DC4 File Offset: 0x00A50FC4
		internal bool NeedsDataSourceMigration { get; set; }

		// Token: 0x170099FF RID: 39423
		// (get) Token: 0x0601DEEB RID: 122603 RVA: 0x00A52DCD File Offset: 0x00A50FCD
		// (set) Token: 0x0601DEEC RID: 122604 RVA: 0x00A52DD5 File Offset: 0x00A50FD5
		internal bool CheckSizeLimitOnly { get; set; }

		// Token: 0x0601DEED RID: 122605 RVA: 0x00A52DDE File Offset: 0x00A50FDE
		public WyukonToSqlExpress(bool checkSizeLimitOnly)
		{
			this.CheckSizeLimitOnly = checkSizeLimitOnly;
		}

		// Token: 0x17009A00 RID: 39424
		// (get) Token: 0x0601DEEE RID: 122606 RVA: 0x00A52DED File Offset: 0x00A50FED
		internal SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType().Name);
				}
				return this.m_log;
			}
		}

		// Token: 0x0601DEEF RID: 122607 RVA: 0x00A52E14 File Offset: 0x00A51014
		internal static bool IsSharePointInstanceConnectionString(SqlConnectionStringBuilder connectionString)
		{
			string text;
			string text2;
			SPSqlConnectionString.SplitServerAndInstance(connectionString.DataSource, out text, out text2);
			text = text.Trim(new char[] { '"' });
			text2 = text2.Trim(new char[] { '"' });
			return SPUtilityInternal.StsCompareStrings(text2, "SharePoint");
		}

		// Token: 0x0601DEF0 RID: 122608 RVA: 0x00A52E68 File Offset: 0x00A51068
		private void VerifyNewSqlInstance(string conn)
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(conn);
			sqlConnectionStringBuilder.InitialCatalog = "master";
			SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(sqlConnectionStringBuilder);
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("SELECT SERVERPROPERTY('ProductVersion'), SERVERPROPERTY('ServerName')"))
				{
					wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand);
				}
			}
			catch (SqlException ex)
			{
				throw new SPUpgradeException(SPResource.GetString("NewSqlInstanceNotWorking", new object[] { sqlConnectionStringBuilder.DataSource, ex.Message }));
			}
		}

		// Token: 0x0601DEF1 RID: 122609 RVA: 0x00A52EFC File Offset: 0x00A510FC
		internal bool Run()
		{
			this.Log.DebugTag(2458846U, string.Format(CultureInfo.InvariantCulture, "Beginning to move Wyukon databases to SQL Express", new object[0]));
			string configConnectionString = this.GetConfigConnectionString();
			this.Log.DebugTag(2458847U, string.Format(CultureInfo.InvariantCulture, "The old dsn config connection string is: " + configConnectionString, new object[0]));
			if (string.IsNullOrEmpty(configConnectionString))
			{
				return false;
			}
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(configConnectionString);
			this.Log.DebugTag(2458848U, string.Format(CultureInfo.InvariantCulture, "The old config connection string is: " + sqlConnectionStringBuilder.ConnectionString, new object[0]));
			if (sqlConnectionStringBuilder == null)
			{
				return false;
			}
			string text = this.ConfigDbInstanceName(sqlConnectionStringBuilder);
			this.Log.DebugTag(2458849U, string.Format(CultureInfo.InvariantCulture, "The old instance name is: " + text, new object[0]));
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			string initialCatalog = sqlConnectionStringBuilder.InitialCatalog;
			this.Log.DebugTag(2458850U, string.Format(CultureInfo.InvariantCulture, "The configuration database name is: " + initialCatalog, new object[0]));
			if (string.IsNullOrEmpty(initialCatalog))
			{
				return false;
			}
			SqlConnectionStringBuilder sqlConnectionStringBuilder2 = new SqlConnectionStringBuilder(sqlConnectionStringBuilder.ConnectionString);
			sqlConnectionStringBuilder2.DataSource = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[]
			{
				Environment.MachineName,
				"SharePoint"
			});
			this.Log.DebugTag(2458851U, string.Format(CultureInfo.InvariantCulture, "The new config connection string is: " + sqlConnectionStringBuilder2.ConnectionString, new object[0]));
			if (sqlConnectionStringBuilder2 == null)
			{
				return false;
			}
			string connectionString = sqlConnectionStringBuilder2.ConnectionString;
			if (!this.CheckSizeLimitOnly)
			{
				this.VerifyNewSqlInstance(connectionString);
			}
			ArrayList arrayList;
			this.GetOldSQLInstances(sqlConnectionStringBuilder, initialCatalog, out arrayList);
			if (!this.CheckSizeLimitOnly)
			{
				this.StopService("w3svc");
			}
			this.GetMigrationDatabasesList(sqlConnectionStringBuilder, initialCatalog, ref arrayList);
			foreach (object obj in arrayList)
			{
				WyukonToSqlExpress.DatabaseInstanceInfo databaseInstanceInfo = (WyukonToSqlExpress.DatabaseInstanceInfo)obj;
				if (databaseInstanceInfo.NeedsDataSourceMigration)
				{
					this.NeedsDataSourceMigration = true;
				}
			}
			if (!this.CheckSizeLimitOnly)
			{
				this.MoveDatabases(sqlConnectionStringBuilder, sqlConnectionStringBuilder2, ref arrayList);
				this.UpdateInstanceNames(sqlConnectionStringBuilder2, initialCatalog, ref arrayList, "SharePoint");
				this.SetConfigConnectionString(connectionString);
				this.Log.DebugTag(2458880U, string.Format(CultureInfo.InvariantCulture, "Finished to move Wyukon databases to SQL Express", new object[0]));
			}
			return true;
		}

		// Token: 0x0601DEF2 RID: 122610 RVA: 0x00A53188 File Offset: 0x00A51388
		private static string AddIISMustBeRestarted(string msg)
		{
			return msg + "\n\n" + SPResource.GetString("IISMustBeRestarted", new object[0]);
		}

		// Token: 0x0601DEF3 RID: 122611 RVA: 0x00A531A8 File Offset: 0x00A513A8
		internal static string GetWYukonSafeConnectionString(string connectionString)
		{
			if (!SPUtilityInternal.StsContains(connectionString, "Microsoft##SSEE"))
			{
				return connectionString;
			}
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
			string text;
			string text2;
			SPSqlConnectionString.SplitServerAndInstance(sqlConnectionStringBuilder.DataSource, out text, out text2);
			text = text.Trim(new char[] { '"' });
			text2 = text2.Trim(new char[] { '"' });
			if (!SPUtilityInternal.StsCompareStrings(text2, "Microsoft##SSEE"))
			{
				return connectionString;
			}
			sqlConnectionStringBuilder.DataSource = "np:\\\\.\\pipe\\MSSQL$Microsoft##SSEE\\sql\\query";
			return sqlConnectionStringBuilder.ConnectionString;
		}

		// Token: 0x0601DEF4 RID: 122612 RVA: 0x00A53228 File Offset: 0x00A51428
		internal static SqlSession GetWyukonSafeSqlSession(SqlConnectionStringBuilder scsb)
		{
			string wyukonSafeConnectionString = WyukonToSqlExpress.GetWYukonSafeConnectionString(scsb.ConnectionString);
			return SqlSession.GetSession(wyukonSafeConnectionString);
		}

		// Token: 0x0601DEF5 RID: 122613 RVA: 0x00A53248 File Offset: 0x00A51448
		private void GetOldSQLInstances(SqlConnectionStringBuilder scsb, string configDatabaseName, out ArrayList databaseInstances)
		{
			this.Log.DebugTag(2458885U, string.Format(CultureInfo.InvariantCulture, "Entering GetOldSQLInstances", new object[0]));
			string text = "Select Name, Id From Objects WHERE Properties LIKE '<object type=\"Microsoft.SharePoint.Administration.SPDatabaseServiceInstance,%'";
			scsb.InitialCatalog = configDatabaseName;
			SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(scsb);
			this.Log.DebugTag(2458886U, string.Format(CultureInfo.InvariantCulture, "Getting the list of sql instances registered in the configuration database. {0}", new object[] { scsb.ConnectionString }));
			databaseInstances = new ArrayList();
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(text))
				{
					this.Log.DebugTag(2458887U, string.Format(CultureInfo.InvariantCulture, "Executing the sql command {0} to get the list of sql instances registered in the configuration database.", new object[] { text }));
					sqlCommand.CommandType = CommandType.Text;
					using (SqlDataReader sqlDataReader = wyukonSafeSqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(0);
							Guid guid = sqlDataReader.GetGuid(1);
							if (!string.IsNullOrEmpty(@string) && !object.Equals(Guid.Empty, guid))
							{
								this.Log.DebugTag(2458888U, string.Format(CultureInfo.InvariantCulture, "Found an instance. Name: {0}, Id: {1}.", new object[]
								{
									@string,
									guid.ToString()
								}));
								databaseInstances.Add(new WyukonToSqlExpress.DatabaseInstanceInfo(@string, guid));
							}
							else
							{
								if (!string.IsNullOrEmpty(@string) || @string == null)
								{
									this.Log.DebugTag(2458890U, string.Format(CultureInfo.InvariantCulture, "Name or Id is invalid. This means the database is corrupted. {0}, {1}", new object[]
									{
										@string,
										guid.ToString()
									}));
									throw new SPUpgradeException(SPResource.GetString("SqlServiceInstanceCorrupted", new object[]
									{
										@string,
										guid.ToString()
									}));
								}
								this.Log.DebugTag(2458889U, string.Format(CultureInfo.InvariantCulture, "Empty Instance name is found. This instance is either used by non Sharepoint application, or is from a Full SQL installation. Database from this instance will not be migrated.", new object[0]));
							}
						}
					}
				}
			}
			catch (SqlException ex)
			{
				this.Log.ErrorTag(2458891U, string.Format(CultureInfo.InvariantCulture, "Fail to get the list of sql instances registered in the configuration database, with exception {0}", new object[] { ex }));
				throw;
			}
			this.Log.DebugTag(2458892U, string.Format(CultureInfo.InvariantCulture, "Leaving GetOldSQLInstances", new object[0]));
		}

		// Token: 0x0601DEF6 RID: 122614 RVA: 0x00A5350C File Offset: 0x00A5170C
		private bool ForcedDatasourceMigrationByRegistry()
		{
			bool flag;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEVer + "\\WSS"))
			{
				if (registryKey == null)
				{
					flag = false;
				}
				else if (registryKey.GetValue("ForceDataSourceMigration") == null)
				{
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0601DEF7 RID: 122615 RVA: 0x00A5356C File Offset: 0x00A5176C
		private void GetMigrationDatabasesList(SqlConnectionStringBuilder configDbConnectionStringBuilder, string configDatabaseName, ref ArrayList oldDatabaseInstances)
		{
			this.Log.DebugTag(2458893U, string.Format(CultureInfo.InvariantCulture, "Entering GetMigrationDatabasesList", new object[0]));
			try
			{
				string text = "Select Name From Objects WHERE ParentId = @ParentId";
				configDbConnectionStringBuilder.InitialCatalog = configDatabaseName;
				SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(configDbConnectionStringBuilder);
				wyukonSafeSqlSession.ClearPool();
				this.Log.DebugTag(2458894U, string.Format(CultureInfo.InvariantCulture, "Getting the list of database to be moved from sql server {0}", new object[] { configDbConnectionStringBuilder.ConnectionString }));
				foreach (object obj in oldDatabaseInstances)
				{
					WyukonToSqlExpress.DatabaseInstanceInfo databaseInstanceInfo = (WyukonToSqlExpress.DatabaseInstanceInfo)obj;
					using (SqlCommand sqlCommand = new SqlCommand(text))
					{
						this.Log.DebugTag(2458895U, string.Format(CultureInfo.InvariantCulture, "Executing the sql command {0} to get the list of databases from sql server.", new object[] { text }));
						sqlCommand.CommandType = CommandType.Text;
						sqlCommand.Parameters.AddWithValue("@ParentId", databaseInstanceInfo.ServiceInstanceId);
						using (SqlDataReader sqlDataReader = wyukonSafeSqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
						{
							while (sqlDataReader.Read())
							{
								string @string = sqlDataReader.GetString(0);
								if (!string.IsNullOrEmpty(@string))
								{
									bool flag = false;
									this.Log.DebugTag(2458896U, string.Format(CultureInfo.InvariantCulture, "Found a database {0}.", new object[] { @string }));
									if (string.Compare(configDatabaseName, @string, true, CultureInfo.InvariantCulture) == 0)
									{
										flag = true;
									}
									databaseInstanceInfo.AddDatabaseInfo(new WyukonToSqlExpress.DatabaseInfo(@string, flag));
								}
							}
						}
					}
				}
			}
			catch (SqlException ex)
			{
				this.Log.ErrorTag(2458897U, string.Format(CultureInfo.InvariantCulture, "Fail to get site related dbs list, with exception {0}", new object[] { ex }));
				throw;
			}
			bool flag2 = this.ForcedDatasourceMigrationByRegistry();
			foreach (object obj2 in oldDatabaseInstances)
			{
				WyukonToSqlExpress.DatabaseInstanceInfo databaseInstanceInfo2 = (WyukonToSqlExpress.DatabaseInstanceInfo)obj2;
				databaseInstanceInfo2.ForcedDatasourceMigration = flag2;
				databaseInstanceInfo2.ProcessDatabaseList(configDbConnectionStringBuilder, configDatabaseName);
			}
			this.Log.DebugTag(2458898U, string.Format(CultureInfo.InvariantCulture, "Leaving GetMigrationDatabasesList", new object[0]));
		}

		// Token: 0x0601DEF8 RID: 122616 RVA: 0x00A53844 File Offset: 0x00A51A44
		private void MoveDatabases(SqlConnectionStringBuilder scsbOldConfigDb, SqlConnectionStringBuilder scsbNew, ref ArrayList oldDatabaseInstances)
		{
			this.Log.DebugTag(2458899U, string.Format(CultureInfo.InvariantCulture, "Entering MoveDatabases", new object[0]));
			foreach (object obj in oldDatabaseInstances)
			{
				WyukonToSqlExpress.DatabaseInstanceInfo databaseInstanceInfo = (WyukonToSqlExpress.DatabaseInstanceInfo)obj;
				databaseInstanceInfo.MoveDatabases(this, scsbOldConfigDb, scsbNew);
				if (databaseInstanceInfo.NeedsDataSourceMigration)
				{
					this.m_dataSourceMigrated = true;
				}
			}
			foreach (object obj2 in oldDatabaseInstances)
			{
				WyukonToSqlExpress.DatabaseInstanceInfo databaseInstanceInfo2 = (WyukonToSqlExpress.DatabaseInstanceInfo)obj2;
				if (databaseInstanceInfo2.ContainsConfigDb)
				{
					databaseInstanceInfo2.MoveConfigDb(this, scsbOldConfigDb, scsbNew);
				}
			}
			this.Log.DebugTag(2458900U, string.Format(CultureInfo.InvariantCulture, "Leaving MoveDatabases", new object[0]));
		}

		// Token: 0x0601DEF9 RID: 122617 RVA: 0x00A5394C File Offset: 0x00A51B4C
		private void UpdateInstanceNames(SqlConnectionStringBuilder scsb, string configDatabaseName, ref ArrayList oldDatabaseInstances, string newInstanceName)
		{
			this.Log.DebugTag(2458901U, string.Format(CultureInfo.InvariantCulture, "Entering UpdateInstanceNames", new object[0]));
			string text = "\r\n                UPDATE Objects SET Name=@newInstance WHERE Name=@oldInstance AND Properties LIKE '<object type=\"Microsoft.SharePoint.Administration.SPDatabaseServiceInstance,%'\r\n                ";
			string text2 = "\r\n                UPDATE Objects SET ParentId=@newParentId WHERE ParentId=@oldParentId\r\n                ";
			string text3 = "dbo.proc_dropObject";
			scsb.InitialCatalog = configDatabaseName;
			SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(scsb);
			string text4 = "";
			try
			{
				Guid guid = Guid.Empty;
				foreach (object obj in oldDatabaseInstances)
				{
					WyukonToSqlExpress.DatabaseInstanceInfo databaseInstanceInfo = (WyukonToSqlExpress.DatabaseInstanceInfo)obj;
					if (databaseInstanceInfo.ContainsConfigDb)
					{
						this.Log.DebugTag(2458902U, string.Format(CultureInfo.InvariantCulture, "UpdateInstanceNames [{0}] : [{1}] -> [{2}]", new object[] { configDatabaseName, databaseInstanceInfo.InstanceName, newInstanceName }));
						text4 = databaseInstanceInfo.InstanceName;
						guid = databaseInstanceInfo.ServiceInstanceId;
						using (SqlCommand sqlCommand = new SqlCommand(text))
						{
							sqlCommand.Parameters.AddWithValue("@oldInstance", databaseInstanceInfo.InstanceName);
							sqlCommand.Parameters.AddWithValue("@newInstance", newInstanceName);
							wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand);
						}
					}
				}
				if (object.Equals(guid, Guid.Empty))
				{
					this.Log.DebugTag(2458903U, string.Format(CultureInfo.InvariantCulture, "Could not detect the config db instance", new object[0]));
					throw new SPUpgradeException(SPResource.GetString("DbMigrateNoConfigDbInstance", new object[0]));
				}
				foreach (object obj2 in oldDatabaseInstances)
				{
					WyukonToSqlExpress.DatabaseInstanceInfo databaseInstanceInfo2 = (WyukonToSqlExpress.DatabaseInstanceInfo)obj2;
					if (!databaseInstanceInfo2.ContainsConfigDb)
					{
						this.Log.DebugTag(2458904U, string.Format(CultureInfo.InvariantCulture, "Reparent databases [{0}] : [{1}] -> [{2}]", new object[] { configDatabaseName, databaseInstanceInfo2.InstanceName, newInstanceName }));
						text4 = databaseInstanceInfo2.InstanceName;
						using (SqlCommand sqlCommand2 = new SqlCommand(text2))
						{
							sqlCommand2.Parameters.AddWithValue("@oldParentId", databaseInstanceInfo2.ServiceInstanceId);
							sqlCommand2.Parameters.AddWithValue("@newParentId", guid);
							wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand2);
						}
						this.Log.DebugTag(2458905U, string.Format(CultureInfo.InvariantCulture, "Delete service instance [{0}]", new object[] { databaseInstanceInfo2.InstanceName }));
						using (SqlCommand sqlCommand3 = new SqlCommand(text3))
						{
							sqlCommand3.CommandType = CommandType.StoredProcedure;
							SqlParameter sqlParameter = sqlCommand3.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
							sqlParameter.Direction = ParameterDirection.ReturnValue;
							SqlParameter sqlParameter2 = sqlCommand3.Parameters.Add("@Id", SqlDbType.UniqueIdentifier);
							sqlParameter2.Value = databaseInstanceInfo2.ServiceInstanceId;
							wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand3);
							if ((int)sqlParameter.Value != 0 && 1 != (int)sqlParameter.Value)
							{
								this.Log.DebugTag(2458906U, string.Format(CultureInfo.InvariantCulture, "WARNING: Deleting the old database service instance registration from the config db failed.", new object[0]));
							}
						}
					}
				}
			}
			catch (SqlException ex)
			{
				this.Log.ErrorTag(2458907U, string.Format(CultureInfo.InvariantCulture, "Fail to update instance name, with exception {0}", new object[] { ex }));
				throw new SPUpgradeException(SPResource.GetString("UpdateInstanceError", new object[] { text4 }), ex);
			}
			this.Log.DebugTag(2458908U, string.Format(CultureInfo.InvariantCulture, "Successfully updated instance names.", new object[0]));
			this.Log.DebugTag(2458909U, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateInstanceNames", new object[0]));
		}

		// Token: 0x0601DEFA RID: 122618 RVA: 0x00A53DE4 File Offset: 0x00A51FE4
		private string ConfigDbInstanceName(SqlConnectionStringBuilder scsb)
		{
			if (scsb == null)
			{
				return null;
			}
			if (-1 == scsb.DataSource.IndexOf("\\"))
			{
				return null;
			}
			return scsb.DataSource.Substring(scsb.DataSource.LastIndexOf("\\") + 1);
		}

		// Token: 0x0601DEFB RID: 122619 RVA: 0x00A53E20 File Offset: 0x00A52020
		public string GetConfigConnectionString()
		{
			this.Log.DebugTag(2458910U, string.Format(CultureInfo.InvariantCulture, "Entering GetConfigConnectionString", new object[0]));
			string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<string>(SPUtilityInternal.VKEY_FPSEV3ConfigDb, "dsn", null);
			this.Log.DebugTag(2458911U, string.Format(CultureInfo.InvariantCulture, "Leaving GetConfigConnectionString", new object[0]));
			return localMachineRegistryValue;
		}

		// Token: 0x0601DEFC RID: 122620 RVA: 0x00A53E8C File Offset: 0x00A5208C
		private void SetConfigConnectionString(string connString)
		{
			this.Log.DebugTag(2458912U, string.Format(CultureInfo.InvariantCulture, "Entering SetConfigConnectionString. Setting new config dsn to [{0}].", new object[] { connString }));
			SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEV3ConfigDb, "dsn", connString);
			this.Log.DebugTag(2458913U, string.Format(CultureInfo.InvariantCulture, "Leaving SetConfigConnectionString", new object[0]));
		}

		// Token: 0x0601DEFD RID: 122621 RVA: 0x00A53EF9 File Offset: 0x00A520F9
		private void RestartService(string servicename)
		{
			this.StopService(servicename);
			this.StartService(servicename);
		}

		// Token: 0x0601DEFE RID: 122622 RVA: 0x00A53F0C File Offset: 0x00A5210C
		private bool StartService(string serviceName)
		{
			this.Log.DebugTag(2458914U, string.Format(CultureInfo.InvariantCulture, "Entering StartService", new object[0]));
			ServiceController serviceController = null;
			bool flag = false;
			if (serviceName == null || serviceName.Length == 0)
			{
				this.Log.DebugTag(2458915U, string.Format(CultureInfo.InvariantCulture, "Must have a serviceName", new object[0]));
				throw new ArgumentNullException("serviceName");
			}
			try
			{
				serviceController = new ServiceController(serviceName);
				TimeSpan timeSpan = new TimeSpan(0, 0, 180);
				this.Log.DebugTag(2458944U, string.Format(CultureInfo.InvariantCulture, "Trying to start service {0} and waiting {1} sec to do so", new object[] { serviceName, 180 }));
				switch (serviceController.Status)
				{
				case ServiceControllerStatus.Stopped:
					this.Log.DebugTag(2458951U, string.Format(CultureInfo.InvariantCulture, "service {0} is Stopped, will try to start it", new object[] { serviceName }));
					serviceController.Start();
					flag = true;
					break;
				case ServiceControllerStatus.StartPending:
					this.Log.DebugTag(2458950U, string.Format(CultureInfo.InvariantCulture, "service {0} is StartPending", new object[] { serviceName }));
					break;
				case ServiceControllerStatus.StopPending:
					this.Log.DebugTag(2458952U, string.Format(CultureInfo.InvariantCulture, "service {0} is StopPending, will wait {1} for it to stop", new object[] { serviceName, 180 }));
					serviceController.WaitForStatus(ServiceControllerStatus.Stopped, timeSpan);
					this.Log.DebugTag(2458953U, string.Format(CultureInfo.InvariantCulture, "service {0} is stopped, will start it", new object[] { serviceName }));
					serviceController.Start();
					flag = true;
					break;
				case ServiceControllerStatus.Running:
					this.Log.DebugTag(2458949U, string.Format(CultureInfo.InvariantCulture, "service {0} is Running, nothing to do ", new object[] { serviceName }));
					break;
				case ServiceControllerStatus.ContinuePending:
					this.Log.DebugTag(2458945U, string.Format(CultureInfo.InvariantCulture, "service {0} is ContinuePending", new object[] { serviceName }));
					break;
				case ServiceControllerStatus.PausePending:
					this.Log.DebugTag(2458947U, string.Format(CultureInfo.InvariantCulture, "service {0} is PausePending, will wait {1} for it to become paused", new object[] { serviceName, 180 }));
					serviceController.WaitForStatus(ServiceControllerStatus.Paused, timeSpan);
					this.Log.DebugTag(2458948U, string.Format(CultureInfo.InvariantCulture, "service {0} is paused, will continue it", new object[] { serviceName }));
					serviceController.Continue();
					flag = true;
					break;
				case ServiceControllerStatus.Paused:
					this.Log.DebugTag(2458946U, string.Format(CultureInfo.InvariantCulture, "service {0} is Paused, will continue it", new object[] { serviceName }));
					serviceController.Continue();
					flag = true;
					break;
				default:
					this.Log.ErrorTag(2458954U, string.Format(CultureInfo.InvariantCulture, "Service status {0} for server {1} is unknown", new object[] { serviceController.Status, serviceName }));
					throw new ArgumentException();
				}
				this.Log.DebugTag(2458955U, string.Format(CultureInfo.InvariantCulture, "starting service {0} (it may already be started)", new object[] { serviceName }));
				serviceController.WaitForStatus(ServiceControllerStatus.Running, timeSpan);
			}
			catch (Exception ex)
			{
				this.Log.ErrorTag(2458956U, string.Format(CultureInfo.InvariantCulture, "An exception was encountered when trying to start service {0}, {1}", new object[] { serviceName, ex }));
				flag = false;
				throw;
			}
			finally
			{
				if (serviceController != null)
				{
					serviceController.Dispose();
				}
				this.Log.DebugTag(2458957U, string.Format(CultureInfo.InvariantCulture, "Leaving StartService", new object[0]));
			}
			return flag;
		}

		// Token: 0x0601DEFF RID: 122623 RVA: 0x00A54324 File Offset: 0x00A52524
		public bool StopService(string serviceName)
		{
			this.Log.DebugTag(2458958U, string.Format(CultureInfo.InvariantCulture, "Entering StopService", new object[0]));
			ServiceController serviceController = null;
			bool flag = false;
			if (serviceName == null || serviceName.Length == 0)
			{
				this.Log.DebugTag(2458959U, string.Format(CultureInfo.InvariantCulture, "Must have a serviceName", new object[0]));
				throw new ArgumentNullException("serviceName");
			}
			try
			{
				serviceController = new ServiceController(serviceName);
				TimeSpan timeSpan = new TimeSpan(0, 0, 180);
				this.Log.DebugTag(2458960U, string.Format(CultureInfo.InvariantCulture, "Trying to stop service {0} and waiting {1} sec to do so", new object[] { serviceName, 180 }));
				switch (serviceController.Status)
				{
				case ServiceControllerStatus.Stopped:
					this.Log.DebugTag(2458966U, string.Format(CultureInfo.InvariantCulture, "service {0} is already Stopped", new object[] { serviceName }));
					break;
				case ServiceControllerStatus.StartPending:
					this.Log.DebugTag(2458965U, string.Format(CultureInfo.InvariantCulture, "service {0} is StartPending, so will wait for it to start, then will stop it", new object[] { serviceName }));
					serviceController.WaitForStatus(ServiceControllerStatus.Running, timeSpan);
					serviceController.Stop();
					flag = true;
					break;
				case ServiceControllerStatus.StopPending:
					this.Log.DebugTag(2458967U, string.Format(CultureInfo.InvariantCulture, "service {0} is StopPending", new object[] { serviceName }));
					break;
				case ServiceControllerStatus.Running:
					this.Log.DebugTag(2458964U, string.Format(CultureInfo.InvariantCulture, "service {0} is Running, so will stop it", new object[] { serviceName }));
					serviceController.Stop();
					flag = true;
					break;
				case ServiceControllerStatus.ContinuePending:
					this.Log.DebugTag(2458961U, string.Format(CultureInfo.InvariantCulture, "service {0} is ContinuePending, will wait until it is started, then stop it", new object[] { serviceName }));
					serviceController.WaitForStatus(ServiceControllerStatus.Running, timeSpan);
					serviceController.Stop();
					flag = true;
					break;
				case ServiceControllerStatus.PausePending:
					this.Log.DebugTag(2458963U, string.Format(CultureInfo.InvariantCulture, "service {0} is PausePending, will wait for it to get out of a pending state and stop it", new object[] { serviceName }));
					serviceController.WaitForStatus(ServiceControllerStatus.Paused, timeSpan);
					serviceController.Stop();
					flag = true;
					break;
				case ServiceControllerStatus.Paused:
					this.Log.DebugTag(2458962U, string.Format(CultureInfo.InvariantCulture, "service {0} is Paused, will try to stop it now", new object[] { serviceName }));
					serviceController.Stop();
					flag = true;
					break;
				default:
					this.Log.ErrorTag(2458968U, string.Format(CultureInfo.InvariantCulture, "Service status {0} for server {1} is unknown", new object[] { serviceController.Status, serviceName }));
					throw new ArgumentException();
				}
				this.Log.DebugTag(2458969U, string.Format(CultureInfo.InvariantCulture, "stopping service {0} (it may already be stopped)", new object[] { serviceName }));
				serviceController.WaitForStatus(ServiceControllerStatus.Stopped, timeSpan);
			}
			catch (Exception ex)
			{
				this.Log.ErrorTag(2458970U, string.Format(CultureInfo.InvariantCulture, "An exception was encountered when trying to stop service {0}, {1}", new object[] { serviceName, ex }));
				flag = false;
				throw;
			}
			finally
			{
				if (serviceController != null)
				{
					serviceController.Dispose();
				}
				this.Log.DebugTag(2458971U, string.Format(CultureInfo.InvariantCulture, "Leaving StopService", new object[0]));
			}
			return flag;
		}

		// Token: 0x0601DF00 RID: 122624 RVA: 0x00A546D0 File Offset: 0x00A528D0
		private void GrantIdentityDatabaseAccess(SqlConnectionStringBuilder scsb)
		{
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(scsb.ToString());
			sqlConnectionStringBuilder.InitialCatalog = "master";
			this.GrantServerAccess(sqlConnectionStringBuilder, securityIdentifier, "dbcreator");
			this.GrantServerAccess(sqlConnectionStringBuilder, securityIdentifier, "securityadmin");
		}

		// Token: 0x0601DF01 RID: 122625 RVA: 0x00A54718 File Offset: 0x00A52918
		private SqlParameter BindSidParameter(SqlCommand cmd, SecurityIdentifier sid)
		{
			if (null == sid)
			{
				throw new ArgumentNullException("sid");
			}
			int num = 0;
			if (sid != null)
			{
				num = sid.BinaryLength;
			}
			SqlParameter sqlParameter = cmd.Parameters.Add("@sid", SqlDbType.VarBinary, num);
			byte[] array = new byte[num];
			sid.GetBinaryForm(array, 0);
			sqlParameter.Value = array;
			return sqlParameter;
		}

		// Token: 0x0601DF02 RID: 122626 RVA: 0x00A54778 File Offset: 0x00A52978
		private SqlCommand GetBasicSecurityCommand()
		{
			return new SqlCommand
			{
				CommandType = CommandType.Text,
				CommandText = "declare @user_name sysname select @user_name = SUSER_SNAME(@sid) "
			};
		}

		// Token: 0x0601DF03 RID: 122627 RVA: 0x00A547A0 File Offset: 0x00A529A0
		private void GrantServerAccess(SqlConnectionStringBuilder scsb, SecurityIdentifier sid, string role)
		{
			if (role == null)
			{
				throw new ArgumentNullException("role");
			}
			SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(scsb);
			using (SqlCommand basicSecurityCommand = this.GetBasicSecurityCommand())
			{
				SqlCommand sqlCommand = basicSecurityCommand;
				sqlCommand.CommandText += "if (@user_name is not null) exec sp_addsrvrolemember @user_name, @role ";
				this.BindSidParameter(basicSecurityCommand, sid);
				SqlParameter sqlParameter = basicSecurityCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
				sqlParameter.Value = role;
				try
				{
					wyukonSafeSqlSession.ExecuteNonQuery(basicSecurityCommand);
				}
				catch (Exception ex)
				{
					string text;
					try
					{
						text = sid.Translate(typeof(NTAccount)).Value;
					}
					catch
					{
						text = sid.Value;
					}
					this.Log.ErrorTag(2458972U, string.Format(CultureInfo.InvariantCulture, "An error occured while trying to add the user {0} to the {1} role on the sql server, {2}.  This may be expected if the caller does not have permission to perform this operation in sql server.  Some features such as content database creation and credential management may not work until this user is manually added to these roles.   The following information was provided with this error: {3}", new object[] { text, role, scsb.DataSource, ex }));
				}
			}
		}

		// Token: 0x04019062 RID: 102498
		private const int WyukonToSqlExpressSizeLimitInMB = 4096;

		// Token: 0x04019063 RID: 102499
		private const int MaxServiceWaitSeconds = 180;

		// Token: 0x04019064 RID: 102500
		private const string ConfigDbConnectionStringRegKey = "dsn";

		// Token: 0x04019065 RID: 102501
		private const string SqlServicePrefix = "mssql$";

		// Token: 0x04019066 RID: 102502
		private const string W3wpServiceName = "w3svc";

		// Token: 0x04019067 RID: 102503
		private const string MasterDb = "master";

		// Token: 0x04019068 RID: 102504
		private const int TimeOutAttachDatabase = 86400;

		// Token: 0x04019069 RID: 102505
		private const int TimeOutDatabaseOffline = 150;

		// Token: 0x0401906A RID: 102506
		private const string WYukonServiceName = "MSSQL$MICROSOFT##SSEE";

		// Token: 0x0401906B RID: 102507
		private const string SqlExpressInstanceName = "SharePoint";

		// Token: 0x0401906C RID: 102508
		private SPLog m_log;

		// Token: 0x0401906D RID: 102509
		private bool m_dataSourceMigrated;

		// Token: 0x02003059 RID: 12377
		private class DatabaseInfo
		{
			// Token: 0x0601DF04 RID: 122628 RVA: 0x00A548B0 File Offset: 0x00A52AB0
			private bool FixDBACL(string path)
			{
				bool flag = false;
				this.Log.DebugTag(2458756U, string.Format(CultureInfo.InvariantCulture, "Fixing ACL on {0}", new object[] { path }));
				FileInfo fileInfo = new FileInfo(path);
				if (fileInfo.Exists)
				{
					DirectoryInfo directory = fileInfo.Directory;
					DirectorySecurity directorySecurity = directory.GetAccessControl();
					if (!directorySecurity.AreAccessRulesCanonical)
					{
						directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl<DirectorySecurity>(directorySecurity);
					}
					directorySecurity.SetAccessRuleProtection(true, false);
					directorySecurity.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					directorySecurity.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					directorySecurity.SetAccessRule(new FileSystemAccessRule(WindowsIdentity.GetCurrent().User, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					directory.SetAccessControl(directorySecurity);
					FileSecurity fileSecurity = fileInfo.GetAccessControl();
					if (!fileSecurity.AreAccessRulesCanonical)
					{
						fileSecurity = SPProvisioningAssistant.CreateDuplicateAcl<FileSecurity>(fileSecurity);
					}
					fileSecurity.SetAccessRuleProtection(true, false);
					fileSecurity.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
					fileSecurity.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
					fileSecurity.SetAccessRule(new FileSystemAccessRule(WindowsIdentity.GetCurrent().User, FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
					fileInfo.SetAccessControl(fileSecurity);
					flag = true;
				}
				this.Log.DebugTag(2458757U, string.Format(CultureInfo.InvariantCulture, "Fixed ACL on {0}, with ret code = {1}", new object[] { path, flag }));
				return flag;
			}

			// Token: 0x0601DF05 RID: 122629 RVA: 0x00A54A3C File Offset: 0x00A52C3C
			private void DetachDatabase(SqlConnectionStringBuilder scsb)
			{
				this.Log.DebugTag(2458758U, string.Format(CultureInfo.InvariantCulture, "Entering DetachDatabase {0}.", new object[] { this.m_databaseName }));
				string text = "sp_detach_db";
				scsb.InitialCatalog = "master";
				SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(scsb);
				int num;
				try
				{
					using (SqlCommand sqlCommand = new SqlCommand(text))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 128);
						sqlParameter.Value = this.m_databaseName;
						SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@skipchecks", SqlDbType.NVarChar, 10);
						sqlParameter2.Value = "True";
						SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
						sqlParameter3.Direction = ParameterDirection.ReturnValue;
						wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand);
						num = (int)sqlParameter3.Value;
					}
				}
				catch (SqlException ex)
				{
					this.Log.ErrorTag(2458759U, string.Format(CultureInfo.InvariantCulture, "Fail to detach database {0}, with exception {1}", new object[] { this.m_databaseName, ex }));
					throw;
				}
				if (num == 0)
				{
					this.Log.DebugTag(2458760U, string.Format(CultureInfo.InvariantCulture, "Successfully detach database {0}.", new object[] { this.m_databaseName }));
					this.Log.DebugTag(2458762U, string.Format(CultureInfo.InvariantCulture, "Leaving DetachDatabase {0}.", new object[] { this.m_databaseName }));
					return;
				}
				this.Log.ErrorTag(2458761U, string.Format(CultureInfo.InvariantCulture, "Failed detach database {0}.", new object[] { this.m_databaseName }));
				throw new SPUpgradeException(SPResource.GetString("DetachDatabaseError", new object[] { this.m_databaseName }));
			}

			// Token: 0x0601DF06 RID: 122630 RVA: 0x00A54C44 File Offset: 0x00A52E44
			private void OfflineDatabase(SqlConnectionStringBuilder scsb)
			{
				this.Log.DebugTag(2458763U, string.Format(CultureInfo.InvariantCulture, "Entering OfflineDatabase {0}.", new object[] { this.m_databaseName }));
				string text = "                \r\n                CHECKPOINT;\r\n                ALTER DATABASE {0} SET SINGLE_USER;\r\n                CHECKPOINT;\r\n                Alter Database {0} Set Offline with Rollback Immediate";
				scsb.InitialCatalog = "master";
				SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(scsb);
				string text2 = string.Format(CultureInfo.InvariantCulture, text, new object[] { SqlSession.QuoteIdentifier(this.m_databaseName) });
				try
				{
					SqlConnection.ClearAllPools();
				}
				catch (Exception ex)
				{
					this.Log.WarningTag(2458764U, string.Format(CultureInfo.InvariantCulture, "SqlConnection.ClearAllPools() failed with exception {0}. Will attempt to detach anyways...", new object[] { ex }));
				}
				try
				{
					using (SqlCommand sqlCommand = new SqlCommand(text2))
					{
						sqlCommand.CommandTimeout = 150;
						wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand);
					}
				}
				catch (SqlException ex2)
				{
					this.Log.WarningTag(2458765U, string.Format(CultureInfo.InvariantCulture, "Fail to make database {0} offline, with exception {1}. Will attempt to detach anyways...", new object[] { this.m_databaseName, ex2 }));
				}
				this.Log.DebugTag(2458766U, string.Format(CultureInfo.InvariantCulture, "Leaving OfflineDatabase {0}.", new object[] { this.m_databaseName }));
			}

			// Token: 0x0601DF07 RID: 122631 RVA: 0x00A54DC0 File Offset: 0x00A52FC0
			private void AttachDatabase(SqlConnectionStringBuilder scsb)
			{
				this.Log.DebugTag(2458767U, string.Format(CultureInfo.InvariantCulture, "Entering AttachDatabase {0}", new object[] { this.m_databaseName }));
				int num = 0;
				int num2 = 0;
				int num3 = 5;
				int num4 = 5;
				for (int i = 0; i < this.m_databaseFiles.Count; i++)
				{
					if (!this.FixDBACL((string)this.m_databaseFiles[i]))
					{
						this.Log.ErrorTag(2458768U, string.Format(CultureInfo.InvariantCulture, "Failed attach database {0} because the ACL could not be set properly.", new object[] { this.m_databaseName }));
						throw new SPUpgradeException(SPResource.GetString("FixDBAclError", new object[] { (string)this.m_databaseFiles[i] }));
					}
				}
				string text = "sp_attach_db";
				scsb.InitialCatalog = "master";
				SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(scsb);
				try
				{
					IL_00F2:
					using (SqlCommand sqlCommand = new SqlCommand(text))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						sqlCommand.CommandTimeout = 86400;
						SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 128);
						sqlParameter.Value = this.m_databaseName;
						for (int j = 1; j <= this.m_databaseFiles.Count; j++)
						{
							SqlParameter sqlParameter2 = sqlCommand.Parameters.Add(string.Format(CultureInfo.InvariantCulture, "@filename{0}", new object[] { j }), SqlDbType.NVarChar, 250);
							sqlParameter2.Value = (string)this.m_databaseFiles[j - 1];
						}
						SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
						sqlParameter3.Direction = ParameterDirection.ReturnValue;
						wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand);
						num = (int)sqlParameter3.Value;
					}
				}
				catch (SqlException ex)
				{
					this.Log.DebugTag(2458769U, string.Format(CultureInfo.InvariantCulture, "Fail to attach database {0}, with exception {1}", new object[] { this.m_databaseName, ex }));
					num2++;
					if (num2 >= num3)
					{
						this.Log.ErrorTag(2458770U, string.Format(CultureInfo.InvariantCulture, "Fail to attach database {0} after {1} retries. Manually attach this database and restart upgrade.", new object[] { this.m_databaseName, num2 }));
						throw;
					}
					this.Log.DebugTag(2458771U, string.Format(CultureInfo.InvariantCulture, "Sleep a {1} seconds and will retry attaching database {0}.", new object[] { this.m_databaseName, num4 }));
					Thread.Sleep(num4 * 1000);
					goto IL_00F2;
				}
				if (num == 0)
				{
					this.Log.DebugTag(2458772U, string.Format(CultureInfo.InvariantCulture, "Successfully attach database {0}.", new object[] { this.m_databaseName }));
					this.Log.DebugTag(2458774U, string.Format(CultureInfo.InvariantCulture, "Leaving AttachDatabase {0}", new object[] { this.m_databaseName }));
					return;
				}
				this.Log.DebugTag(2458773U, string.Format(CultureInfo.InvariantCulture, "Failed attac database {0}.", new object[] { this.m_databaseName }));
				throw new SPUpgradeException(SPResource.GetString("AttachDatabaseError", new object[] { this.m_databaseName }));
			}

			// Token: 0x0601DF08 RID: 122632 RVA: 0x00A55168 File Offset: 0x00A53368
			private void OnlineDatabase(SqlConnectionStringBuilder scsb)
			{
				this.Log.DebugTag(2458775U, string.Format(CultureInfo.InvariantCulture, "Entering OnlineDatabase {0}", new object[] { this.m_databaseName }));
				string text = "Alter Database {0} Set Online";
				this.Log.DebugTag(2458776U, string.Format(CultureInfo.InvariantCulture, "try to online database {0}.", new object[] { this.m_databaseName }));
				scsb.InitialCatalog = "master";
				SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(scsb);
				string text2 = string.Format(CultureInfo.InvariantCulture, text, new object[] { SqlSession.QuoteIdentifier(this.m_databaseName) });
				try
				{
					using (SqlCommand sqlCommand = new SqlCommand(text2))
					{
						wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand);
					}
				}
				catch (SqlException ex)
				{
					this.Log.ErrorTag(2458777U, string.Format(CultureInfo.InvariantCulture, "Fail to make database {0} on line, with exception {1}", new object[] { this.m_databaseName, ex }));
					throw new SPUpgradeException(SPResource.GetString("OnlineDatabaseError", new object[] { this.m_databaseName }), ex);
				}
				this.Log.DebugTag(2458778U, string.Format(CultureInfo.InvariantCulture, "Leaving OnlineDatabase {0}", new object[] { this.m_databaseName }));
			}

			// Token: 0x17009A01 RID: 39425
			// (get) Token: 0x0601DF09 RID: 122633 RVA: 0x00A552E8 File Offset: 0x00A534E8
			internal SPLog Log
			{
				get
				{
					if (this.m_log == null)
					{
						this.m_log = SPLog.GetInstance(base.GetType().Name);
					}
					return this.m_log;
				}
			}

			// Token: 0x0601DF0A RID: 122634 RVA: 0x00A5530E File Offset: 0x00A5350E
			public DatabaseInfo(string databaseName, bool isConfigDb)
			{
				this.m_databaseName = databaseName;
				this.m_isConfigDb = isConfigDb;
				this.m_wyukonMigrator = null;
			}

			// Token: 0x17009A02 RID: 39426
			// (get) Token: 0x0601DF0B RID: 122635 RVA: 0x00A5532B File Offset: 0x00A5352B
			internal string DatabaseName
			{
				get
				{
					return this.m_databaseName;
				}
			}

			// Token: 0x0601DF0C RID: 122636 RVA: 0x00A55334 File Offset: 0x00A53534
			internal void GetFilesList(SqlConnectionStringBuilder scsb)
			{
				this.Log.DebugTag(2458779U, string.Format(CultureInfo.InvariantCulture, "Entering GetFilesList", new object[0]));
				string text = "sp_helpfile";
				this.m_databaseFiles = new ArrayList();
				scsb.InitialCatalog = this.DatabaseName;
				SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(scsb);
				try
				{
					using (SqlCommand sqlCommand = new SqlCommand(text))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						using (SqlDataReader sqlDataReader = wyukonSafeSqlSession.ExecuteReader(sqlCommand))
						{
							while (sqlDataReader.Read())
							{
								string @string = sqlDataReader.GetString(2);
								this.Log.DebugTag(2458780U, string.Format(CultureInfo.InvariantCulture, "File {0} is associated with Database {1}.", new object[] { @string, this.DatabaseName }));
								FileInfo fileInfo = new FileInfo(@string);
								if (!fileInfo.Exists)
								{
									this.Log.ErrorTag(2458781U, string.Format(CultureInfo.InvariantCulture, "The file [{0}] for database {1} does not exist.", new object[] { @string, this.DatabaseName }));
									throw new InvalidOperationException();
								}
								this.m_databaseFiles.Add(@string);
							}
						}
					}
				}
				catch (Exception ex)
				{
					this.Log.ErrorTag(2458782U, string.Format(CultureInfo.InvariantCulture, "Fail to get files list for database {0}, with exception {1}", new object[]
					{
						this.DatabaseName,
						ex.ToString()
					}));
					throw;
				}
				this.Log.DebugTag(2458783U, string.Format(CultureInfo.InvariantCulture, "Leaving GetFilesList", new object[0]));
			}

			// Token: 0x0601DF0D RID: 122637 RVA: 0x00A554FC File Offset: 0x00A536FC
			internal void Move(SqlConnectionStringBuilder scsbOld, SqlConnectionStringBuilder scsbNew)
			{
				this.Log.DebugTag(2458784U, string.Format(CultureInfo.InvariantCulture, "Entering DatabaseInfo.Move()", new object[0]));
				try
				{
					this.OfflineDatabase(scsbOld);
					this.DetachDatabase(scsbOld);
				}
				catch (Exception ex)
				{
					throw new SPUpgradeException(SPResource.GetString("DBMigrateDetachDbError", new object[] { this.DatabaseName, scsbOld.DataSource }), ex);
				}
				try
				{
					this.AttachDatabase(scsbNew);
					this.OnlineDatabase(scsbNew);
				}
				catch (Exception ex2)
				{
					throw new SPUpgradeException(SPResource.GetString("DBMigrateAttachDbError", new object[] { this.DatabaseName, scsbOld.DataSource, scsbNew.DataSource }), ex2);
				}
				Thread.Sleep(2000);
				this.Log.DebugTag(2458785U, string.Format(CultureInfo.InvariantCulture, "Leaving DatabaseInfo.Move()", new object[0]));
			}

			// Token: 0x0601DF0E RID: 122638 RVA: 0x00A555FC File Offset: 0x00A537FC
			internal bool ValidateExists(SqlSession session)
			{
				this.Log.DebugTag(2458786U, string.Format(CultureInfo.InvariantCulture, "Entering ValidateExists", new object[0]));
				bool flag = false;
				using (SqlCommand sqlCommand = new SqlCommand("select @dbid = db_id(@databaseName)"))
				{
					sqlCommand.CommandType = CommandType.Text;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbid", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.Output;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@databaseName", SqlDbType.NVarChar, 128);
					sqlParameter2.Value = this.DatabaseName;
					session.ExecuteNonQuery(sqlCommand);
					flag = DBNull.Value != sqlParameter.Value;
					this.Log.DebugTag(2458787U, string.Format(CultureInfo.InvariantCulture, "Leaving ValidateExists: {0}", new object[] { flag }));
				}
				return flag;
			}

			// Token: 0x0601DF0F RID: 122639 RVA: 0x00A556E8 File Offset: 0x00A538E8
			internal bool DatabaseTableWithColumnExists(SqlSession session, string table, string column)
			{
				this.Log.DebugTag(2458816U, string.Format(CultureInfo.InvariantCulture, "Entering DatabaseTableWithColumnExists", new object[0]));
				bool flag = false;
				if (string.IsNullOrEmpty(table))
				{
					throw new ArgumentNullException("table");
				}
				if (string.IsNullOrEmpty(column))
				{
					throw new ArgumentNullException("column");
				}
				string text = "\r\n                SELECT \r\n                    @ObjectId=O.id \r\n                FROM \r\n                    {0}..sysobjects AS O\r\n                JOIN \r\n                    {0}..syscolumns AS C\r\n                ON \r\n                    O.id = C.id \r\n                WHERE \r\n                    O.name=@table AND C.name = @column \r\n                COLLATE Latin1_General_CI_AS_KS_WS\r\n                ";
				string text2 = string.Format(CultureInfo.InvariantCulture, text, new object[] { SqlSession.QuoteIdentifier(this.DatabaseName) });
				using (SqlCommand sqlCommand = new SqlCommand(text2))
				{
					sqlCommand.CommandType = CommandType.Text;
					SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("@table", table);
					sqlParameter.Direction = ParameterDirection.Input;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.AddWithValue("@column", column);
					sqlParameter2.Direction = ParameterDirection.Input;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@ObjectId", SqlDbType.Int);
					sqlParameter3.Direction = ParameterDirection.Output;
					session.ExecuteNonQuery(sqlCommand);
					if (sqlParameter3.Value == DBNull.Value)
					{
						this.Log.DebugTag(2458817U, string.Format(CultureInfo.InvariantCulture, "Table {0} with column {1} does not exist", new object[] { table, column }));
						flag = false;
					}
					else
					{
						this.Log.DebugTag(2458818U, string.Format(CultureInfo.InvariantCulture, "Table {0} exists with column {1}", new object[] { table, column }));
						flag = true;
					}
				}
				this.Log.DebugTag(2458819U, string.Format(CultureInfo.InvariantCulture, "Leaving DatabaseTableWithColumnExists", new object[0]));
				return flag;
			}

			// Token: 0x0601DF10 RID: 122640 RVA: 0x00A55890 File Offset: 0x00A53A90
			internal bool DatabaseUnderSizeLimit(SqlSession session, int mblimit)
			{
				this.Log.DebugTag(2458820U, string.Format(CultureInfo.InvariantCulture, "Entering DatabaseUnderSizeLimit", new object[0]));
				double num = 0.0;
				string text = string.Format(CultureInfo.InvariantCulture, "SELECT F.size FROM {0}..sysfiles AS F WHERE (F.status & 0x40)=0x00", new object[] { SqlSession.QuoteIdentifier(this.DatabaseName) });
				try
				{
					SPDataSourceMigratorUtilitiesForTasks.ShrinkDatabase(session, this.DatabaseName);
				}
				catch (SPDataSourceMigratorException ex)
				{
					this.Log.WarningTag(2458821U, string.Format(CultureInfo.InvariantCulture, "Cannot shrink db with exception {0}", new object[] { ex }));
				}
				using (SqlCommand sqlCommand = new SqlCommand(text))
				{
					sqlCommand.CommandType = CommandType.Text;
					using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							num += Convert.ToDouble(sqlDataReader.GetInt32(0)) * 0.0078125;
						}
					}
				}
				num *= 1.02;
				if (this.DatabaseTableWithColumnExists(session, "AllDocVersions", "size"))
				{
					long num2 = 0L;
					string text2 = string.Format(CultureInfo.InvariantCulture, "SELECT SUM(CAST (size AS BIGINT)) FROM {0}.[dbo].[AllDocVersions]", new object[] { SqlSession.QuoteIdentifier(this.DatabaseName) });
					this.Log.DebugTag(2458822U, "Database has AllDocVersions table. It should be a content db. Increasing the size as the size of AllDocVersions table");
					using (SqlCommand sqlCommand2 = new SqlCommand(text2))
					{
						sqlCommand2.CommandType = CommandType.Text;
						using (SqlDataReader sqlDataReader2 = session.ExecuteReader(sqlCommand2))
						{
							while (sqlDataReader2.Read())
							{
								if (!sqlDataReader2.IsDBNull(0))
								{
									num2 += sqlDataReader2.GetInt64(0);
								}
							}
						}
					}
					num += (double)(num2 >> 20);
				}
				this.Log.DebugTag(2458823U, string.Format(CultureInfo.InvariantCulture, "Database {0} has size of {1} MB. Limit is {2} MB.", new object[] { this.DatabaseName, num, mblimit }));
				this.Log.DebugTag(2458824U, string.Format(CultureInfo.InvariantCulture, "Leaving DatabaseUnderSizeLimit", new object[0]));
				return num <= (double)mblimit;
			}

			// Token: 0x17009A03 RID: 39427
			// (get) Token: 0x0601DF11 RID: 122641 RVA: 0x00A55B08 File Offset: 0x00A53D08
			internal bool IsConfigDb
			{
				get
				{
					return this.m_isConfigDb;
				}
			}

			// Token: 0x0601DF12 RID: 122642 RVA: 0x00A55B10 File Offset: 0x00A53D10
			internal void MigrateDatabase(ArrayList migratorsList)
			{
				SPDataSourceMigrator spdataSourceMigrator = new SPDataSourceMigrator();
				try
				{
					SPDataSourceMigratorLog.Destinations.ToSPLog = this.Log;
					migratorsList.Add(spdataSourceMigrator);
					spdataSourceMigrator.Migrate(this.m_wyukonMigrator);
					SPDataSourceMigratorLog.Destinations.ToSPLog = null;
				}
				catch (SPDataSourceMigratorException ex)
				{
					this.Log.ErrorTag(2458825U, string.Format(CultureInfo.InvariantCulture, "Failed to Migrate database, with exception {0}", new object[] { ex }));
					if (ex.DoNotAddIISRestartInfo)
					{
						throw new SPUpgradeException(ex.Message, ex);
					}
					throw new SPUpgradeException(WyukonToSqlExpress.AddIISMustBeRestarted(ex.Message), ex);
				}
			}

			// Token: 0x0601DF13 RID: 122643 RVA: 0x00A55BB8 File Offset: 0x00A53DB8
			internal void SetMigrator(SqlConnectionStringBuilder scsbOld, SqlConnectionStringBuilder scsbNew)
			{
				try
				{
					SPDataSourceMigratorLog.Destinations.ToSPLog = this.Log;
					SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(WyukonToSqlExpress.GetWYukonSafeConnectionString(scsbOld.ConnectionString));
					sqlConnectionStringBuilder["database"] = this.m_databaseName;
					SqlConnectionStringBuilder sqlConnectionStringBuilder2 = new SqlConnectionStringBuilder(WyukonToSqlExpress.GetWYukonSafeConnectionString(scsbNew.ConnectionString));
					sqlConnectionStringBuilder2["database"] = this.m_databaseName;
					this.m_wyukonMigrator = new SPWyukon2SqlExpMigrator(new Hashtable());
					this.m_wyukonMigrator.SourceConnectionString = sqlConnectionStringBuilder.ToString();
					this.m_wyukonMigrator.DestConnectionString = sqlConnectionStringBuilder2.ToString();
					if (!this.m_wyukonMigrator.Migrateable())
					{
						throw new SPUpgradeException(WyukonToSqlExpress.AddIISMustBeRestarted("MigrationNotPossible"));
					}
				}
				catch (SPDataSourceMigratorException ex)
				{
					this.Log.ErrorTag(2458826U, string.Format(CultureInfo.InvariantCulture, "Failed setting new migrator, with exception {0}", new object[] { ex }));
					throw new SPUpgradeException(WyukonToSqlExpress.AddIISMustBeRestarted(ex.Message), ex);
				}
				finally
				{
					SPDataSourceMigratorLog.Destinations.ToSPLog = null;
				}
			}

			// Token: 0x04019070 RID: 102512
			private string m_databaseName;

			// Token: 0x04019071 RID: 102513
			private ArrayList m_databaseFiles;

			// Token: 0x04019072 RID: 102514
			private bool m_isConfigDb;

			// Token: 0x04019073 RID: 102515
			internal SPWyukon2SqlExpMigrator m_wyukonMigrator;

			// Token: 0x04019074 RID: 102516
			private SPLog m_log;
		}

		// Token: 0x0200305A RID: 12378
		private class DatabaseInstanceInfo
		{
			// Token: 0x0601DF14 RID: 122644 RVA: 0x00A55CD4 File Offset: 0x00A53ED4
			public DatabaseInstanceInfo(string instanceName, Guid serviceInstanceId)
			{
				this.m_instanceName = instanceName;
				this.m_serviceInstanceId = serviceInstanceId;
				this.m_databaseInfoList = new ArrayList();
				this.m_containsConfigDb = false;
				this.m_needsDataSourceMigration = false;
				this.m_forcedDatasourceMigration = false;
			}

			// Token: 0x17009A04 RID: 39428
			// (get) Token: 0x0601DF15 RID: 122645 RVA: 0x00A55D0A File Offset: 0x00A53F0A
			internal bool NeedsDataSourceMigration
			{
				get
				{
					return this.m_needsDataSourceMigration;
				}
			}

			// Token: 0x17009A05 RID: 39429
			// (get) Token: 0x0601DF16 RID: 122646 RVA: 0x00A55D12 File Offset: 0x00A53F12
			// (set) Token: 0x0601DF17 RID: 122647 RVA: 0x00A55D1A File Offset: 0x00A53F1A
			internal bool ForcedDatasourceMigration
			{
				get
				{
					return this.m_forcedDatasourceMigration;
				}
				set
				{
					this.m_forcedDatasourceMigration = value;
				}
			}

			// Token: 0x17009A06 RID: 39430
			// (get) Token: 0x0601DF18 RID: 122648 RVA: 0x00A55D23 File Offset: 0x00A53F23
			internal SPLog Log
			{
				get
				{
					if (this.m_log == null)
					{
						this.m_log = SPLog.GetInstance(base.GetType().Name);
					}
					return this.m_log;
				}
			}

			// Token: 0x17009A07 RID: 39431
			// (get) Token: 0x0601DF19 RID: 122649 RVA: 0x00A55D49 File Offset: 0x00A53F49
			// (set) Token: 0x0601DF1A RID: 122650 RVA: 0x00A55D51 File Offset: 0x00A53F51
			internal bool ContainsConfigDb
			{
				get
				{
					return this.m_containsConfigDb;
				}
				set
				{
					this.m_containsConfigDb = value;
				}
			}

			// Token: 0x17009A08 RID: 39432
			// (get) Token: 0x0601DF1B RID: 122651 RVA: 0x00A55D5A File Offset: 0x00A53F5A
			internal string InstanceName
			{
				get
				{
					return this.m_instanceName;
				}
			}

			// Token: 0x17009A09 RID: 39433
			// (get) Token: 0x0601DF1C RID: 122652 RVA: 0x00A55D62 File Offset: 0x00A53F62
			internal Guid ServiceInstanceId
			{
				get
				{
					return this.m_serviceInstanceId;
				}
			}

			// Token: 0x0601DF1D RID: 122653 RVA: 0x00A55D6A File Offset: 0x00A53F6A
			internal void AddDatabaseInfo(WyukonToSqlExpress.DatabaseInfo databaseInfo)
			{
				this.m_databaseInfoList.Add(databaseInfo);
			}

			// Token: 0x0601DF1E RID: 122654 RVA: 0x00A55D7C File Offset: 0x00A53F7C
			internal void ProcessDatabaseList(SqlConnectionStringBuilder oldConfigDbConnStringBuilder, string configDatabaseName)
			{
				this.Log.DebugTag(2458827U, string.Format(CultureInfo.InvariantCulture, "Entering ValidateAndFilterDatabaseList()", new object[0]));
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(oldConfigDbConnStringBuilder.ConnectionString);
				sqlConnectionStringBuilder.DataSource = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[]
				{
					Environment.MachineName,
					this.InstanceName
				});
				sqlConnectionStringBuilder.InitialCatalog = "master";
				this.Log.DebugTag(2458828U, string.Format(CultureInfo.InvariantCulture, "Processing instance with connection string: " + sqlConnectionStringBuilder.ConnectionString, new object[0]));
				ArrayList arrayList = new ArrayList();
				try
				{
					SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(sqlConnectionStringBuilder);
					foreach (object obj in this.m_databaseInfoList)
					{
						WyukonToSqlExpress.DatabaseInfo databaseInfo = (WyukonToSqlExpress.DatabaseInfo)obj;
						this.Log.DebugTag(2458829U, string.Format(CultureInfo.InvariantCulture, "Checking database {0}.", new object[] { databaseInfo.DatabaseName }));
						if (databaseInfo.IsConfigDb)
						{
							this.ContainsConfigDb = true;
						}
						if (!databaseInfo.ValidateExists(wyukonSafeSqlSession))
						{
							this.Log.WarningTag(2458830U, string.Format(CultureInfo.InvariantCulture, "Skiping database {0}: is registered in the config db but doesn't exist in SQL. This is most likely caused by a previously failed upgrade. Try manually attach this database and resume upgrade.", new object[] { databaseInfo.DatabaseName }));
						}
						else
						{
							if (!databaseInfo.DatabaseUnderSizeLimit(wyukonSafeSqlSession, 4096))
							{
								if (databaseInfo.IsConfigDb)
								{
									throw new SPUpgradeException(WyukonToSqlExpress.AddIISMustBeRestarted(SPResource.GetString("DatabaseTooLargeToBeMigrated", new object[] { databaseInfo.DatabaseName, 4096 })));
								}
								this.m_needsDataSourceMigration = true;
							}
							else if (this.ForcedDatasourceMigration)
							{
								this.Log.DebugTag(2458831U, "Datasource migration is forced!");
								this.m_needsDataSourceMigration = true;
							}
							this.Log.DebugTag(2458832U, string.Format(CultureInfo.InvariantCulture, "database {0} should be migrated.", new object[] { databaseInfo.DatabaseName }));
							arrayList.Add(databaseInfo);
						}
					}
					this.m_databaseInfoList = arrayList;
					foreach (object obj2 in this.m_databaseInfoList)
					{
						WyukonToSqlExpress.DatabaseInfo databaseInfo2 = (WyukonToSqlExpress.DatabaseInfo)obj2;
						databaseInfo2.GetFilesList(sqlConnectionStringBuilder);
					}
				}
				catch (SqlException ex)
				{
					this.Log.ErrorTag(2458833U, string.Format(CultureInfo.InvariantCulture, "Fail to get site related dbs list, with exception {0}", new object[] { ex }));
					throw;
				}
				this.Log.DebugTag(2458834U, string.Format(CultureInfo.InvariantCulture, "Leaving ValidateAndFilterDatabaseList()", new object[0]));
			}

			// Token: 0x0601DF1F RID: 122655 RVA: 0x00A560A0 File Offset: 0x00A542A0
			private void WaitForDatabase(SqlConnectionStringBuilder scsbConfig, string databaseName)
			{
				bool flag = false;
				int num = 0;
				int num2 = 60;
				int num3 = 5000;
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(scsbConfig.ToString());
				sqlConnectionStringBuilder.InitialCatalog = databaseName;
				string text = sqlConnectionStringBuilder.DataSource + "\\" + sqlConnectionStringBuilder.InitialCatalog;
				this.Log.DebugTag(2458835U, "Begining to wait for db " + text);
				SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(sqlConnectionStringBuilder);
				using (SqlCommand sqlCommand = new SqlCommand("SELECT SERVERPROPERTY('ProductVersion'), SERVERPROPERTY('Edition')"))
				{
					sqlCommand.CommandType = CommandType.Text;
					while (!flag && num < num2)
					{
						try
						{
							using (SqlDataReader sqlDataReader = wyukonSafeSqlSession.ExecuteReader(sqlCommand))
							{
								if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0) && !sqlDataReader.IsDBNull(1))
								{
									flag = true;
								}
							}
						}
						catch (SqlException ex)
						{
							this.Log.DebugTag(2458836U, string.Format(CultureInfo.InvariantCulture, "Sql Exception encountered trying connect to database {0}. Will retry after sleeping {1} milliseconds. {2}", new object[] { text, num3, ex.Message }));
						}
						num++;
						Thread.Sleep(num3);
					}
				}
				this.Log.DebugTag(2458837U, string.Format(CultureInfo.InvariantCulture, "Finished waiting for database {0} after {1} retries. Online = {2}", new object[] { text, num, flag }));
			}

			// Token: 0x0601DF20 RID: 122656 RVA: 0x00A56238 File Offset: 0x00A54438
			private void MoveDatabases(WyukonToSqlExpress parent, SqlConnectionStringBuilder scsbOldConfigDb, SqlConnectionStringBuilder scsbNew, bool configDbOnly)
			{
				this.Log.DebugTag(2458838U, string.Format(CultureInfo.InvariantCulture, "Entering DatabaseInstanceInfo.MoveDatabases()", new object[0]));
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(scsbOldConfigDb.ConnectionString);
				sqlConnectionStringBuilder.DataSource = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[]
				{
					Environment.MachineName,
					this.InstanceName
				});
				sqlConnectionStringBuilder.InitialCatalog = "master";
				this.Log.DebugTag(2458839U, string.Format(CultureInfo.InvariantCulture, "The connection string is: " + sqlConnectionStringBuilder.ConnectionString, new object[0]));
				ArrayList arrayList = new ArrayList();
				try
				{
					if (!configDbOnly && this.m_needsDataSourceMigration)
					{
						ulong num = 0UL;
						bool flag = false;
						ulong num2 = 0UL;
						foreach (object obj in this.m_databaseInfoList)
						{
							WyukonToSqlExpress.DatabaseInfo databaseInfo = (WyukonToSqlExpress.DatabaseInfo)obj;
							if (!databaseInfo.IsConfigDb)
							{
								databaseInfo.SetMigrator(sqlConnectionStringBuilder, scsbNew);
								if (!flag)
								{
									string text = SPDataSourceMigratorUtilitiesForTasks.SQLDataDir(databaseInfo.m_wyukonMigrator.DestSqlSessionSafe) + Path.DirectorySeparatorChar;
									flag = true;
									ulong num3;
									SPDataSourceMigrator.GetDiskFreeSpace(text, out num, out num3);
									num >>= 10;
								}
								uint num4 = SPDataSourceMigratorUtilitiesForTasks.DatabaseSize(databaseInfo.m_wyukonMigrator.SourceSqlSession, true);
								num2 += (ulong)num4;
								if ((ulong)num4 > num || (ulong)(num4 * 2U) > num)
								{
									this.Log.ErrorTag(2458840U, "There is not enough space for backup");
									throw new SPUpgradeException(WyukonToSqlExpress.AddIISMustBeRestarted(SPResource.GetString("NotEnoughDiskSize", new object[0])));
								}
							}
						}
						if (num2 > num)
						{
							this.Log.ErrorTag(2458841U, "There is not enough space for backup");
							throw new SPUpgradeException(WyukonToSqlExpress.AddIISMustBeRestarted(SPResource.GetString("NotEnoughDiskSize", new object[0])));
						}
					}
					string text2 = "mssql$" + this.InstanceName;
					bool flag2 = false;
					foreach (object obj2 in this.m_databaseInfoList)
					{
						WyukonToSqlExpress.DatabaseInfo databaseInfo2 = (WyukonToSqlExpress.DatabaseInfo)obj2;
						if (configDbOnly)
						{
							if (databaseInfo2.IsConfigDb)
							{
								databaseInfo2.Move(sqlConnectionStringBuilder, scsbNew);
							}
						}
						else if (!databaseInfo2.IsConfigDb)
						{
							if (this.m_needsDataSourceMigration)
							{
								if (flag2)
								{
									this.WaitForDatabase(sqlConnectionStringBuilder, databaseInfo2.DatabaseName);
								}
								databaseInfo2.MigrateDatabase(arrayList);
								parent.RestartService(text2);
								flag2 = true;
							}
							else
							{
								databaseInfo2.Move(sqlConnectionStringBuilder, scsbNew);
							}
						}
					}
					if (!flag2)
					{
						parent.RestartService(text2);
					}
					parent.GrantIdentityDatabaseAccess(scsbNew);
				}
				catch
				{
					this.UndoAllMigratedDatabases(arrayList);
					throw;
				}
				this.Log.DebugTag(2458842U, string.Format(CultureInfo.InvariantCulture, "Leaving DatabaseInstanceInfo.MoveDatabases()", new object[0]));
			}

			// Token: 0x0601DF21 RID: 122657 RVA: 0x00A56560 File Offset: 0x00A54760
			internal void UndoAllMigratedDatabases(ArrayList migratorsList)
			{
				this.Log.DebugTag(2458843U, "Undo all migrated databases.");
				for (int i = migratorsList.Count - 1; i >= 0; i--)
				{
					try
					{
						((SPDataSourceMigrator)migratorsList[i]).UndoAll();
					}
					catch (SPDataSourceMigratorException)
					{
						this.Log.ErrorTag(2458844U, "Cannot undo migrator.");
					}
					migratorsList.RemoveAt(i);
				}
				this.Log.DebugTag(2458845U, "All migrated databases are undone");
			}

			// Token: 0x0601DF22 RID: 122658 RVA: 0x00A565EC File Offset: 0x00A547EC
			internal void MoveDatabases(WyukonToSqlExpress parent, SqlConnectionStringBuilder scsbOldConfigDb, SqlConnectionStringBuilder scsbNew)
			{
				this.MoveDatabases(parent, scsbOldConfigDb, scsbNew, false);
			}

			// Token: 0x0601DF23 RID: 122659 RVA: 0x00A565F8 File Offset: 0x00A547F8
			internal void MoveConfigDb(WyukonToSqlExpress parent, SqlConnectionStringBuilder scsbOldConfigDb, SqlConnectionStringBuilder scsbNew)
			{
				this.MoveDatabases(parent, scsbOldConfigDb, scsbNew, true);
			}

			// Token: 0x04019075 RID: 102517
			private string m_instanceName;

			// Token: 0x04019076 RID: 102518
			private Guid m_serviceInstanceId;

			// Token: 0x04019077 RID: 102519
			private ArrayList m_databaseInfoList;

			// Token: 0x04019078 RID: 102520
			private bool m_containsConfigDb;

			// Token: 0x04019079 RID: 102521
			private bool m_needsDataSourceMigration;

			// Token: 0x0401907A RID: 102522
			private bool m_forcedDatasourceMigration;

			// Token: 0x0401907B RID: 102523
			private SPLog m_log;
		}
	}
}
