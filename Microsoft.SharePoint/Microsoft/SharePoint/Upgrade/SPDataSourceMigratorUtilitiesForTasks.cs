using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Management;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200337D RID: 13181
	internal class SPDataSourceMigratorUtilitiesForTasks
	{
		// Token: 0x0601EE87 RID: 126599 RVA: 0x00AA655C File Offset: 0x00AA475C
		internal static void ChangeDatabaseAccess(SqlSession sessionSafe, string databaseName, string newAccess)
		{
			SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("Change database " + databaseName + "'s access level to " + newAccess, new object[0]);
			try
			{
				string text = string.Concat(new string[]
				{
					"ALTER DATABASE ",
					SqlSession.QuoteIdentifier(databaseName),
					" SET ",
					newAccess,
					" WITH ROLLBACK IMMEDIATE"
				});
				SqlConnection.ClearAllPools();
				using (SqlCommand sqlCommand = new SqlCommand(text))
				{
					sqlCommand.CommandType = CommandType.Text;
					sessionSafe.ExecuteNonQuery(sqlCommand);
				}
				SqlConnection.ClearAllPools();
			}
			catch (Exception ex)
			{
				SPDataSourceMigratorUtilitiesForTasks.log.ErrorLog(ex);
				SPDataSourceMigratorUtilitiesForTasks.LogProcessList(sessionSafe);
				throw;
			}
		}

		// Token: 0x0601EE88 RID: 126600 RVA: 0x00AA661C File Offset: 0x00AA481C
		private static void DeleteDatabaseEx(SqlSession sessionSafe, string databaseName)
		{
			if (databaseName == null)
			{
				return;
			}
			SqlConnection.ClearAllPools();
			try
			{
				SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(sessionSafe, databaseName, "SINGLE_USER");
			}
			catch (SqlException ex)
			{
				SPDataSourceMigratorUtilitiesForTasks.log.InfoLog("Can not change database acess to read_only : {0}", new object[] { ex });
			}
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("MSDB.DBO.SP_DELETE_DATABASE_BACKUPHISTORY"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(new SqlParameter("@database_name", databaseName));
					SPDataSourceMigratorUtilitiesForTasks.log.DebugLog(sqlCommand);
					sessionSafe.ExecuteNonQuery(sqlCommand);
				}
			}
			catch (SqlException ex2)
			{
				SPDataSourceMigratorUtilitiesForTasks.log.InfoLog("Error in SP_DELETE_DATABASE_BACKUPHISTORY", new object[0]);
				SPDataSourceMigratorUtilitiesForTasks.log.InfoLog(ex2);
			}
			string text = string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM SYS.DATABASES WHERE NAME = @databasename) DROP DATABASE {0}", new object[] { SqlSession.QuoteIdentifier(databaseName) });
			using (SqlCommand sqlCommand2 = new SqlCommand(text))
			{
				sqlCommand2.CommandType = CommandType.Text;
				sqlCommand2.Parameters.Add(new SqlParameter("@databasename", databaseName));
				SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("Delete database query is going to be run for {0}!", new object[] { databaseName });
				SPDataSourceMigratorUtilitiesForTasks.log.DebugLog(sqlCommand2);
				sessionSafe.ExecuteNonQuery(sqlCommand2);
				SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("Database {0} is deleted...", new object[] { databaseName });
			}
		}

		// Token: 0x0601EE89 RID: 126601 RVA: 0x00AA67B0 File Offset: 0x00AA49B0
		internal static void DeleteDatabase(SqlSession sessionSafe, string databaseName)
		{
			SPDataSourceMigratorException.ThrowExIfNullArg(sessionSafe, "sessionSafe", "DeleteDatabase");
			try
			{
				SPDataSourceMigratorUtilitiesForTasks.DeleteDatabaseEx(sessionSafe, databaseName);
			}
			catch (SqlException ex)
			{
				SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("First attemp to delete database failed :{0}", new object[] { ex });
				try
				{
					Thread.Sleep(2000);
					SPDataSourceMigratorUtilitiesForTasks.DeleteDatabaseEx(sessionSafe, databaseName);
				}
				catch (SqlException ex2)
				{
					SPDataSourceMigratorUtilitiesForTasks.log.InfoLog("Second attemp to delete database failed :{0}", new object[] { ex2 });
					SPDataSourceMigratorUtilitiesForTasks.log.InfoLog(ex2);
					SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotDeleteDB0Ex1", new object[] { databaseName, ex2 }), ex2);
				}
			}
		}

		// Token: 0x0601EE8A RID: 126602 RVA: 0x00AA6870 File Offset: 0x00AA4A70
		internal static string SQLDataDir(SqlSession sessionSafe)
		{
			string directoryName;
			using (SqlCommand sqlCommand = new SqlCommand(" SELECT NAME, FILENAME, FILEID FROM DBO.SYSFILES ORDER BY FILEID "))
			{
				sqlCommand.CommandType = CommandType.Text;
				using (SqlDataReader sqlDataReader = sessionSafe.ExecuteReader(sqlCommand))
				{
					SPDataSourceMigratorUtilitiesForTasks.log.DebugLog(sqlCommand);
					if (!sqlDataReader.Read())
					{
						SPDataSourceMigratorException.ThrowEx(SPResource.GetString("NoDataInMasterSysfiles", new object[0]));
					}
					string text = sqlDataReader.GetValue(1).ToString().Trim();
					SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("Read value(filename) from DB is {0}", new object[] { text });
					directoryName = Path.GetDirectoryName(text);
				}
			}
			return directoryName;
		}

		// Token: 0x0601EE8B RID: 126603 RVA: 0x00AA692C File Offset: 0x00AA4B2C
		internal static long SetWMIFilestreamLevel(string machineName, string instanceName, string level, string shareName)
		{
			SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("SetWMIFilestreamLevel, machine name: {0}, instance name: {1}.", new object[] { machineName, instanceName });
			SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("SetWMIFilestreamLevel, requested WMI level: {0}, share name: {1}.", new object[] { level, shareName });
			long num = -1L;
			if (string.IsNullOrEmpty(machineName))
			{
				machineName = ".";
			}
			if (string.IsNullOrEmpty(instanceName))
			{
				instanceName = "MSSQLSERVER";
			}
			if (string.IsNullOrEmpty(level))
			{
				level = "3";
			}
			if (string.IsNullOrEmpty(shareName))
			{
				shareName = "";
			}
			try
			{
				ConnectionOptions connectionOptions = new ConnectionOptions();
				string text = string.Format(CultureInfo.InvariantCulture, "\\\\{0}\\root\\Microsoft\\SqlServer\\ComputerManagement10", new object[] { machineName });
				ManagementScope managementScope = new ManagementScope(text, connectionOptions);
				managementScope.Connect();
				string text2 = string.Format(CultureInfo.InvariantCulture, "select * from FilestreamSettings where InstanceName='{0}'", new object[] { instanceName });
				ObjectQuery objectQuery = new ObjectQuery(text2);
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, objectQuery);
				ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				foreach (ManagementBaseObject managementBaseObject in managementObjectCollection)
				{
					ManagementObject managementObject = (ManagementObject)managementBaseObject;
					ManagementBaseObject methodParameters = managementObject.GetMethodParameters("EnableFilestream");
					int num2 = Convert.ToInt32(level, CultureInfo.InvariantCulture);
					methodParameters.SetPropertyValue("AccessLevel", num2);
					methodParameters.SetPropertyValue("ShareName", shareName);
					ManagementBaseObject managementBaseObject2 = managementObject.InvokeMethod("EnableFilestream", methodParameters, null);
					object propertyValue = managementBaseObject2.GetPropertyValue("ReturnValue");
					num = Convert.ToInt64(propertyValue, CultureInfo.InvariantCulture);
					SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("SetWMIFilestreamLevel, WMI returned {0}", new object[] { string.Format(CultureInfo.InvariantCulture, "0x{0:x2}", new object[] { num }) });
				}
			}
			catch (Exception ex)
			{
				SPDataSourceMigratorUtilitiesForTasks.log.ErrorLog("SetWMIFilestreamLevel, received exception: {0}.", new object[] { ex.Message });
				SPDataSourceMigratorUtilitiesForTasks.log.ErrorLog(ex);
				throw;
			}
			return num;
		}

		// Token: 0x0601EE8C RID: 126604 RVA: 0x00AA6B78 File Offset: 0x00AA4D78
		internal static uint GetWMIFilestreamLevel(string machineName, string instanceName, out string shareName)
		{
			shareName = string.Empty;
			SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("GetFilestreamLevel, machine name is: {0}, instance name is: {1}.", new object[] { machineName, instanceName });
			uint num = 9999U;
			if (string.IsNullOrEmpty(machineName))
			{
				machineName = ".";
			}
			if (string.IsNullOrEmpty(instanceName))
			{
				instanceName = "MSSQLSERVER";
			}
			try
			{
				ConnectionOptions connectionOptions = new ConnectionOptions();
				string text = string.Format(CultureInfo.InvariantCulture, "\\\\{0}\\root\\Microsoft\\SqlServer\\ComputerManagement10", new object[] { machineName });
				ManagementScope managementScope = new ManagementScope(text, connectionOptions);
				managementScope.Connect();
				string text2 = string.Format(CultureInfo.InvariantCulture, "select * from FilestreamSettings where InstanceName='{0}'", new object[] { instanceName });
				ObjectQuery objectQuery = new ObjectQuery(text2);
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, objectQuery);
				ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				foreach (ManagementBaseObject managementBaseObject in managementObjectCollection)
				{
					ManagementObject managementObject = (ManagementObject)managementBaseObject;
					num = (uint)managementObject.GetPropertyValue("AccessLevel");
					shareName = (string)managementObject.GetPropertyValue("ShareName");
					SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("GetFilestreamLevel, WMI level: {0} is retrieved from WMI.", new object[] { num });
					SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("GetFilestreamLevel, Share name: {0} is retrieved from WMI.", new object[] { shareName });
				}
			}
			catch (Exception ex)
			{
				SPDataSourceMigratorUtilitiesForTasks.log.ErrorLog("GetFilestreamLevel, received exception: {0}.", new object[] { ex.Message });
				SPDataSourceMigratorUtilitiesForTasks.log.ErrorLog(ex);
				throw;
			}
			return num;
		}

		// Token: 0x0601EE8D RID: 126605 RVA: 0x00AA6D44 File Offset: 0x00AA4F44
		internal static void LogProcessList(SqlSession sessionSafe)
		{
			using (SqlCommand sqlCommand = new SqlCommand("select hostname,program_name,hostprocess,cmd from master..sysProcesses"))
			{
				sqlCommand.CommandType = CommandType.Text;
				using (SqlDataReader sqlDataReader = sessionSafe.ExecuteReader(sqlCommand))
				{
					SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("Processes connected to DB:", new object[0]);
					SPDataSourceMigratorUtilitiesForTasks.log.increaseIndentLevel();
					while (sqlDataReader.Read())
					{
						SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("at host {0}, {1} with PID {2} running {3}", new object[]
						{
							sqlDataReader.GetString(0),
							sqlDataReader.GetString(1),
							sqlDataReader.GetString(2),
							sqlDataReader.GetString(3)
						});
					}
					SPDataSourceMigratorUtilitiesForTasks.log.decreaseIndentLevel();
					SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("End of process list.", new object[0]);
				}
			}
		}

		// Token: 0x0601EE8E RID: 126606 RVA: 0x00AA6E28 File Offset: 0x00AA5028
		internal static uint DatabaseSize(SqlSession session, bool totalsize)
		{
			string text = "SELECT @pages = SUM(SIZE) FROM DBO.SYSFILES";
			if (!totalsize)
			{
				text += " WHERE (status & 0x40)=0x00";
			}
			uint num;
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.CommandType = CommandType.Text;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@pages", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				session.ExecuteNonQuery(sqlCommand);
				if (DBNull.Value == sqlParameter.Value)
				{
					num = 0U;
				}
				else
				{
					num = Convert.ToUInt32(sqlParameter.Value, CultureInfo.InvariantCulture) << 3;
				}
			}
			return num;
		}

		// Token: 0x0601EE8F RID: 126607 RVA: 0x00AA6EBC File Offset: 0x00AA50BC
		internal static void ShrinkDatabase(SqlSession sessionSafe, string databaseName)
		{
			string text = "DBCC SHRINKDATABASE (@dbname, 0)";
			SqlConnection.ClearAllPools();
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(text))
				{
					sqlCommand.CommandType = CommandType.Text;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 512);
					sqlParameter.Value = databaseName;
					SPDataSourceMigratorUtilitiesForTasks.log.DebugLog(sqlCommand);
					sessionSafe.ExecuteNonQuery(sqlCommand);
				}
			}
			catch (SqlException ex)
			{
				SPDataSourceMigratorUtilitiesForTasks.log.InfoLog(string.Format(CultureInfo.InvariantCulture, "Fail to shrink database {0}, with exception {1}", new object[] { databaseName, ex }), new object[0]);
				SPDataSourceMigratorUtilitiesForTasks.log.InfoLog(ex);
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotShrinkDB0Ex1", new object[] { databaseName, ex }), ex);
			}
			SPDataSourceMigratorUtilitiesForTasks.log.DebugLog("Database is shrinked.", new object[0]);
		}

		// Token: 0x04019647 RID: 104007
		internal const string SharePointInstance = "SharePoint";

		// Token: 0x04019648 RID: 104008
		internal const string RBSDataSourceMigratorInformationName = "RBSDataSourceMigratorInformationName";

		// Token: 0x04019649 RID: 104009
		private const string SqlRegKeyPath6432 = "SOFTWARE\\WoW6432Node\\Microsoft\\Microsoft SQL Server\\SharePoint\\MSSQLServer\\CurrentVersion";

		// Token: 0x0401964A RID: 104010
		private const string SqlMajorVersion = "10";

		// Token: 0x0401964B RID: 104011
		private const string SqlCurrentVersionKey = "CurrentVersion";

		// Token: 0x0401964C RID: 104012
		private static SPDataSourceMigratorLog log = new SPDataSourceMigratorLog(typeof(SPDataSourceMigratorUtilitiesForTasks).Name);
	}
}
