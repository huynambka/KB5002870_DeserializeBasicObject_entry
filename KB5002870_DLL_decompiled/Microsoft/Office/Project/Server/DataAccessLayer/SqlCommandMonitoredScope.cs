using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class SqlCommandMonitoredScope : SPMonitoredScope
{
	public static SPMonitoredScope GetInstance(string commandContext, SqlCommand command, DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider, bool includeCommandText = true)
	{
		ValidateSchemaUsage(command, store, sessionProvider);
		string scopeName = ((!includeCommandText) ? string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2] { commandContext, command.CommandType }) : string.Format(CultureInfo.InvariantCulture, "{0} -- {1}({2})", new object[3] { commandContext, command.CommandText, command.CommandType }));
		return GetInstance(scopeName);
	}

	public static SPMonitoredScope GetInstance(string commandContext, string sqlQueryText, DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
	{
		ValidateSchemaUsage(sqlQueryText, CommandType.Text, store, sessionProvider);
		string scopeName = string.Format(CultureInfo.InvariantCulture, "{0} -- {1}(Text)", new object[2] { commandContext, sqlQueryText });
		return GetInstance(scopeName);
	}

	public static SPMonitoredScope GetInstance(string commandContext, SqlDataAdapter sqlAdapter, DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
	{
		ValidateSchemaUsage(sqlAdapter, store, sessionProvider);
		return GetInstance(commandContext);
	}

	public static SPMonitoredScope GetInstanceForBatch(string batchName)
	{
		return (SPMonitoredScope)(object)new SqlCommandMonitoredScope(string.Format(CultureInfo.InvariantCulture, "BATCH:{0}", new object[1] { batchName }));
	}

	private static SPMonitoredScope GetInstance(string scopeName)
	{
		return (SPMonitoredScope)(object)new SqlCommandMonitoredScope(scopeName);
	}

	private static void ValidateSchemaUsage(SqlDataAdapter sqlAdapter, DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
	{
		if (sqlAdapter.InsertCommand != null)
		{
			ValidateSchemaUsage(sqlAdapter.InsertCommand.CommandText, sqlAdapter.InsertCommand.CommandType, store, sessionProvider);
		}
		if (sqlAdapter.UpdateCommand != null)
		{
			ValidateSchemaUsage(sqlAdapter.UpdateCommand.CommandText, sqlAdapter.UpdateCommand.CommandType, store, sessionProvider);
		}
		if (sqlAdapter.DeleteCommand != null)
		{
			ValidateSchemaUsage(sqlAdapter.DeleteCommand.CommandText, sqlAdapter.DeleteCommand.CommandType, store, sessionProvider);
		}
	}

	private static void ValidateSchemaUsage(SqlCommand command, DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
	{
		ValidateSchemaUsage(command.CommandText, command.CommandType, store, sessionProvider);
	}

	private static void ValidateSchemaUsage(string sqlQueryText, CommandType commandType, DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
	{
		if (!SchemaQualifiedUtilities.IsCommandMissingExpectedSchema(store.GetSchemaName(sessionProvider), sqlQueryText))
		{
			return;
		}
		if (TemporaryDatabaseUtilities.IsTempdbCommand(sqlQueryText, commandType))
		{
			ULS.SendTraceTag(1836200818u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Temporary Database Query: SQL command: {0} ({1})", sqlQueryText, commandType);
			return;
		}
		ULS.SendTraceTag(1836200819u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Missing Schema ({0}): the expected schema qualification is not present in the SQL command: {1} ({2}) {3}", store.GetSchemaName(sessionProvider), sqlQueryText, commandType, GetStackTrace());
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = sqlQueryText;
		sqlCommand.CommandType = commandType;
		using SqlCommand command = sqlCommand;
		SchemaQualifiedUtilities.OnCommandMissingSchema(command);
	}

	internal static string GetStackTrace()
	{
		string text = string.Empty;
		try
		{
			text = Environment.StackTrace;
		}
		catch (ArgumentOutOfRangeException)
		{
		}
		if (string.IsNullOrEmpty(text))
		{
			return "Stack trace not available";
		}
		return text;
	}

	private SqlCommandMonitoredScope(string scopeName)
		: base("Project Server SubDal:" + scopeName, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0])
	{
	}
}
