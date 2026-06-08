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

namespace Microsoft.SharePoint.Upgrade;

internal class WyukonToSqlExpress
{
	private class DatabaseInfo
	{
		private string m_databaseName;

		private ArrayList m_databaseFiles;

		private bool m_isConfigDb;

		internal SPWyukon2SqlExpMigrator m_wyukonMigrator;

		private SPLog m_log;

		internal SPLog Log
		{
			get
			{
				if (m_log == null)
				{
					m_log = SPLog.GetInstance(GetType().Name);
				}
				return m_log;
			}
		}

		internal string DatabaseName => m_databaseName;

		internal bool IsConfigDb => m_isConfigDb;

		private bool FixDBACL(string path)
		{
			bool flag = false;
			Log.DebugTag(2458756u, string.Format(CultureInfo.InvariantCulture, "Fixing ACL on {0}", new object[1] { path }));
			FileInfo fileInfo = new FileInfo(path);
			if (fileInfo.Exists)
			{
				DirectoryInfo directory = fileInfo.Directory;
				DirectorySecurity directorySecurity = directory.GetAccessControl();
				if (!directorySecurity.AreAccessRulesCanonical)
				{
					directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl(directorySecurity);
				}
				directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
				directorySecurity.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				directorySecurity.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				directorySecurity.SetAccessRule(new FileSystemAccessRule(WindowsIdentity.GetCurrent().User, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				directory.SetAccessControl(directorySecurity);
				FileSecurity fileSecurity = fileInfo.GetAccessControl();
				if (!fileSecurity.AreAccessRulesCanonical)
				{
					fileSecurity = SPProvisioningAssistant.CreateDuplicateAcl(fileSecurity);
				}
				fileSecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
				fileSecurity.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
				fileSecurity.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
				fileSecurity.SetAccessRule(new FileSystemAccessRule(WindowsIdentity.GetCurrent().User, FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
				fileInfo.SetAccessControl(fileSecurity);
				flag = true;
			}
			Log.DebugTag(2458757u, string.Format(CultureInfo.InvariantCulture, "Fixed ACL on {0}, with ret code = {1}", new object[2] { path, flag }));
			return flag;
		}

		private void DetachDatabase(SqlConnectionStringBuilder scsb)
		{
			Log.DebugTag(2458758u, string.Format(CultureInfo.InvariantCulture, "Entering DetachDatabase {0}.", new object[1] { m_databaseName }));
			string cmdText = "sp_detach_db";
			scsb.InitialCatalog = "master";
			SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(scsb);
			int num;
			try
			{
				using SqlCommand sqlCommand = new SqlCommand(cmdText);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 128);
				sqlParameter.Value = m_databaseName;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@skipchecks", SqlDbType.NVarChar, 10);
				sqlParameter2.Value = "True";
				SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter3.Direction = ParameterDirection.ReturnValue;
				wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand);
				num = (int)sqlParameter3.Value;
			}
			catch (SqlException ex)
			{
				Log.ErrorTag(2458759u, string.Format(CultureInfo.InvariantCulture, "Fail to detach database {0}, with exception {1}", new object[2] { m_databaseName, ex }));
				throw;
			}
			if (num == 0)
			{
				Log.DebugTag(2458760u, string.Format(CultureInfo.InvariantCulture, "Successfully detach database {0}.", new object[1] { m_databaseName }));
				Log.DebugTag(2458762u, string.Format(CultureInfo.InvariantCulture, "Leaving DetachDatabase {0}.", new object[1] { m_databaseName }));
				return;
			}
			Log.ErrorTag(2458761u, string.Format(CultureInfo.InvariantCulture, "Failed detach database {0}.", new object[1] { m_databaseName }));
			throw new SPUpgradeException(SPResource.GetString("DetachDatabaseError", m_databaseName));
		}

		private void OfflineDatabase(SqlConnectionStringBuilder scsb)
		{
			Log.DebugTag(2458763u, string.Format(CultureInfo.InvariantCulture, "Entering OfflineDatabase {0}.", new object[1] { m_databaseName }));
			string format = "                \r\n                CHECKPOINT;\r\n                ALTER DATABASE {0} SET SINGLE_USER;\r\n                CHECKPOINT;\r\n                Alter Database {0} Set Offline with Rollback Immediate";
			scsb.InitialCatalog = "master";
			SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(scsb);
			string cmdText = string.Format(CultureInfo.InvariantCulture, format, new object[1] { SqlSession.QuoteIdentifier(m_databaseName) });
			try
			{
				SqlConnection.ClearAllPools();
			}
			catch (Exception ex)
			{
				Log.WarningTag(2458764u, string.Format(CultureInfo.InvariantCulture, "SqlConnection.ClearAllPools() failed with exception {0}. Will attempt to detach anyways...", new object[1] { ex }));
			}
			try
			{
				using SqlCommand sqlCommand = new SqlCommand(cmdText);
				sqlCommand.CommandTimeout = 150;
				wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException ex2)
			{
				Log.WarningTag(2458765u, string.Format(CultureInfo.InvariantCulture, "Fail to make database {0} offline, with exception {1}. Will attempt to detach anyways...", new object[2] { m_databaseName, ex2 }));
			}
			Log.DebugTag(2458766u, string.Format(CultureInfo.InvariantCulture, "Leaving OfflineDatabase {0}.", new object[1] { m_databaseName }));
		}

		private void AttachDatabase(SqlConnectionStringBuilder scsb)
		{
			Log.DebugTag(2458767u, string.Format(CultureInfo.InvariantCulture, "Entering AttachDatabase {0}", new object[1] { m_databaseName }));
			int num = 0;
			int num2 = 0;
			int num3 = 5;
			int num4 = 5;
			for (int i = 0; i < m_databaseFiles.Count; i++)
			{
				if (!FixDBACL((string)m_databaseFiles[i]))
				{
					Log.ErrorTag(2458768u, string.Format(CultureInfo.InvariantCulture, "Failed attach database {0} because the ACL could not be set properly.", new object[1] { m_databaseName }));
					throw new SPUpgradeException(SPResource.GetString("FixDBAclError", (string)m_databaseFiles[i]));
				}
			}
			string cmdText = "sp_attach_db";
			scsb.InitialCatalog = "master";
			SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(scsb);
			while (true)
			{
				try
				{
					using SqlCommand sqlCommand = new SqlCommand(cmdText);
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = 86400;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 128);
					sqlParameter.Value = m_databaseName;
					for (int j = 1; j <= m_databaseFiles.Count; j++)
					{
						SqlParameter sqlParameter2 = sqlCommand.Parameters.Add(string.Format(CultureInfo.InvariantCulture, "@filename{0}", new object[1] { j }), SqlDbType.NVarChar, 250);
						sqlParameter2.Value = (string)m_databaseFiles[j - 1];
					}
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter3.Direction = ParameterDirection.ReturnValue;
					wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand);
					num = (int)sqlParameter3.Value;
				}
				catch (SqlException ex)
				{
					Log.DebugTag(2458769u, string.Format(CultureInfo.InvariantCulture, "Fail to attach database {0}, with exception {1}", new object[2] { m_databaseName, ex }));
					num2++;
					if (num2 >= num3)
					{
						Log.ErrorTag(2458770u, string.Format(CultureInfo.InvariantCulture, "Fail to attach database {0} after {1} retries. Manually attach this database and restart upgrade.", new object[2] { m_databaseName, num2 }));
						throw;
					}
					Log.DebugTag(2458771u, string.Format(CultureInfo.InvariantCulture, "Sleep a {1} seconds and will retry attaching database {0}.", new object[2] { m_databaseName, num4 }));
					Thread.Sleep(num4 * 1000);
					continue;
				}
				break;
			}
			if (num == 0)
			{
				Log.DebugTag(2458772u, string.Format(CultureInfo.InvariantCulture, "Successfully attach database {0}.", new object[1] { m_databaseName }));
				Log.DebugTag(2458774u, string.Format(CultureInfo.InvariantCulture, "Leaving AttachDatabase {0}", new object[1] { m_databaseName }));
				return;
			}
			Log.DebugTag(2458773u, string.Format(CultureInfo.InvariantCulture, "Failed attac database {0}.", new object[1] { m_databaseName }));
			throw new SPUpgradeException(SPResource.GetString("AttachDatabaseError", m_databaseName));
		}

