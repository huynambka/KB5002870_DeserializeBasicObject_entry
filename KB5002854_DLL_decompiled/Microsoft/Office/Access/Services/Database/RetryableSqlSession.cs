using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Access.Services.Database;

internal sealed class RetryableSqlSession : SqlSession
{
	private ISqlConnectionFactory m_sqlConnection;

	private bool m_isTransactionPresent;

	protected override int MaximumRetryCount => 4;

	internal bool IsTransactionPresent
	{
		get
		{
			return m_isTransactionPresent;
		}
		set
		{
			m_isTransactionPresent = value;
		}
	}

	internal RetryableSqlSession(string connectionString, ISqlConnectionFactory sqlConnection)
		: base(connectionString)
	{
		if ((m_sqlConnection = sqlConnection) == null)
		{
			throw new ArgumentNullException("sqlConnection", "The SqlConnection cannot be null when creating a new SecureSqlSession.");
		}
		IsSqlAzure = DataHost.ServerIsSQLAzure(m_sqlConnection.Connection);
	}

	internal SqlConnection GetCurrentSqlConnection()
	{
		return ((IUnsafeSqlConnection)m_sqlConnection.Connection).UnsafeSqlConnection;
	}

	protected override SqlConnection OpenConnection()
	{
		if (m_sqlConnection != null && m_sqlConnection.Connection.State != ConnectionState.Open)
		{
			if (m_isTransactionPresent)
			{
				throw new ConnectionRetryException(AccessServerMessageId.InternalError);
			}
			m_sqlConnection.ResetConnection();
		}
		return GetCurrentSqlConnection();
	}

	protected override void CloseConnection(SqlConnection connection)
	{
	}

	protected override void OnExecuteReader(ref CommandBehavior behavior)
	{
	}

	internal override bool ShouldRetryForException(SqlException se)
	{
		if (base.ShouldRetryForException(se))
		{
			return true;
		}
		switch (se.Number)
		{
		case 64:
		case 1205:
		case 40501:
		case 40627:
			return true;
		default:
			return false;
		}
	}
}
