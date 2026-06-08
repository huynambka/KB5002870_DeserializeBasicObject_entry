using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Access.Services.Database.DatabaseRecovery;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.DatabaseCopy;

internal class DatabaseCopyManagerForSterlingServer : IDatabaseCopyManager
{
	private enum CopyProgressQueryColumnIndex
	{
		DatabaseId,
		PercentComplete,
		ErrorCode,
		ErrorDescription,
		ErrorState,
		ErrorSeverity,
		CopyGuid
	}

	private const string CopyScript = "CREATE DATABASE {0} AS COPY OF {1}.{2}";

	private const string CopyDatabaseStateScript = "SELECT state_desc FROM sys.databases WHERE name = {0}";

	private const string CopyProgressScript = "SELECT [database_copies].[database_id], [database_copies].[percent_complete], [database_copies].[error_code], [database_copies].[error_desc], [database_copies].[error_state], [database_copies].[error_severity], [database_copies].[copy_guid] FROM [sys].[dm_database_copies] database_copies WHERE [database_copies].[database_id] = DB_ID({0}) AND [database_copies].[is_continuous_copy] = 0";

	private const int MaxWaitTimeInMinutes = 5;

	public void Copy(IDatabaseCopyContext databaseCopyContext)
	{
		try
		{
			StartDatabaseCopy(databaseCopyContext);
			WaitForCopyCompleted(databaseCopyContext);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(7952030u, ULSCat.msoulscat_ACCSRV_Administration, ex);
			throw;
		}
	}

