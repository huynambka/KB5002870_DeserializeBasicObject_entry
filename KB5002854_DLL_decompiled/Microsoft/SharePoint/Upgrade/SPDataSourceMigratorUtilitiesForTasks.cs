using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Management;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigratorUtilitiesForTasks
{
	internal const string SharePointInstance = "SharePoint";

	internal const string RBSDataSourceMigratorInformationName = "RBSDataSourceMigratorInformationName";

	private const string SqlRegKeyPath6432 = "SOFTWARE\\WoW6432Node\\Microsoft\\Microsoft SQL Server\\SharePoint\\MSSQLServer\\CurrentVersion";

	private const string SqlMajorVersion = "10";

	private const string SqlCurrentVersionKey = "CurrentVersion";

	private static SPDataSourceMigratorLog log = new SPDataSourceMigratorLog(typeof(SPDataSourceMigratorUtilitiesForTasks).Name);

	internal static void ChangeDatabaseAccess(SqlSession sessionSafe, string databaseName, string newAccess)
	{
		log.DebugLog("Change database " + databaseName + "'s access level to " + newAccess);
		try
		{
			string cmdText = "ALTER DATABASE " + SqlSession.QuoteIdentifier(databaseName) + " SET " + newAccess + " WITH ROLLBACK IMMEDIATE";
			SqlConnection.ClearAllPools();
			using (SqlCommand sqlCommand = new SqlCommand(cmdText))
			{
				sqlCommand.CommandType = CommandType.Text;
				sessionSafe.ExecuteNonQuery(sqlCommand);
			}
			SqlConnection.ClearAllPools();
		}
		catch (Exception ex)
		{
			log.ErrorLog(ex);
			LogProcessList(sessionSafe);
			throw;
		}
	}

	private static void DeleteDatabaseEx(SqlSession sessionSafe, string databaseName)
	{
		if (databaseName == null)
		{
			return;
		}
		SqlConnection.ClearAllPools();
		try
		{
			ChangeDatabaseAccess(sessionSafe, databaseName, "SINGLE_USER");
		}
		catch (SqlException ex)
		{
			log.InfoLog("Can not change database acess to read_only : {0}", ex);
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("MSDB.DBO.SP_DELETE_DATABASE_BACKUPHISTORY");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@database_name", databaseName));
			log.DebugLog(sqlCommand);
			sessionSafe.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex2)
		{
			log.InfoLog("Error in SP_DELETE_DATABASE_BACKUPHISTORY");
			log.InfoLog(ex2);
		}
		string cmdText = string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM SYS.DATABASES WHERE NAME = @databasename) DROP DATABASE {0}", new object[1] { SqlSession.QuoteIdentifier(databaseName) });
		using SqlCommand sqlCommand2 = new SqlCommand(cmdText);
		sqlCommand2.CommandType = CommandType.Text;
		sqlCommand2.Parameters.Add(new SqlParameter("@databasename", databaseName));
		log.DebugLog("Delete database query is going to be run for {0}!", databaseName);
		log.DebugLog(sqlCommand2);
		sessionSafe.ExecuteNonQuery(sqlCommand2);
		log.DebugLog("Database {0} is deleted...", databaseName);
	}

	internal static void DeleteDatabase(SqlSession sessionSafe, string databaseName)
	{
		SPDataSourceMigratorException.ThrowExIfNullArg(sessionSafe, "sessionSafe", "DeleteDatabase");
		try
		{
			DeleteDatabaseEx(sessionSafe, databaseName);
		}
		catch (SqlException ex)
		{
			log.DebugLog("First attemp to delete database failed :{0}", ex);
			try
			{
				Thread.Sleep(2000);
				DeleteDatabaseEx(sessionSafe, databaseName);
			}
			catch (SqlException ex2)
			{
				log.InfoLog("Second attemp to delete database failed :{0}", ex2);
				log.InfoLog(ex2);
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotDeleteDB0Ex1", databaseName, ex2), ex2);
			}
		}
	}

	internal static string SQLDataDir(SqlSession sessionSafe)
	{
		using SqlCommand sqlCommand = new SqlCommand(" SELECT NAME, FILENAME, FILEID FROM DBO.SYSFILES ORDER BY FILEID ");
		sqlCommand.CommandType = CommandType.Text;
		using SqlDataReader sqlDataReader = sessionSafe.ExecuteReader(sqlCommand);
		log.DebugLog(sqlCommand);
		if (!sqlDataReader.Read())
		{
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("NoDataInMasterSysfiles"));
		}
		string text = sqlDataReader.GetValue(1).ToString().Trim();
		log.DebugLog("Read value(filename) from DB is {0}", text);
		return Path.GetDirectoryName(text);
	}

	internal static long SetWMIFilestreamLevel(string machineName, string instanceName, string level, string shareName)
	{
		log.DebugLog("SetWMIFilestreamLevel, machine name: {0}, instance name: {1}.", machineName, instanceName);
		log.DebugLog("SetWMIFilestreamLevel, requested WMI level: {0}, share name: {1}.", level, shareName);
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
			ConnectionOptions options = new ConnectionOptions();
			string path = string.Format(CultureInfo.InvariantCulture, "\\\\{0}\\root\\Microsoft\\SqlServer\\ComputerManagement10", new object[1] { machineName });
			ManagementScope managementScope = new ManagementScope(path, options);
			managementScope.Connect();
			string query = string.Format(CultureInfo.InvariantCulture, "select * from FilestreamSettings where InstanceName='{0}'", new object[1] { instanceName });
			ObjectQuery query2 = new ObjectQuery(query);
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, query2);
			ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementObject item in managementObjectCollection)
			{
				ManagementBaseObject methodParameters = item.GetMethodParameters("EnableFilestream");
				int num2 = Convert.ToInt32(level, CultureInfo.InvariantCulture);
				methodParameters.SetPropertyValue("AccessLevel", num2);
				methodParameters.SetPropertyValue("ShareName", shareName);
				ManagementBaseObject managementBaseObject = item.InvokeMethod("EnableFilestream", methodParameters, null);
				object propertyValue = managementBaseObject.GetPropertyValue("ReturnValue");
				num = Convert.ToInt64(propertyValue, CultureInfo.InvariantCulture);
				log.DebugLog("SetWMIFilestreamLevel, WMI returned {0}", string.Format(CultureInfo.InvariantCulture, "0x{0:x2}", new object[1] { num }));
			}
			return num;
		}
		catch (Exception ex)
		{
			log.ErrorLog("SetWMIFilestreamLevel, received exception: {0}.", ex.Message);
			log.ErrorLog(ex);
			throw;
		}
	}

	internal static uint GetWMIFilestreamLevel(string machineName, string instanceName, out string shareName)
	{
		shareName = string.Empty;
		log.DebugLog("GetFilestreamLevel, machine name is: {0}, instance name is: {1}.", machineName, instanceName);
		uint num = 9999u;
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
			ConnectionOptions options = new ConnectionOptions();
			string path = string.Format(CultureInfo.InvariantCulture, "\\\\{0}\\root\\Microsoft\\SqlServer\\ComputerManagement10", new object[1] { machineName });
			ManagementScope managementScope = new ManagementScope(path, options);
			managementScope.Connect();
			string query = string.Format(CultureInfo.InvariantCulture, "select * from FilestreamSettings where InstanceName='{0}'", new object[1] { instanceName });
			ObjectQuery query2 = new ObjectQuery(query);
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, query2);
			ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementObject item in managementObjectCollection)
			{
				num = (uint)item.GetPropertyValue("AccessLevel");
				shareName = (string)item.GetPropertyValue("ShareName");
				log.DebugLog("GetFilestreamLevel, WMI level: {0} is retrieved from WMI.", num);
				log.DebugLog("GetFilestreamLevel, Share name: {0} is retrieved from WMI.", shareName);
			}
			return num;
		}
		catch (Exception ex)
		{
			log.ErrorLog("GetFilestreamLevel, received exception: {0}.", ex.Message);
			log.ErrorLog(ex);
			throw;
		}
	}

	internal static void LogProcessList(SqlSession sessionSafe)
	{
		using SqlCommand sqlCommand = new SqlCommand("select hostname,program_name,hostprocess,cmd from master..sysProcesses");
		sqlCommand.CommandType = CommandType.Text;
		using SqlDataReader sqlDataReader = sessionSafe.ExecuteReader(sqlCommand);
		log.DebugLog("Processes connected to DB:");
		log.increaseIndentLevel();
		while (sqlDataReader.Read())
		{
			log.DebugLog("at host {0}, {1} with PID {2} running {3}", sqlDataReader.GetString(0), sqlDataReader.GetString(1), sqlDataReader.GetString(2), sqlDataReader.GetString(3));
		}
		log.decreaseIndentLevel();
		log.DebugLog("End of process list.");
	}

	internal static uint DatabaseSize(SqlSession session, bool totalsize)
	{
		string text = "SELECT @pages = SUM(SIZE) FROM DBO.SYSFILES";
		if (!totalsize)
		{
			text += " WHERE (status & 0x40)=0x00";
		}
		using SqlCommand sqlCommand = new SqlCommand(text);
		sqlCommand.CommandType = CommandType.Text;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@pages", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		session.ExecuteNonQuery(sqlCommand);
		if (DBNull.Value == sqlParameter.Value)
		{
			return 0u;
		}
		return Convert.ToUInt32(sqlParameter.Value, CultureInfo.InvariantCulture) << 3;
	}

	internal static void ShrinkDatabase(SqlSession sessionSafe, string databaseName)
	{
		string cmdText = "DBCC SHRINKDATABASE (@dbname, 0)";
		SqlConnection.ClearAllPools();
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.Text;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 512);
			sqlParameter.Value = databaseName;
			log.DebugLog(sqlCommand);
			sessionSafe.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			log.InfoLog(string.Format(CultureInfo.InvariantCulture, "Fail to shrink database {0}, with exception {1}", new object[2] { databaseName, ex }));
			log.InfoLog(ex);
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotShrinkDB0Ex1", databaseName, ex), ex);
		}
		log.DebugLog("Database is shrinked.");
	}
}
