using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class SecureSqlConnection : SecureSqlCommand.ISqlCommandGet, IUnsafeSqlConnection, IDisposable
{
	private SqlConnection m_connection;

	internal ConnectionState State => m_connection.State;

	internal string DataSource => m_connection.DataSource;

	internal string ConnectionString => m_connection.ConnectionString;

	SqlConnection IUnsafeSqlConnection.UnsafeSqlConnection => m_connection;

	internal SecureSqlConnection(SqlConnection connection)
	{
		m_connection = connection;
	}

	internal SecureSqlConnection(string connectionString)
		: this(new SqlConnection(connectionString))
	{
		if (!string.IsNullOrWhiteSpace(connectionString) && ULS.ShouldTrace(ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1431552u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "Opening secure connection using connection string: {0}", SqlUtil.SanitizeSqlConnectionString(connectionString));
		}
	}

	public void Dispose()
	{
		m_connection.Dispose();
	}

	internal void Open()
	{
		try
		{
			m_connection.Open();
		}
		catch (SqlException ex)
		{
			TdsPing.TestConnection(this);
			ULS.SendTraceWithCallStackTag(2163412u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Exception thrown opening a SQL connection. Exception {{{0}}}.", ex);
			throw;
		}
	}

	internal void Close()
	{
		m_connection.Close();
	}

	internal virtual SecureSqlCommand CreateCommand()
	{
		return CreateNonRetryableCommand();
	}

	internal SecureSqlCommand CreateNonRetryableCommand()
	{
		return new SecureSqlCommand(this);
	}

	internal SqlTransaction BeginTransaction()
	{
		return m_connection.BeginTransaction();
	}

	internal SqlTransaction BeginTransaction(IsolationLevel iso)
	{
		return m_connection.BeginTransaction(iso);
	}

	internal SqlTransaction BeginTransaction(string transactionName)
	{
		return m_connection.BeginTransaction(transactionName);
	}

	internal SqlTransaction BeginTransaction(IsolationLevel iso, string transactionName)
	{
		return m_connection.BeginTransaction(iso, transactionName);
	}

	internal SqlBulkCopy GetSqlBulkCopyInstance(SqlBulkCopyOptions options, SqlTransaction transaction)
	{
		return new SqlBulkCopy(m_connection, options, transaction);
	}

	SqlCommand SecureSqlCommand.ISqlCommandGet.GetSqlCommand()
	{
		return m_connection.CreateCommand();
	}
}
