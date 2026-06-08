using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class SqlScriptBatcher
{
	private static readonly string[] DataDefinitionStatements = new string[3] { "CREATE", "ALTER", "DROP" };

	private SecureSqlConnection m_connection;

	private SqlCommandScope m_scope;

	private int DefaultCommandTimeout = ApplicationHost.SessionHost.Settings.QueryTimeout;

	public SqlScriptBatcher(SecureSqlConnection connection)
	{
		if ((m_connection = connection) == null)
		{
			throw new ArgumentNullException("connection");
		}
	}

	public SqlScriptBatcher(SecureSqlConnection connection, SqlCommandScope scope)
		: this(connection)
	{
		m_scope = scope;
	}

	public int ExecuteScript(SqlString script)
	{
		return ExecuteScript(script, null, DefaultCommandTimeout);
	}

	public int ExecuteScript(SqlString script, int commandTimeout)
	{
		return ExecuteScript(script, null, commandTimeout);
	}

	public int ExecuteScript(SqlString script, SqlTransaction transaction, int commandTimeout)
	{
		return ExecuteScript(script, transaction, logScript: true, commandTimeout);
	}

	public int ExecuteScript(SqlString script, SqlTransaction transaction, bool logScript)
	{
		return ExecuteScript(script, transaction, logScript, DefaultCommandTimeout);
	}

	public int ExecuteScript(SqlString script, SqlTransaction transaction, bool logScript, int commandTimeout)
	{
		ULS.SendTraceTag(128331u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "Executing T-SQL script.");
		int num = 0;
		using (SecureSqlCommand secureSqlCommand = m_connection.CreateCommand())
		{
			secureSqlCommand.CommandTimeout = commandTimeout;
			if (transaction != null)
			{
				secureSqlCommand.Transaction = transaction;
			}
			foreach (SqlString scriptBatch in GetScriptBatches(script))
			{
				int num2 = ExecuteBatch(secureSqlCommand, scriptBatch, m_scope, logScript);
				if (0 < num2)
				{
					num += num2;
				}
			}
		}
		ULS.SendTraceTag(128332u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "T-SQL script execution completed successfully.");
		return num;
	}

	public int ExecuteScriptWithDeferredErrors(SqlString script, bool ignoreErrors, params SqlParameter[] parameters)
	{
		return ExecuteScriptWithDeferredErrors(script, ignoreErrors, logScript: true, parameters);
	}

	public int ExecuteScriptWithDeferredErrors(SqlString script, bool ignoreErrors, bool logScript, params SqlParameter[] parameters)
	{
		ULS.SendTraceTag(128333u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "Executing T-SQL script, ignoring batch errors.");
		List<Exception> list = new List<Exception>();
		int num = 0;
		using (SecureSqlCommand secureSqlCommand = m_connection.CreateCommand())
		{
			if (parameters != null)
			{
				secureSqlCommand.Parameters.AddRange(parameters);
			}
			foreach (SqlString scriptBatch in GetScriptBatches(script))
			{
				try
				{
					int num2 = ExecuteBatch(secureSqlCommand, scriptBatch, m_scope, logScript);
					if (0 < num2)
					{
						num += num2;
					}
				}
				catch (Exception ex)
				{
					if (ignoreErrors)
					{
						ULS.SendTraceTag(128334u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "An error occurred executing a T-SQL batch: {0}", ex);
					}
					else
					{
						ULS.SendExceptionTag(128335u, ULSCat.msoulscat_ACCSRV_Database, ex);
						list.Add(ex);
					}
				}
			}
		}
		if (list.Count != 0)
		{
			ULS.SendTraceTag(128336u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "A T-SQL script was executed with batch failures. Failure Count: '{0}'.", list.Count);
			throw new SqlScriptBatchingException(list.ToArray());
		}
		ULS.SendTraceTag(128337u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "Completed T-SQL script execution. Failed Batch Count: '{0}'.", list.Count);
		return num;
	}

	public IList<DataSet> ExecuteScriptWithResults(SqlString script, params SqlParameter[] parameters)
	{
		ULS.SendTraceTag(128339u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "Executing T-SQL script with result sets.");
		List<DataSet> list = new List<DataSet>();
		using (SecureSqlCommand secureSqlCommand = m_connection.CreateCommand())
		{
			if (parameters != null)
			{
				secureSqlCommand.Parameters.AddRange(parameters);
			}
			try
			{
				foreach (SqlString scriptBatch in GetScriptBatches(script))
				{
					list.Add(ExecuteBatchWithResults(secureSqlCommand, scriptBatch, m_scope));
				}
			}
			catch
			{
				ULS.SendTraceTag(128340u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "A T-SQL script with result sets failed to execute.");
				throw;
			}
		}
		ULS.SendTraceTag(128341u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "T-SQL script with result sets execution completed successfully.");
		return new ReadOnlyCollection<DataSet>(list);
	}

	public void ExecuteDynamicScript(SqlString script)
	{
		ExecuteDynamicScript(script, null);
	}

	public void ExecuteDynamicScript(SqlString script, SqlTransaction transaction)
	{
		ExecuteDynamicScript(script, transaction, logScript: true);
	}

	public void ExecuteDynamicScript(SqlString script, SqlTransaction transaction, bool logScript)
	{
		ULS.SendTraceTag(1861786u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "Executing dynamic T-SQL script.");
		using (SecureSqlCommand secureSqlCommand = m_connection.CreateCommand())
		{
			if (transaction != null)
			{
				secureSqlCommand.Transaction = transaction;
			}
			ExecuteBatch(secureSqlCommand, SplitAndGetDynamicBatch(script), m_scope, logScript);
		}
		ULS.SendTraceTag(1861787u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "Dynamic T-SQL script execution completed successfully.");
	}

	public static IList<SqlString> GetScriptBatches(SqlString script)
	{
		List<SqlString> list = new List<SqlString>(SqlString.RegexSplit(script, "^\\s*GO\\s*$", RegexOptions.IgnoreCase | RegexOptions.Multiline));
		list.Remove(SqlString.Empty);
		return new ReadOnlyCollection<SqlString>(list);
	}

	public static SqlString SplitAndGetDynamicBatch(SqlString script)
	{
		return GetDynamicBatch(GetScriptBatches(script));
	}

	public static SqlString GetDynamicBatch(IList<SqlString> scripts)
	{
		if (scripts == null || scripts.Count() == 0)
		{
			return SqlString.Empty;
		}
		return scripts.Aggregate(SqlString.Constant("SET NOCOUNT ON;\n"), (SqlString dynamicBatch, SqlString batch) => dynamicBatch + SqlString.Format("EXEC sp_executesql {0};\n", SqlString.Value(batch)));
	}

	private static int ExecuteBatch(SecureSqlCommand command, SqlString batch, SqlCommandScope scope, bool logBatch)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = batch;
		if (logBatch)
		{
			return command.ExecuteNonQueryLogged(scope);
		}
		return command.ExecuteNonQuery();
	}

	private static DataSet ExecuteBatchWithResults(SecureSqlCommand command, SqlString batch, SqlCommandScope scope)
	{
		command.CommandText = batch;
		DataSet dataSet = new DataSet();
		command.FillLogged(dataSet, scope);
		return dataSet;
	}

	private static bool ContainsDataDefinitions(string script)
	{
		script = Regex.Replace(script, "'(\\n|.)*'", (Match match) => string.Empty, RegexOptions.IgnoreCase | RegexOptions.Multiline);
		string[] dataDefinitionStatements = DataDefinitionStatements;
		foreach (string text in dataDefinitionStatements)
		{
			if (Regex.IsMatch(script, string.Format(CultureInfo.InvariantCulture, "(^|;|\\s+){0}\\s+", new object[1] { text }), RegexOptions.IgnoreCase | RegexOptions.Multiline))
			{
				return true;
			}
		}
		return false;
	}
}