	public void WaitForCopyCompleted(IDatabaseCopyContext databaseCopyContext)
	{
		ULS.SendTraceTag(7952031u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.WaitForCopyCompleted: Will wait until copy of database is completed: source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
		if (!WaitForCopyCompletedInternal(databaseCopyContext.TargetDatabaseServerConfiguration, databaseCopyContext.DatabaseName))
		{
			ULS.SendTraceTag(7952032u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseCopyManager.WaitForCopyCompleted: Database copy never reached completed state: source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
			throw new DatabaseProviderException(DatabaseProviderError.UndefinedError);
		}
		ULS.SendTraceTag(7952033u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.WaitForCopyCompleted: Database copy is completed: source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
	}

	internal bool StartDatabaseCopy(IDatabaseCopyContext databaseCopyContext)
	{
		try
		{
			ULS.SendTraceTag(7952034u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.StartDatabaseCopy: Starting copy for source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
			using (new RequestCache())
			{
				using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseManagement(databaseCopyContext.TargetDatabaseServerConfiguration);
				string text = databaseCopyContext.SourceServerName.Split('.')[0];
				using SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand();
				secureSqlCommand.CommandText = SqlString.Format("CREATE DATABASE {0} AS COPY OF {1}.{2}", SqlString.Constant(databaseCopyContext.DatabaseName), SqlString.Constant(text), SqlString.Constant(databaseCopyContext.DatabaseName));
				secureSqlCommand.CommandTimeout = 300;
				secureSqlCommand.ExecuteNonQuery();
			}
		}
		catch (Exception ex)
		{
			if (!(ex is SqlException) || !ex.Message.Contains("Timeout expired"))
			{
				ULS.SendExceptionTag(7952064u, ULSCat.msoulscat_ACCSRV_Database, ex, "DatabaseCopyManager.StartDatabaseCopy: Start database copy threw an exception");
				throw;
			}
			ULS.SendTraceTag(7952035u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.StartDatabaseCopy: Started copy get timeout expired for source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
		}
		ULS.SendTraceTag(7952065u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.StartDatabaseCopy: Started copy for source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
		return true;
	}

	private static void GetDatabaseCopyStatusOnServer(IDatabaseServerConfiguration databaseServerConfiguration, string databaseName, out DatabaseOperation databaseStatus)
	{
		databaseStatus = null;
		int num = 0;
		ULS.SendTraceTag(7952066u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.GetDatabaseCopyStatusOnServer: Begin. Server: {0}, database: {1}.", databaseServerConfiguration.ServerName, databaseName);
		using (new RequestCache())
		{
			using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseManagement(databaseServerConfiguration);
			using SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand();
			secureSqlCommand.CommandText = SqlString.Format("SELECT [database_copies].[database_id], [database_copies].[percent_complete], [database_copies].[error_code], [database_copies].[error_desc], [database_copies].[error_state], [database_copies].[error_severity], [database_copies].[copy_guid] FROM [sys].[dm_database_copies] database_copies WHERE [database_copies].[database_id] = DB_ID({0}) AND [database_copies].[is_continuous_copy] = 0", SqlString.Value(databaseName));
			using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReader();
			while (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(6))
				{
					ULS.SendTraceTag(7952067u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseCopyManager.GetDatabaseCopyStatusOnServer: Copy record exists for: {0}.", databaseName);
					num = (int)SqlUtil.GetValueWithDefault(sqlDataReader, CopyProgressQueryColumnIndex.PercentComplete, float.NaN);
					int valueWithDefault = SqlUtil.GetValueWithDefault(sqlDataReader, CopyProgressQueryColumnIndex.ErrorCode, 0);
					string valueWithDefault2 = SqlUtil.GetValueWithDefault(sqlDataReader, CopyProgressQueryColumnIndex.ErrorDescription, string.Empty);
					int valueWithDefault3 = SqlUtil.GetValueWithDefault(sqlDataReader, CopyProgressQueryColumnIndex.ErrorSeverity, 0);
					int valueWithDefault4 = SqlUtil.GetValueWithDefault(sqlDataReader, CopyProgressQueryColumnIndex.ErrorState, 0);
					databaseStatus = new DatabaseOperation(databaseName, valueWithDefault2, valueWithDefault, valueWithDefault3, valueWithDefault4, SqlUtil.GetValueWithDefault(sqlDataReader, CopyProgressQueryColumnIndex.CopyGuid, Guid.Empty).ToString(), num);
				}
				else
				{
					ULS.SendTraceTag(7952068u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseCopyManager.GetDatabaseCopyStatusOnServer: Copy record doesn't exist for: {0}.", databaseName);
				}
			}
		}
		ULS.SendTraceTag(7952069u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.GetDatabaseCopyStatusOnServer: End. Source: {0}; Destination: {1}; CopyStatus: {2}.", databaseServerConfiguration.ServerName, databaseName, num);
	}

	private static string GetDatabaseStateOnServer(IDatabaseServerConfiguration databaseServerConfiguration, string databaseName)
	{
		string result = null;
		ULS.SendTraceTag(7952070u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.GetDatabaseStateOnServer: Begin. Server: {0}, database: {1}.", databaseServerConfiguration.ServerName, databaseName);
		using (new RequestCache())
		{
			using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseManagement(databaseServerConfiguration);
			using SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand();
			secureSqlCommand.CommandText = SqlString.Format("SELECT state_desc FROM sys.databases WHERE name = {0}", SqlString.Value(databaseName));
			object obj = secureSqlCommand.ExecuteScalarLogged();
			if (obj != null)
			{
				result = obj.ToString().ToUpper(CultureInfo.InvariantCulture);
			}
		}
		return result;
	}

	private bool WaitForCopyCompletedInternal(IDatabaseServerConfiguration databaseServerConfiguration, string databaseName)
	{
		bool flag = false;
		int num = 0;
		int num2 = 30000;
		int num3 = 300000;
		string serverName = databaseServerConfiguration.ServerName;
		while (!flag && num <= num3)
		{
			string databaseStateOnServer = GetDatabaseStateOnServer(databaseServerConfiguration, databaseName);
			if (!string.IsNullOrEmpty(databaseStateOnServer) && databaseStateOnServer == "ONLINE")
			{
				flag = true;
				continue;
			}
			GetDatabaseCopyStatusOnServer(databaseServerConfiguration, databaseName, out var databaseStatus);
			if (databaseStatus != null)
			{
				if (string.IsNullOrEmpty(databaseStatus.State) && num >= num2)
				{
					ULS.SendTraceTag(7952071u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseCopyManager.WaitForCopyCompletedInternal: No database copy status records returned for server name:'{0}'; DatabaseName:'{1}'; WaitTime:'{2}'ms.", serverName, databaseName, num);
					flag = false;
					break;
				}
				if (databaseStatus.ErrorCode != 0)
				{
					ULS.SendTraceTag(7952072u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.WaitForCopyCompletedInternal: Database copy failed for server name:'{0}'; database name:'{1}'; ErrorCode:'{2}'; Error:'{3}'.", serverName, databaseName, databaseStatus.ErrorCode, databaseStatus.Error);
					flag = false;
					break;
				}
				if (databaseStatus.PercentComplete == 100)
				{
					flag = true;
					ULS.SendTraceTag(7952073u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.WaitForCopyCompletedInternal: Database copy completed for server name:'{0}'; database name:'{1}'.", serverName, databaseStatus.DatabaseName);
					continue;
				}
			}
			Thread.Sleep(5000);
			num += 5000;
		}
		if (!flag)
		{
			ULS.SendTraceTag(7952074u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseCopyManager.WaitForCopyCompletedInternal: server name:'{0}'; DatabaseName:'{1}'; copyInCompletedState:'{2}'.", serverName, databaseName, flag);
		}
		return flag;
	}
}