		private void OnlineDatabase(SqlConnectionStringBuilder scsb)
		{
			Log.DebugTag(2458775u, string.Format(CultureInfo.InvariantCulture, "Entering OnlineDatabase {0}", new object[1] { m_databaseName }));
			string format = "Alter Database {0} Set Online";
			Log.DebugTag(2458776u, string.Format(CultureInfo.InvariantCulture, "try to online database {0}.", new object[1] { m_databaseName }));
			scsb.InitialCatalog = "master";
			SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(scsb);
			string cmdText = string.Format(CultureInfo.InvariantCulture, format, new object[1] { SqlSession.QuoteIdentifier(m_databaseName) });
			try
			{
				using SqlCommand command = new SqlCommand(cmdText);
				wyukonSafeSqlSession.ExecuteNonQuery(command);
			}
			catch (SqlException ex)
			{
				Log.ErrorTag(2458777u, string.Format(CultureInfo.InvariantCulture, "Fail to make database {0} on line, with exception {1}", new object[2] { m_databaseName, ex }));
				throw new SPUpgradeException(SPResource.GetString("OnlineDatabaseError", m_databaseName), ex);
			}
			Log.DebugTag(2458778u, string.Format(CultureInfo.InvariantCulture, "Leaving OnlineDatabase {0}", new object[1] { m_databaseName }));
		}

		public DatabaseInfo(string databaseName, bool isConfigDb)
		{
			m_databaseName = databaseName;
			m_isConfigDb = isConfigDb;
			m_wyukonMigrator = null;
		}

		internal void GetFilesList(SqlConnectionStringBuilder scsb)
		{
			Log.DebugTag(2458779u, string.Format(CultureInfo.InvariantCulture, "Entering GetFilesList"));
			string cmdText = "sp_helpfile";
			m_databaseFiles = new ArrayList();
			scsb.InitialCatalog = DatabaseName;
			SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(scsb);
			try
			{
				using SqlCommand sqlCommand = new SqlCommand(cmdText);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				using SqlDataReader sqlDataReader = wyukonSafeSqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					string text = sqlDataReader.GetString(2);
					Log.DebugTag(2458780u, string.Format(CultureInfo.InvariantCulture, "File {0} is associated with Database {1}.", new object[2] { text, DatabaseName }));
					FileInfo fileInfo = new FileInfo(text);
					if (!fileInfo.Exists)
					{
						Log.ErrorTag(2458781u, string.Format(CultureInfo.InvariantCulture, "The file [{0}] for database {1} does not exist.", new object[2] { text, DatabaseName }));
						throw new InvalidOperationException();
					}
					m_databaseFiles.Add(text);
				}
			}
			catch (Exception ex)
			{
				Log.ErrorTag(2458782u, string.Format(CultureInfo.InvariantCulture, "Fail to get files list for database {0}, with exception {1}", new object[2]
				{
					DatabaseName,
					ex.ToString()
				}));
				throw;
			}
			Log.DebugTag(2458783u, string.Format(CultureInfo.InvariantCulture, "Leaving GetFilesList"));
		}

		internal void Move(SqlConnectionStringBuilder scsbOld, SqlConnectionStringBuilder scsbNew)
		{
			Log.DebugTag(2458784u, string.Format(CultureInfo.InvariantCulture, "Entering DatabaseInfo.Move()"));
			try
			{
				OfflineDatabase(scsbOld);
				DetachDatabase(scsbOld);
			}
			catch (Exception rootCause)
			{
				throw new SPUpgradeException(SPResource.GetString("DBMigrateDetachDbError", DatabaseName, scsbOld.DataSource), rootCause);
			}
			try
			{
				AttachDatabase(scsbNew);
				OnlineDatabase(scsbNew);
			}
			catch (Exception rootCause2)
			{
				throw new SPUpgradeException(SPResource.GetString("DBMigrateAttachDbError", DatabaseName, scsbOld.DataSource, scsbNew.DataSource), rootCause2);
			}
			Thread.Sleep(2000);
			Log.DebugTag(2458785u, string.Format(CultureInfo.InvariantCulture, "Leaving DatabaseInfo.Move()"));
		}

