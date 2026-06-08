using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal static class SqlClientExtensions
{
	internal const int ERROR_EXCEPTION_CONSUMED = -2;

	public static int ExecuteNonQueryLogged(this SecureSqlCommand command, SqlCommandScope scope = null)
	{
		DateTime now = DateTime.Now;
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteNonQuery);
		monitoredScopeToLogResponseData.AppendNote(command);
		try
		{
			LogSqlCommand(command, scope);
			ULS.PerfmonIncrement(PCID.AsAdsActiveDataStoreRequests, 1L);
			ULS.PerfmonEvent(PCID.AsAdsDataStoreRequestsPerSecond);
			long ticks = DateTime.Now.Ticks;
			try
			{
				using (new MonitorCommandExecutionScope(command))
				{
					return command.ExecuteNonQuery();
				}
			}
			finally
			{
				PerfmonUtilities.SetDurationTicks(PCID.AsAdsDataStoreRequestsAvgRequestTime, PCID.AsAdsDataStoreRequestsAvgRequestTimeBase, ticks);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(312610u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Exception thrown executing SQL statement. Exception {{{0}}}.", ex);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			throw;
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.AsAdsActiveDataStoreRequests, -1L);
		}
	}

	public static int TryExecuteNonQueryLogged(this SecureSqlCommand command)
	{
		try
		{
			return command.ExecuteNonQueryLogged();
		}
		catch (Exception ex)
		{
			if (ex is SqlException || ex is ConnectionRetryException)
			{
				ULS.SendTraceWithCallStackTag(3445857u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "TryExecuteNonQueryLogged: Consuming {0}. Exception: {{{1}}}.", ex.GetType(), ex);
				return -2;
			}
			throw;
		}
	}

	public static void ExecuteMultipleNonQueryLogged(SecureSqlCommand command, SqlCommandScope scope, IEnumerable<SqlString> tsqlScripts)
	{
		foreach (SqlString tsqlScript in tsqlScripts)
		{
			command.CommandText = tsqlScript;
			command.CommandType = CommandType.Text;
			command.ExecuteNonQueryLogged(scope);
		}
	}

	public static SqlDataReader ExecuteReaderLogged(this SecureSqlCommand command, SqlCommandScope scope = null)
	{
		DateTime now = DateTime.Now;
		try
		{
			LogSqlCommand(command, scope);
			ULS.PerfmonIncrement(PCID.AsAdsActiveDataStoreRequests, 1L);
			ULS.PerfmonEvent(PCID.AsAdsDataStoreRequestsPerSecond);
			long ticks = DateTime.Now.Ticks;
			try
			{
				using (new MonitorCommandExecutionScope(command))
				{
					return command.ExecuteReader();
				}
			}
			finally
			{
				PerfmonUtilities.SetDurationTicks(PCID.AsAdsDataStoreRequestsAvgRequestTime, PCID.AsAdsDataStoreRequestsAvgRequestTimeBase, ticks);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(852634u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Exception thrown executing SQL statement. Exception {{{0}}}.", ex);
			throw;
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.AsAdsActiveDataStoreRequests, -1L);
		}
	}

	public static SqlDataReader ExecuteReaderLogged(this SecureSqlCommand command, CommandBehavior behavior, SqlCommandScope scope = null)
	{
		DateTime now = DateTime.Now;
		try
		{
			LogSqlCommand(command, scope);
			ULS.PerfmonIncrement(PCID.AsAdsActiveDataStoreRequests, 1L);
			ULS.PerfmonEvent(PCID.AsAdsDataStoreRequestsPerSecond);
			long ticks = DateTime.Now.Ticks;
			try
			{
				using (new MonitorCommandExecutionScope(command))
				{
					return command.ExecuteReader(behavior);
				}
			}
			finally
			{
				PerfmonUtilities.SetDurationTicks(PCID.AsAdsDataStoreRequestsAvgRequestTime, PCID.AsAdsDataStoreRequestsAvgRequestTimeBase, ticks);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(852635u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Exception thrown executing SQL statement. Exception {{{0}}}.", ex);
			throw;
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.AsAdsActiveDataStoreRequests, -1L);
		}
	}

	public static object ExecuteScalarLogged(this SecureSqlCommand command, SqlCommandScope scope = null)
	{
		DateTime now = DateTime.Now;
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteScalar);
		try
		{
			LogSqlCommand(command, scope);
			ULS.PerfmonIncrement(PCID.AsAdsActiveDataStoreRequests, 1L);
			ULS.PerfmonEvent(PCID.AsAdsDataStoreRequestsPerSecond);
			long ticks = DateTime.Now.Ticks;
			monitoredScopeToLogResponseData.AppendNote(command);
			try
			{
				using (new MonitorCommandExecutionScope(command))
				{
					return command.ExecuteScalar();
				}
			}
			finally
			{
				PerfmonUtilities.SetDurationTicks(PCID.AsAdsDataStoreRequestsAvgRequestTime, PCID.AsAdsDataStoreRequestsAvgRequestTimeBase, ticks);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(852636u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Exception thrown executing SQL statement. Exception {{{0}}}.", ex);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			throw;
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.AsAdsActiveDataStoreRequests, -1L);
		}
	}

	public static int FillLogged(this SecureSqlDataAdapter adapter, DataSet dataSet, SqlCommandScope scope = null)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.Fill);
		try
		{
			LogSqlCommand(adapter.SelectCommand, scope);
			ULS.PerfmonIncrement(PCID.AsAdsActiveDataStoreRequests, 1L);
			ULS.PerfmonEvent(PCID.AsAdsDataStoreRequestsPerSecond);
			long ticks = DateTime.Now.Ticks;
			monitoredScopeToLogResponseData.AppendNote(adapter.SelectCommand);
			try
			{
				using (new MonitorCommandExecutionScope(adapter.SelectCommand))
				{
					return adapter.Fill(dataSet);
				}
			}
			finally
			{
				PerfmonUtilities.SetDurationTicks(PCID.AsAdsDataStoreRequestsAvgRequestTime, PCID.AsAdsDataStoreRequestsAvgRequestTimeBase, ticks);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(852637u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Exception thrown executing SQL statement. Exception {{{0}}}.", ex);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			throw;
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.AsAdsActiveDataStoreRequests, -1L);
		}
	}

	public static int FillLogged(this SecureSqlCommand command, DataSet dataSet, SqlCommandScope scope = null)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.Fill);
		try
		{
			LogSqlCommand(command, scope);
			monitoredScopeToLogResponseData.AppendNote(command);
			using (new MonitorCommandExecutionScope(command))
			{
				return command.Fill(dataSet);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1701774u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Exception thrown executing SQL statement. Exception {{{0}}}.", ex);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			throw;
		}
	}

	public static int NonRetryableExecuteNonQueryLogged(this SecureSqlCommand command, SqlCommandScope scope = null)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.NonRetryableExecuteNonQuery);
		try
		{
			LogSqlCommand(command, scope);
			if (command is RetryableSqlCommand retryableSqlCommand)
			{
				using (new MonitorCommandExecutionScope(command))
				{
					int result = retryableSqlCommand.NonRetryableExecuteNonQuery();
					monitoredScopeToLogResponseData.AppendNote(command);
					return result;
				}
			}
			using (new MonitorCommandExecutionScope(command))
			{
				return command.ExecuteNonQuery();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1701775u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Exception thrown executing SQL statement. Exception {{{0}}}.", ex);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			throw;
		}
	}

	private static void LogSqlCommand(SecureSqlCommand command, SqlCommandScope scope)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(267469u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "CommandType={0}; CommandText={1}; Parameters=[{2}]{3}; ConnectionString=[{4}]", command.CommandType, command.CommandTextForUsageDB, GetParameterStringForLogging(command.Parameters), scope, (command.Connection != null) ? SqlUtil.SanitizeSqlConnectionString(command.Connection.ConnectionString) : "NULL");
		}
	}

	private static string GetParameterStringForLogging(SqlParameterCollection paramColl)
	{
		if (paramColl == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(paramColl.Count * 20);
		foreach (SqlParameter item in paramColl)
		{
			stringBuilder.Append(item.ParameterName).Append("=");
			object value = (IsPasswordParameter(item.ParameterName) ? "<SCRUBBED_TEXT>" : ((item.Value != null) ? StringUtilities.ToScrubString(item.Value.ToString()) : item.Value));
			stringBuilder.Append(value);
			if (item != paramColl[paramColl.Count - 1])
			{
				stringBuilder.Append(", ");
			}
		}
		return stringBuilder.ToString();
	}

	private static bool IsPasswordParameter(string paramName)
	{
		List<string> list = new List<string>();
		list.Add("password");
		list.Add("passphrase");
		list.Add("pwd");
		list.Add("secret");
		List<string> list2 = list;
		bool flag = false;
		foreach (string item in list2)
		{
			flag = paramName.IndexOf(item, StringComparison.OrdinalIgnoreCase) >= 0;
			if (flag)
			{
				break;
			}
		}
		return flag;
	}
}