		internal bool ValidateExists(SqlSession session)
		{
			Log.DebugTag(2458786u, string.Format(CultureInfo.InvariantCulture, "Entering ValidateExists"));
			bool flag = false;
			using SqlCommand sqlCommand = new SqlCommand("select @dbid = db_id(@databaseName)");
			sqlCommand.CommandType = CommandType.Text;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbid", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@databaseName", SqlDbType.NVarChar, 128);
			sqlParameter2.Value = DatabaseName;
			session.ExecuteNonQuery(sqlCommand);
			flag = DBNull.Value != sqlParameter.Value;
			Log.DebugTag(2458787u, string.Format(CultureInfo.InvariantCulture, "Leaving ValidateExists: {0}", new object[1] { flag }));
			return flag;
		}

		internal bool DatabaseTableWithColumnExists(SqlSession session, string table, string column)
		{
			Log.DebugTag(2458816u, string.Format(CultureInfo.InvariantCulture, "Entering DatabaseTableWithColumnExists"));
			bool result = false;
			if (string.IsNullOrEmpty(table))
			{
				throw new ArgumentNullException("table");
			}
			if (string.IsNullOrEmpty(column))
			{
				throw new ArgumentNullException("column");
			}
			string format = "\r\n                SELECT \r\n                    @ObjectId=O.id \r\n                FROM \r\n                    {0}..sysobjects AS O\r\n                JOIN \r\n                    {0}..syscolumns AS C\r\n                ON \r\n                    O.id = C.id \r\n                WHERE \r\n                    O.name=@table AND C.name = @column \r\n                COLLATE Latin1_General_CI_AS_KS_WS\r\n                ";
			string cmdText = string.Format(CultureInfo.InvariantCulture, format, new object[1] { SqlSession.QuoteIdentifier(DatabaseName) });
			using (SqlCommand sqlCommand = new SqlCommand(cmdText))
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
					Log.DebugTag(2458817u, string.Format(CultureInfo.InvariantCulture, "Table {0} with column {1} does not exist", new object[2] { table, column }));
					result = false;
				}
				else
				{
					Log.DebugTag(2458818u, string.Format(CultureInfo.InvariantCulture, "Table {0} exists with column {1}", new object[2] { table, column }));
					result = true;
				}
			}
			Log.DebugTag(2458819u, string.Format(CultureInfo.InvariantCulture, "Leaving DatabaseTableWithColumnExists"));
			return result;
		}

		internal bool DatabaseUnderSizeLimit(SqlSession session, int mblimit)
		{
			Log.DebugTag(2458820u, string.Format(CultureInfo.InvariantCulture, "Entering DatabaseUnderSizeLimit"));
			double num = 0.0;
			string cmdText = string.Format(CultureInfo.InvariantCulture, "SELECT F.size FROM {0}..sysfiles AS F WHERE (F.status & 0x40)=0x00", new object[1] { SqlSession.QuoteIdentifier(DatabaseName) });
			try
			{
				SPDataSourceMigratorUtilitiesForTasks.ShrinkDatabase(session, DatabaseName);
			}
			catch (SPDataSourceMigratorException ex)
			{
				Log.WarningTag(2458821u, string.Format(CultureInfo.InvariantCulture, "Cannot shrink db with exception {0}", new object[1] { ex }));
			}
			using (SqlCommand sqlCommand = new SqlCommand(cmdText))
			{
				sqlCommand.CommandType = CommandType.Text;
				using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					num += Convert.ToDouble(sqlDataReader.GetInt32(0)) * (1.0 / 128.0);
				}
			}
			num *= 1.02;
			if (DatabaseTableWithColumnExists(session, "AllDocVersions", "size"))
			{
				long num2 = 0L;
				string cmdText2 = string.Format(CultureInfo.InvariantCulture, "SELECT SUM(CAST (size AS BIGINT)) FROM {0}.[dbo].[AllDocVersions]", new object[1] { SqlSession.QuoteIdentifier(DatabaseName) });
				Log.DebugTag(2458822u, "Database has AllDocVersions table. It should be a content db. Increasing the size as the size of AllDocVersions table");
				using (SqlCommand sqlCommand2 = new SqlCommand(cmdText2))
				{
					sqlCommand2.CommandType = CommandType.Text;
					using SqlDataReader sqlDataReader2 = session.ExecuteReader(sqlCommand2);
					while (sqlDataReader2.Read())
					{
						if (!sqlDataReader2.IsDBNull(0))
						{
							num2 += sqlDataReader2.GetInt64(0);
						}
					}
				}
				num += (double)(num2 >> 20);
			}
			Log.DebugTag(2458823u, string.Format(CultureInfo.InvariantCulture, "Database {0} has size of {1} MB. Limit is {2} MB.", new object[3] { DatabaseName, num, mblimit }));
			Log.DebugTag(2458824u, string.Format(CultureInfo.InvariantCulture, "Leaving DatabaseUnderSizeLimit"));
			return num <= (double)mblimit;
		}

		internal void MigrateDatabase(ArrayList migratorsList)
		{
			SPDataSourceMigrator sPDataSourceMigrator = new SPDataSourceMigrator();
			try
			{
				SPDataSourceMigratorLog.Destinations.ToSPLog = Log;
				migratorsList.Add(sPDataSourceMigrator);
				sPDataSourceMigrator.Migrate(m_wyukonMigrator);
				SPDataSourceMigratorLog.Destinations.ToSPLog = null;
			}
			catch (SPDataSourceMigratorException ex)
			{
				Log.ErrorTag(2458825u, string.Format(CultureInfo.InvariantCulture, "Failed to Migrate database, with exception {0}", new object[1] { ex }));
				if (ex.DoNotAddIISRestartInfo)
				{
					throw new SPUpgradeException(ex.Message, ex);
				}
				throw new SPUpgradeException(AddIISMustBeRestarted(ex.Message), ex);
			}
		}

		internal void SetMigrator(SqlConnectionStringBuilder scsbOld, SqlConnectionStringBuilder scsbNew)
		{
			try
			{
				SPDataSourceMigratorLog.Destinations.ToSPLog = Log;
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(GetWYukonSafeConnectionString(scsbOld.ConnectionString));
				sqlConnectionStringBuilder["database"] = m_databaseName;
				SqlConnectionStringBuilder sqlConnectionStringBuilder2 = new SqlConnectionStringBuilder(GetWYukonSafeConnectionString(scsbNew.ConnectionString));
				sqlConnectionStringBuilder2["database"] = m_databaseName;
				m_wyukonMigrator = new SPWyukon2SqlExpMigrator(new Hashtable());
				m_wyukonMigrator.SourceConnectionString = sqlConnectionStringBuilder.ToString();
				m_wyukonMigrator.DestConnectionString = sqlConnectionStringBuilder2.ToString();
				if (!m_wyukonMigrator.Migrateable())
				{
					throw new SPUpgradeException(AddIISMustBeRestarted("MigrationNotPossible"));
				}
			}
			catch (SPDataSourceMigratorException ex)
			{
				Log.ErrorTag(2458826u, string.Format(CultureInfo.InvariantCulture, "Failed setting new migrator, with exception {0}", new object[1] { ex }));
				throw new SPUpgradeException(AddIISMustBeRestarted(ex.Message), ex);
			}
			finally
			{
				SPDataSourceMigratorLog.Destinations.ToSPLog = null;
			}
		}
	}

	private class DatabaseInstanceInfo
	{
		private string m_instanceName;

		private Guid m_serviceInstanceId;

		private ArrayList m_databaseInfoList;

		private bool m_containsConfigDb;

		private bool m_needsDataSourceMigration;

		private bool m_forcedDatasourceMigration;

		private SPLog m_log;

		internal bool NeedsDataSourceMigration => m_needsDataSourceMigration;

		internal bool ForcedDatasourceMigration
		{
			get
			{
				return m_forcedDatasourceMigration;
			}
			set
			{
				m_forcedDatasourceMigration = value;
			}
		}

		internal SPLog Log
		{
			get
			{
				if (m_log == null)
				{
					m_log = SPLog.GetInstance(GetType().Name);
				}
				return m_log;
			}
		}

		internal bool ContainsConfigDb
		{
			get
			{
				return m_containsConfigDb;
			}
			set
			{
				m_containsConfigDb = value;
			}
		}

		internal string InstanceName => m_instanceName;

		internal Guid ServiceInstanceId => m_serviceInstanceId;

		public DatabaseInstanceInfo(string instanceName, Guid serviceInstanceId)
		{
			m_instanceName = instanceName;
			m_serviceInstanceId = serviceInstanceId;
			m_databaseInfoList = new ArrayList();
			m_containsConfigDb = false;
			m_needsDataSourceMigration = false;
			m_forcedDatasourceMigration = false;
		}

		internal void AddDatabaseInfo(DatabaseInfo databaseInfo)
		{
			m_databaseInfoList.Add(databaseInfo);
		}

		internal void ProcessDatabaseList(SqlConnectionStringBuilder oldConfigDbConnStringBuilder, string configDatabaseName)
		{
			Log.DebugTag(2458827u, string.Format(CultureInfo.InvariantCulture, "Entering ValidateAndFilterDatabaseList()"));
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(oldConfigDbConnStringBuilder.ConnectionString);
			sqlConnectionStringBuilder.DataSource = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2]
			{
				Environment.MachineName,
				InstanceName
			});
			sqlConnectionStringBuilder.InitialCatalog = "master";
			Log.DebugTag(2458828u, string.Format(CultureInfo.InvariantCulture, "Processing instance with connection string: " + sqlConnectionStringBuilder.ConnectionString));
			ArrayList arrayList = new ArrayList();
			try
			{
				SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(sqlConnectionStringBuilder);
				foreach (DatabaseInfo databaseInfo3 in m_databaseInfoList)
				{
					Log.DebugTag(2458829u, string.Format(CultureInfo.InvariantCulture, "Checking database {0}.", new object[1] { databaseInfo3.DatabaseName }));
					if (databaseInfo3.IsConfigDb)
					{
						ContainsConfigDb = true;
					}
					if (!databaseInfo3.ValidateExists(wyukonSafeSqlSession))
					{
						Log.WarningTag(2458830u, string.Format(CultureInfo.InvariantCulture, "Skiping database {0}: is registered in the config db but doesn't exist in SQL. This is most likely caused by a previously failed upgrade. Try manually attach this database and resume upgrade.", new object[1] { databaseInfo3.DatabaseName }));
						continue;
					}
					if (!databaseInfo3.DatabaseUnderSizeLimit(wyukonSafeSqlSession, 4096))
					{
						if (databaseInfo3.IsConfigDb)
						{
							throw new SPUpgradeException(AddIISMustBeRestarted(SPResource.GetString("DatabaseTooLargeToBeMigrated", databaseInfo3.DatabaseName, 4096)));
						}
						m_needsDataSourceMigration = true;
					}
					else if (ForcedDatasourceMigration)
					{
						Log.DebugTag(2458831u, "Datasource migration is forced!");
						m_needsDataSourceMigration = true;
					}
					Log.DebugTag(2458832u, string.Format(CultureInfo.InvariantCulture, "database {0} should be migrated.", new object[1] { databaseInfo3.DatabaseName }));
					arrayList.Add(databaseInfo3);
				}
				m_databaseInfoList = arrayList;
				foreach (DatabaseInfo databaseInfo4 in m_databaseInfoList)
				{
					databaseInfo4.GetFilesList(sqlConnectionStringBuilder);
				}
			}
			catch (SqlException ex)
			{
				Log.ErrorTag(2458833u, string.Format(CultureInfo.InvariantCulture, "Fail to get site related dbs list, with exception {0}", new object[1] { ex }));
				throw;
			}
			Log.DebugTag(2458834u, string.Format(CultureInfo.InvariantCulture, "Leaving ValidateAndFilterDatabaseList()"));
		}

		private void WaitForDatabase(SqlConnectionStringBuilder scsbConfig, string databaseName)
		{
			bool flag = false;
			int num = 0;
			int num2 = 60;
			int num3 = 5000;
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(scsbConfig.ToString());
			sqlConnectionStringBuilder.InitialCatalog = databaseName;
			string text = sqlConnectionStringBuilder.DataSource + "\\" + sqlConnectionStringBuilder.InitialCatalog;
			Log.DebugTag(2458835u, "Begining to wait for db " + text);
			SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(sqlConnectionStringBuilder);
			using (SqlCommand sqlCommand = new SqlCommand("SELECT SERVERPROPERTY('ProductVersion'), SERVERPROPERTY('Edition')"))
			{
				sqlCommand.CommandType = CommandType.Text;
				while (!flag && num < num2)
				{
					try
					{
						using SqlDataReader sqlDataReader = wyukonSafeSqlSession.ExecuteReader(sqlCommand);
						if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0) && !sqlDataReader.IsDBNull(1))
						{
							flag = true;
						}
					}
					catch (SqlException ex)
					{
						Log.DebugTag(2458836u, string.Format(CultureInfo.InvariantCulture, "Sql Exception encountered trying connect to database {0}. Will retry after sleeping {1} milliseconds. {2}", new object[3] { text, num3, ex.Message }));
					}
					num++;
					Thread.Sleep(num3);
				}
			}
			Log.DebugTag(2458837u, string.Format(CultureInfo.InvariantCulture, "Finished waiting for database {0} after {1} retries. Online = {2}", new object[3] { text, num, flag }));
		}

		private void MoveDatabases(WyukonToSqlExpress parent, SqlConnectionStringBuilder scsbOldConfigDb, SqlConnectionStringBuilder scsbNew, bool configDbOnly)
		{
			Log.DebugTag(2458838u, string.Format(CultureInfo.InvariantCulture, "Entering DatabaseInstanceInfo.MoveDatabases()"));
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(scsbOldConfigDb.ConnectionString);
			sqlConnectionStringBuilder.DataSource = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2]
			{
				Environment.MachineName,
				InstanceName
			});
			sqlConnectionStringBuilder.InitialCatalog = "master";
			Log.DebugTag(2458839u, string.Format(CultureInfo.InvariantCulture, "The connection string is: " + sqlConnectionStringBuilder.ConnectionString));
			ArrayList migratorsList = new ArrayList();
			try
			{
				if (!configDbOnly && m_needsDataSourceMigration)
				{
					ulong freeBytesAvailable = 0uL;
					bool flag = false;
					ulong num = 0uL;
					foreach (DatabaseInfo databaseInfo3 in m_databaseInfoList)
					{
						if (!databaseInfo3.IsConfigDb)
						{
							databaseInfo3.SetMigrator(sqlConnectionStringBuilder, scsbNew);
							if (!flag)
							{
								string directoryName = SPDataSourceMigratorUtilitiesForTasks.SQLDataDir(databaseInfo3.m_wyukonMigrator.DestSqlSessionSafe) + Path.DirectorySeparatorChar;
								flag = true;
								SPDataSourceMigrator.GetDiskFreeSpace(directoryName, out freeBytesAvailable, out var _);
								freeBytesAvailable >>= 10;
							}
							uint num2 = SPDataSourceMigratorUtilitiesForTasks.DatabaseSize(databaseInfo3.m_wyukonMigrator.SourceSqlSession, totalsize: true);
							num += num2;
							if (num2 > freeBytesAvailable || num2 * 2 > freeBytesAvailable)
							{
								Log.ErrorTag(2458840u, "There is not enough space for backup");
								throw new SPUpgradeException(AddIISMustBeRestarted(SPResource.GetString("NotEnoughDiskSize")));
							}
						}
					}
					if (num > freeBytesAvailable)
					{
						Log.ErrorTag(2458841u, "There is not enough space for backup");
						throw new SPUpgradeException(AddIISMustBeRestarted(SPResource.GetString("NotEnoughDiskSize")));
					}
				}
				string servicename = "mssql$" + InstanceName;
				bool flag2 = false;
				foreach (DatabaseInfo databaseInfo4 in m_databaseInfoList)
				{
					if (configDbOnly)
					{
						if (databaseInfo4.IsConfigDb)
						{
							databaseInfo4.Move(sqlConnectionStringBuilder, scsbNew);
						}
					}
					else
					{
						if (databaseInfo4.IsConfigDb)
						{
							continue;
						}
						if (m_needsDataSourceMigration)
						{
							if (flag2)
							{
								WaitForDatabase(sqlConnectionStringBuilder, databaseInfo4.DatabaseName);
							}
							databaseInfo4.MigrateDatabase(migratorsList);
							parent.RestartService(servicename);
							flag2 = true;
						}
						else
						{
							databaseInfo4.Move(sqlConnectionStringBuilder, scsbNew);
						}
					}
				}
				if (!flag2)
				{
					parent.RestartService(servicename);
				}
				parent.GrantIdentityDatabaseAccess(scsbNew);
			}
			catch
			{
				UndoAllMigratedDatabases(migratorsList);
				throw;
			}
			Log.DebugTag(2458842u, string.Format(CultureInfo.InvariantCulture, "Leaving DatabaseInstanceInfo.MoveDatabases()"));
		}

		internal void UndoAllMigratedDatabases(ArrayList migratorsList)
		{
			Log.DebugTag(2458843u, "Undo all migrated databases.");
			for (int num = migratorsList.Count - 1; num >= 0; num--)
			{
				try
				{
					((SPDataSourceMigrator)migratorsList[num]).UndoAll();
				}
				catch (SPDataSourceMigratorException)
				{
					Log.ErrorTag(2458844u, "Cannot undo migrator.");
				}
				migratorsList.RemoveAt(num);
			}
			Log.DebugTag(2458845u, "All migrated databases are undone");
		}

		internal void MoveDatabases(WyukonToSqlExpress parent, SqlConnectionStringBuilder scsbOldConfigDb, SqlConnectionStringBuilder scsbNew)
		{
			MoveDatabases(parent, scsbOldConfigDb, scsbNew, configDbOnly: false);
		}

		internal void MoveConfigDb(WyukonToSqlExpress parent, SqlConnectionStringBuilder scsbOldConfigDb, SqlConnectionStringBuilder scsbNew)
		{
			MoveDatabases(parent, scsbOldConfigDb, scsbNew, configDbOnly: true);
		}
	}

	private const int WyukonToSqlExpressSizeLimitInMB = 4096;

	private const int MaxServiceWaitSeconds = 180;

	private const string ConfigDbConnectionStringRegKey = "dsn";

	private const string SqlServicePrefix = "mssql$";

	private const string W3wpServiceName = "w3svc";

	private const string MasterDb = "master";

	private const int TimeOutAttachDatabase = 86400;

	private const int TimeOutDatabaseOffline = 150;

	private const string WYukonServiceName = "MSSQL$MICROSOFT##SSEE";

	private const string SqlExpressInstanceName = "SharePoint";

	private SPLog m_log;

	private bool m_dataSourceMigrated;

	internal bool DataSourceMigrated => m_dataSourceMigrated;

	internal bool NeedsDataSourceMigration { get; set; }

	internal bool CheckSizeLimitOnly { get; set; }

	internal SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType().Name);
			}
			return m_log;
		}
	}

	public WyukonToSqlExpress(bool checkSizeLimitOnly)
	{
		CheckSizeLimitOnly = checkSizeLimitOnly;
	}

	internal static bool IsSharePointInstanceConnectionString(SqlConnectionStringBuilder connectionString)
	{
		SPSqlConnectionString.SplitServerAndInstance(connectionString.DataSource, out var server, out var instance);
		server = server.Trim('"');
		instance = instance.Trim('"');
		if (!SPUtilityInternal.StsCompareStrings(instance, "SharePoint"))
		{
			return false;
		}
		return true;
	}

	private void VerifyNewSqlInstance(string conn)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(conn);
		sqlConnectionStringBuilder.InitialCatalog = "master";
		SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(sqlConnectionStringBuilder);
		try
		{
			using SqlCommand command = new SqlCommand("SELECT SERVERPROPERTY('ProductVersion'), SERVERPROPERTY('ServerName')");
			wyukonSafeSqlSession.ExecuteNonQuery(command);
		}
		catch (SqlException ex)
		{
			throw new SPUpgradeException(SPResource.GetString("NewSqlInstanceNotWorking", sqlConnectionStringBuilder.DataSource, ex.Message));
		}
	}

	internal bool Run()
	{
		Log.DebugTag(2458846u, string.Format(CultureInfo.InvariantCulture, "Beginning to move Wyukon databases to SQL Express"));
		string configConnectionString = GetConfigConnectionString();
		Log.DebugTag(2458847u, string.Format(CultureInfo.InvariantCulture, "The old dsn config connection string is: " + configConnectionString));
		if (string.IsNullOrEmpty(configConnectionString))
		{
			return false;
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(configConnectionString);
		Log.DebugTag(2458848u, string.Format(CultureInfo.InvariantCulture, "The old config connection string is: " + sqlConnectionStringBuilder.ConnectionString));
		if (sqlConnectionStringBuilder == null)
		{
			return false;
		}
		string text = ConfigDbInstanceName(sqlConnectionStringBuilder);
		Log.DebugTag(2458849u, string.Format(CultureInfo.InvariantCulture, "The old instance name is: " + text));
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		string initialCatalog = sqlConnectionStringBuilder.InitialCatalog;
		Log.DebugTag(2458850u, string.Format(CultureInfo.InvariantCulture, "The configuration database name is: " + initialCatalog));
		if (string.IsNullOrEmpty(initialCatalog))
		{
			return false;
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder2 = new SqlConnectionStringBuilder(sqlConnectionStringBuilder.ConnectionString);
		sqlConnectionStringBuilder2.DataSource = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2]
		{
			Environment.MachineName,
			"SharePoint"
		});
		Log.DebugTag(2458851u, string.Format(CultureInfo.InvariantCulture, "The new config connection string is: " + sqlConnectionStringBuilder2.ConnectionString));
		if (sqlConnectionStringBuilder2 == null)
		{
			return false;
		}
		string connectionString = sqlConnectionStringBuilder2.ConnectionString;
		if (!CheckSizeLimitOnly)
		{
			VerifyNewSqlInstance(connectionString);
		}
		GetOldSQLInstances(sqlConnectionStringBuilder, initialCatalog, out var databaseInstances);
		if (!CheckSizeLimitOnly)
		{
			StopService("w3svc");
		}
		GetMigrationDatabasesList(sqlConnectionStringBuilder, initialCatalog, ref databaseInstances);
		foreach (DatabaseInstanceInfo item in databaseInstances)
		{
			if (item.NeedsDataSourceMigration)
			{
				NeedsDataSourceMigration = true;
			}
		}
		if (!CheckSizeLimitOnly)
		{
			MoveDatabases(sqlConnectionStringBuilder, sqlConnectionStringBuilder2, ref databaseInstances);
			UpdateInstanceNames(sqlConnectionStringBuilder2, initialCatalog, ref databaseInstances, "SharePoint");
			SetConfigConnectionString(connectionString);
			Log.DebugTag(2458880u, string.Format(CultureInfo.InvariantCulture, "Finished to move Wyukon databases to SQL Express"));
		}
		return true;
	}

	private static string AddIISMustBeRestarted(string msg)
	{
		return msg + "\n\n" + SPResource.GetString("IISMustBeRestarted");
	}

	internal static string GetWYukonSafeConnectionString(string connectionString)
	{
		if (SPUtilityInternal.StsContains(connectionString, "Microsoft##SSEE"))
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
			SPSqlConnectionString.SplitServerAndInstance(sqlConnectionStringBuilder.DataSource, out var server, out var instance);
			server = server.Trim('"');
			instance = instance.Trim('"');
			if (!SPUtilityInternal.StsCompareStrings(instance, "Microsoft##SSEE"))
			{
				return connectionString;
			}
			sqlConnectionStringBuilder.DataSource = "np:\\\\.\\pipe\\MSSQL$Microsoft##SSEE\\sql\\query";
			return sqlConnectionStringBuilder.ConnectionString;
		}
		return connectionString;
	}

	internal static SqlSession GetWyukonSafeSqlSession(SqlConnectionStringBuilder scsb)
	{
		string wYukonSafeConnectionString = GetWYukonSafeConnectionString(scsb.ConnectionString);
		return SqlSession.GetSession(wYukonSafeConnectionString);
	}

	private void GetOldSQLInstances(SqlConnectionStringBuilder scsb, string configDatabaseName, out ArrayList databaseInstances)
	{
		Log.DebugTag(2458885u, string.Format(CultureInfo.InvariantCulture, "Entering GetOldSQLInstances"));
		string text = "Select Name, Id From Objects WHERE Properties LIKE '<object type=\"Microsoft.SharePoint.Administration.SPDatabaseServiceInstance,%'";
		scsb.InitialCatalog = configDatabaseName;
		SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(scsb);
		Log.DebugTag(2458886u, string.Format(CultureInfo.InvariantCulture, "Getting the list of sql instances registered in the configuration database. {0}", new object[1] { scsb.ConnectionString }));
		databaseInstances = new ArrayList();
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(text);
			Log.DebugTag(2458887u, string.Format(CultureInfo.InvariantCulture, "Executing the sql command {0} to get the list of sql instances registered in the configuration database.", new object[1] { text }));
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = wyukonSafeSqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader.Read())
			{
				string text2 = sqlDataReader.GetString(0);
				Guid guid = sqlDataReader.GetGuid(1);
				if (!string.IsNullOrEmpty(text2) && !object.Equals(Guid.Empty, guid))
				{
					Log.DebugTag(2458888u, string.Format(CultureInfo.InvariantCulture, "Found an instance. Name: {0}, Id: {1}.", new object[2]
					{
						text2,
						guid.ToString()
					}));
					databaseInstances.Add(new DatabaseInstanceInfo(text2, guid));
					continue;
				}
				if (string.IsNullOrEmpty(text2) && text2 != null)
				{
					Log.DebugTag(2458889u, string.Format(CultureInfo.InvariantCulture, "Empty Instance name is found. This instance is either used by non Sharepoint application, or is from a Full SQL installation. Database from this instance will not be migrated."));
					continue;
				}
				Log.DebugTag(2458890u, string.Format(CultureInfo.InvariantCulture, "Name or Id is invalid. This means the database is corrupted. {0}, {1}", new object[2]
				{
					text2,
					guid.ToString()
				}));
				throw new SPUpgradeException(SPResource.GetString("SqlServiceInstanceCorrupted", text2, guid.ToString()));
			}
		}
		catch (SqlException ex)
		{
			Log.ErrorTag(2458891u, string.Format(CultureInfo.InvariantCulture, "Fail to get the list of sql instances registered in the configuration database, with exception {0}", new object[1] { ex }));
			throw;
		}
		Log.DebugTag(2458892u, string.Format(CultureInfo.InvariantCulture, "Leaving GetOldSQLInstances"));
	}

	private bool ForcedDatasourceMigrationByRegistry()
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEVer + "\\WSS");
		if (registryKey == null)
		{
			return false;
		}
		object value = registryKey.GetValue("ForceDataSourceMigration");
		if (value == null)
		{
			return false;
		}
		return true;
	}

	private void GetMigrationDatabasesList(SqlConnectionStringBuilder configDbConnectionStringBuilder, string configDatabaseName, ref ArrayList oldDatabaseInstances)
	{
		Log.DebugTag(2458893u, string.Format(CultureInfo.InvariantCulture, "Entering GetMigrationDatabasesList"));
		try
		{
			string text = "Select Name From Objects WHERE ParentId = @ParentId";
			configDbConnectionStringBuilder.InitialCatalog = configDatabaseName;
			SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(configDbConnectionStringBuilder);
			wyukonSafeSqlSession.ClearPool();
			Log.DebugTag(2458894u, string.Format(CultureInfo.InvariantCulture, "Getting the list of database to be moved from sql server {0}", new object[1] { configDbConnectionStringBuilder.ConnectionString }));
			foreach (DatabaseInstanceInfo oldDatabaseInstance in oldDatabaseInstances)
			{
				using SqlCommand sqlCommand = new SqlCommand(text);
				Log.DebugTag(2458895u, string.Format(CultureInfo.InvariantCulture, "Executing the sql command {0} to get the list of databases from sql server.", new object[1] { text }));
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.AddWithValue("@ParentId", oldDatabaseInstance.ServiceInstanceId);
				using SqlDataReader sqlDataReader = wyukonSafeSqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
				while (sqlDataReader.Read())
				{
					string text2 = sqlDataReader.GetString(0);
					if (!string.IsNullOrEmpty(text2))
					{
						bool isConfigDb = false;
						Log.DebugTag(2458896u, string.Format(CultureInfo.InvariantCulture, "Found a database {0}.", new object[1] { text2 }));
						if (string.Compare(configDatabaseName, text2, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
						{
							isConfigDb = true;
						}
						oldDatabaseInstance.AddDatabaseInfo(new DatabaseInfo(text2, isConfigDb));
					}
				}
			}
		}
		catch (SqlException ex)
		{
			Log.ErrorTag(2458897u, string.Format(CultureInfo.InvariantCulture, "Fail to get site related dbs list, with exception {0}", new object[1] { ex }));
			throw;
		}
		bool forcedDatasourceMigration = ForcedDatasourceMigrationByRegistry();
		foreach (DatabaseInstanceInfo oldDatabaseInstance2 in oldDatabaseInstances)
		{
			oldDatabaseInstance2.ForcedDatasourceMigration = forcedDatasourceMigration;
			oldDatabaseInstance2.ProcessDatabaseList(configDbConnectionStringBuilder, configDatabaseName);
		}
		Log.DebugTag(2458898u, string.Format(CultureInfo.InvariantCulture, "Leaving GetMigrationDatabasesList"));
	}

	private void MoveDatabases(SqlConnectionStringBuilder scsbOldConfigDb, SqlConnectionStringBuilder scsbNew, ref ArrayList oldDatabaseInstances)
	{
		Log.DebugTag(2458899u, string.Format(CultureInfo.InvariantCulture, "Entering MoveDatabases"));
		foreach (DatabaseInstanceInfo oldDatabaseInstance in oldDatabaseInstances)
		{
			oldDatabaseInstance.MoveDatabases(this, scsbOldConfigDb, scsbNew);
			if (oldDatabaseInstance.NeedsDataSourceMigration)
			{
				m_dataSourceMigrated = true;
			}
		}
		foreach (DatabaseInstanceInfo oldDatabaseInstance2 in oldDatabaseInstances)
		{
			if (oldDatabaseInstance2.ContainsConfigDb)
			{
				oldDatabaseInstance2.MoveConfigDb(this, scsbOldConfigDb, scsbNew);
			}
		}
		Log.DebugTag(2458900u, string.Format(CultureInfo.InvariantCulture, "Leaving MoveDatabases"));
	}

	private void UpdateInstanceNames(SqlConnectionStringBuilder scsb, string configDatabaseName, ref ArrayList oldDatabaseInstances, string newInstanceName)
	{
		Log.DebugTag(2458901u, string.Format(CultureInfo.InvariantCulture, "Entering UpdateInstanceNames"));
		string cmdText = "\r\n                UPDATE Objects SET Name=@newInstance WHERE Name=@oldInstance AND Properties LIKE '<object type=\"Microsoft.SharePoint.Administration.SPDatabaseServiceInstance,%'\r\n                ";
		string cmdText2 = "\r\n                UPDATE Objects SET ParentId=@newParentId WHERE ParentId=@oldParentId\r\n                ";
		string cmdText3 = "dbo.proc_dropObject";
		scsb.InitialCatalog = configDatabaseName;
		SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(scsb);
		string text = "";
		try
		{
			Guid guid = Guid.Empty;
			foreach (DatabaseInstanceInfo oldDatabaseInstance in oldDatabaseInstances)
			{
				if (oldDatabaseInstance.ContainsConfigDb)
				{
					Log.DebugTag(2458902u, string.Format(CultureInfo.InvariantCulture, "UpdateInstanceNames [{0}] : [{1}] -> [{2}]", new object[3] { configDatabaseName, oldDatabaseInstance.InstanceName, newInstanceName }));
					text = oldDatabaseInstance.InstanceName;
					guid = oldDatabaseInstance.ServiceInstanceId;
					using SqlCommand sqlCommand = new SqlCommand(cmdText);
					sqlCommand.Parameters.AddWithValue("@oldInstance", oldDatabaseInstance.InstanceName);
					sqlCommand.Parameters.AddWithValue("@newInstance", newInstanceName);
					wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand);
				}
			}
			if (object.Equals(guid, Guid.Empty))
			{
				Log.DebugTag(2458903u, string.Format(CultureInfo.InvariantCulture, "Could not detect the config db instance"));
				throw new SPUpgradeException(SPResource.GetString("DbMigrateNoConfigDbInstance"));
			}
			foreach (DatabaseInstanceInfo oldDatabaseInstance2 in oldDatabaseInstances)
			{
				if (oldDatabaseInstance2.ContainsConfigDb)
				{
					continue;
				}
				Log.DebugTag(2458904u, string.Format(CultureInfo.InvariantCulture, "Reparent databases [{0}] : [{1}] -> [{2}]", new object[3] { configDatabaseName, oldDatabaseInstance2.InstanceName, newInstanceName }));
				text = oldDatabaseInstance2.InstanceName;
				using (SqlCommand sqlCommand2 = new SqlCommand(cmdText2))
				{
					sqlCommand2.Parameters.AddWithValue("@oldParentId", oldDatabaseInstance2.ServiceInstanceId);
					sqlCommand2.Parameters.AddWithValue("@newParentId", guid);
					wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand2);
				}
				Log.DebugTag(2458905u, string.Format(CultureInfo.InvariantCulture, "Delete service instance [{0}]", new object[1] { oldDatabaseInstance2.InstanceName }));
				using SqlCommand sqlCommand3 = new SqlCommand(cmdText3);
				sqlCommand3.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand3.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				SqlParameter sqlParameter2 = sqlCommand3.Parameters.Add("@Id", SqlDbType.UniqueIdentifier);
				sqlParameter2.Value = oldDatabaseInstance2.ServiceInstanceId;
				wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand3);
				if ((int)sqlParameter.Value != 0 && 1 != (int)sqlParameter.Value)
				{
					Log.DebugTag(2458906u, string.Format(CultureInfo.InvariantCulture, "WARNING: Deleting the old database service instance registration from the config db failed."));
				}
			}
		}
		catch (SqlException ex)
		{
			Log.ErrorTag(2458907u, string.Format(CultureInfo.InvariantCulture, "Fail to update instance name, with exception {0}", new object[1] { ex }));
			throw new SPUpgradeException(SPResource.GetString("UpdateInstanceError", text), ex);
		}
		Log.DebugTag(2458908u, string.Format(CultureInfo.InvariantCulture, "Successfully updated instance names."));
		Log.DebugTag(2458909u, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateInstanceNames"));
	}

	private string ConfigDbInstanceName(SqlConnectionStringBuilder scsb)
	{
		if (scsb != null)
		{
			if (-1 == scsb.DataSource.IndexOf("\\"))
			{
				return null;
			}
			return scsb.DataSource.Substring(scsb.DataSource.LastIndexOf("\\") + 1);
		}
		return null;
	}

	public string GetConfigConnectionString()
	{
		Log.DebugTag(2458910u, string.Format(CultureInfo.InvariantCulture, "Entering GetConfigConnectionString"));
		string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<string>(SPUtilityInternal.VKEY_FPSEV3ConfigDb, "dsn", null);
		Log.DebugTag(2458911u, string.Format(CultureInfo.InvariantCulture, "Leaving GetConfigConnectionString"));
		return localMachineRegistryValue;
	}

	private void SetConfigConnectionString(string connString)
	{
		Log.DebugTag(2458912u, string.Format(CultureInfo.InvariantCulture, "Entering SetConfigConnectionString. Setting new config dsn to [{0}].", new object[1] { connString }));
		SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEV3ConfigDb, "dsn", connString);
		Log.DebugTag(2458913u, string.Format(CultureInfo.InvariantCulture, "Leaving SetConfigConnectionString"));
	}

	private void RestartService(string servicename)
	{
		StopService(servicename);
		StartService(servicename);
	}

	private bool StartService(string serviceName)
	{
		Log.DebugTag(2458914u, string.Format(CultureInfo.InvariantCulture, "Entering StartService"));
		ServiceController serviceController = null;
		bool result = false;
		if (serviceName == null || serviceName.Length == 0)
		{
			Log.DebugTag(2458915u, string.Format(CultureInfo.InvariantCulture, "Must have a serviceName"));
			throw new ArgumentNullException("serviceName");
		}
		try
		{
			serviceController = new ServiceController(serviceName);
			TimeSpan timeout = new TimeSpan(0, 0, 180);
			Log.DebugTag(2458944u, string.Format(CultureInfo.InvariantCulture, "Trying to start service {0} and waiting {1} sec to do so", new object[2] { serviceName, 180 }));
			switch (serviceController.Status)
			{
			case ServiceControllerStatus.ContinuePending:
				Log.DebugTag(2458945u, string.Format(CultureInfo.InvariantCulture, "service {0} is ContinuePending", new object[1] { serviceName }));
				break;
			case ServiceControllerStatus.Paused:
				Log.DebugTag(2458946u, string.Format(CultureInfo.InvariantCulture, "service {0} is Paused, will continue it", new object[1] { serviceName }));
				serviceController.Continue();
				result = true;
				break;
			case ServiceControllerStatus.PausePending:
				Log.DebugTag(2458947u, string.Format(CultureInfo.InvariantCulture, "service {0} is PausePending, will wait {1} for it to become paused", new object[2] { serviceName, 180 }));
				serviceController.WaitForStatus(ServiceControllerStatus.Paused, timeout);
				Log.DebugTag(2458948u, string.Format(CultureInfo.InvariantCulture, "service {0} is paused, will continue it", new object[1] { serviceName }));
				serviceController.Continue();
				result = true;
				break;
			case ServiceControllerStatus.Running:
				Log.DebugTag(2458949u, string.Format(CultureInfo.InvariantCulture, "service {0} is Running, nothing to do ", new object[1] { serviceName }));
				break;
			case ServiceControllerStatus.StartPending:
				Log.DebugTag(2458950u, string.Format(CultureInfo.InvariantCulture, "service {0} is StartPending", new object[1] { serviceName }));
				break;
			case ServiceControllerStatus.Stopped:
				Log.DebugTag(2458951u, string.Format(CultureInfo.InvariantCulture, "service {0} is Stopped, will try to start it", new object[1] { serviceName }));
				serviceController.Start();
				result = true;
				break;
			case ServiceControllerStatus.StopPending:
				Log.DebugTag(2458952u, string.Format(CultureInfo.InvariantCulture, "service {0} is StopPending, will wait {1} for it to stop", new object[2] { serviceName, 180 }));
				serviceController.WaitForStatus(ServiceControllerStatus.Stopped, timeout);
				Log.DebugTag(2458953u, string.Format(CultureInfo.InvariantCulture, "service {0} is stopped, will start it", new object[1] { serviceName }));
				serviceController.Start();
				result = true;
				break;
			default:
				Log.ErrorTag(2458954u, string.Format(CultureInfo.InvariantCulture, "Service status {0} for server {1} is unknown", new object[2] { serviceController.Status, serviceName }));
				throw new ArgumentException();
			}
			Log.DebugTag(2458955u, string.Format(CultureInfo.InvariantCulture, "starting service {0} (it may already be started)", new object[1] { serviceName }));
			serviceController.WaitForStatus(ServiceControllerStatus.Running, timeout);
			return result;
		}
		catch (Exception ex)
		{
			Log.ErrorTag(2458956u, string.Format(CultureInfo.InvariantCulture, "An exception was encountered when trying to start service {0}, {1}", new object[2] { serviceName, ex }));
			result = false;
			throw;
		}
		finally
		{
			serviceController?.Dispose();
			Log.DebugTag(2458957u, string.Format(CultureInfo.InvariantCulture, "Leaving StartService"));
		}
	}

	public bool StopService(string serviceName)
	{
		Log.DebugTag(2458958u, string.Format(CultureInfo.InvariantCulture, "Entering StopService"));
		ServiceController serviceController = null;
		bool result = false;
		if (serviceName == null || serviceName.Length == 0)
		{
			Log.DebugTag(2458959u, string.Format(CultureInfo.InvariantCulture, "Must have a serviceName"));
			throw new ArgumentNullException("serviceName");
		}
		try
		{
			serviceController = new ServiceController(serviceName);
			TimeSpan timeout = new TimeSpan(0, 0, 180);
			Log.DebugTag(2458960u, string.Format(CultureInfo.InvariantCulture, "Trying to stop service {0} and waiting {1} sec to do so", new object[2] { serviceName, 180 }));
			switch (serviceController.Status)
			{
			case ServiceControllerStatus.ContinuePending:
				Log.DebugTag(2458961u, string.Format(CultureInfo.InvariantCulture, "service {0} is ContinuePending, will wait until it is started, then stop it", new object[1] { serviceName }));
				serviceController.WaitForStatus(ServiceControllerStatus.Running, timeout);
				serviceController.Stop();
				result = true;
				break;
			case ServiceControllerStatus.Paused:
				Log.DebugTag(2458962u, string.Format(CultureInfo.InvariantCulture, "service {0} is Paused, will try to stop it now", new object[1] { serviceName }));
				serviceController.Stop();
				result = true;
				break;
			case ServiceControllerStatus.PausePending:
				Log.DebugTag(2458963u, string.Format(CultureInfo.InvariantCulture, "service {0} is PausePending, will wait for it to get out of a pending state and stop it", new object[1] { serviceName }));
				serviceController.WaitForStatus(ServiceControllerStatus.Paused, timeout);
				serviceController.Stop();
				result = true;
				break;
			case ServiceControllerStatus.Running:
				Log.DebugTag(2458964u, string.Format(CultureInfo.InvariantCulture, "service {0} is Running, so will stop it", new object[1] { serviceName }));
				serviceController.Stop();
				result = true;
				break;
			case ServiceControllerStatus.StartPending:
				Log.DebugTag(2458965u, string.Format(CultureInfo.InvariantCulture, "service {0} is StartPending, so will wait for it to start, then will stop it", new object[1] { serviceName }));
				serviceController.WaitForStatus(ServiceControllerStatus.Running, timeout);
				serviceController.Stop();
				result = true;
				break;
			case ServiceControllerStatus.Stopped:
				Log.DebugTag(2458966u, string.Format(CultureInfo.InvariantCulture, "service {0} is already Stopped", new object[1] { serviceName }));
				break;
			case ServiceControllerStatus.StopPending:
				Log.DebugTag(2458967u, string.Format(CultureInfo.InvariantCulture, "service {0} is StopPending", new object[1] { serviceName }));
				break;
			default:
				Log.ErrorTag(2458968u, string.Format(CultureInfo.InvariantCulture, "Service status {0} for server {1} is unknown", new object[2] { serviceController.Status, serviceName }));
				throw new ArgumentException();
			}
			Log.DebugTag(2458969u, string.Format(CultureInfo.InvariantCulture, "stopping service {0} (it may already be stopped)", new object[1] { serviceName }));
			serviceController.WaitForStatus(ServiceControllerStatus.Stopped, timeout);
			return result;
		}
		catch (Exception ex)
		{
			Log.ErrorTag(2458970u, string.Format(CultureInfo.InvariantCulture, "An exception was encountered when trying to stop service {0}, {1}", new object[2] { serviceName, ex }));
			result = false;
			throw;
		}
		finally
		{
			serviceController?.Dispose();
			Log.DebugTag(2458971u, string.Format(CultureInfo.InvariantCulture, "Leaving StopService"));
		}
	}

	private void GrantIdentityDatabaseAccess(SqlConnectionStringBuilder scsb)
	{
		SecurityIdentifier sid = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(scsb.ToString());
		sqlConnectionStringBuilder.InitialCatalog = "master";
		GrantServerAccess(sqlConnectionStringBuilder, sid, "dbcreator");
		GrantServerAccess(sqlConnectionStringBuilder, sid, "securityadmin");
	}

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

	private SqlCommand GetBasicSecurityCommand()
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = "declare @user_name sysname select @user_name = SUSER_SNAME(@sid) ";
		return sqlCommand;
	}

	private void GrantServerAccess(SqlConnectionStringBuilder scsb, SecurityIdentifier sid, string role)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		SqlSession wyukonSafeSqlSession = GetWyukonSafeSqlSession(scsb);
		using SqlCommand sqlCommand = GetBasicSecurityCommand();
		sqlCommand.CommandText += "if (@user_name is not null) exec sp_addsrvrolemember @user_name, @role ";
		BindSidParameter(sqlCommand, sid);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
		sqlParameter.Value = role;
		try
		{
			wyukonSafeSqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			string value;
			try
			{
				value = sid.Translate(typeof(NTAccount)).Value;
			}
			catch
			{
				value = sid.Value;
			}
			Log.ErrorTag(2458972u, string.Format(CultureInfo.InvariantCulture, "An error occured while trying to add the user {0} to the {1} role on the sql server, {2}.  This may be expected if the caller does not have permission to perform this operation in sql server.  Some features such as content database creation and credential management may not work until this user is manually added to these roles.   The following information was provided with this error: {3}", value, role, scsb.DataSource, ex));
		}
	}
}
