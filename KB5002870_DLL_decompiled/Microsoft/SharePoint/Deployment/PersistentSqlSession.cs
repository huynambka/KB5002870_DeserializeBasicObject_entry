using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal sealed class PersistentSqlSession : SqlSession, IDisposable
{
	private SqlConnection m_connection;

	private string m_databaseName;

	private bool m_disposed;

	protected override int MaximumRetryCount => 0;

	public PersistentSqlSession(string connectionString, SqlPartitionKey partitionKey)
		: base(connectionString, partitionKey)
	{
	}

	public PersistentSqlSession(string connectionString, SqlSessionIdentity identity, SqlPartitionKey partitionKey)
		: base(connectionString, identity, partitionKey)
	{
	}

	public PersistentSqlSession(string connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, SqlPartitionKey partitionKey)
		: base(connectionString, identity, minCmdTimeout, bindReqGuid, partitionKey)
	{
	}

	public PersistentSqlSession(string connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool isSqlAzure, SqlPartitionKey partitionKey)
		: base(connectionString, identity, minCmdTimeout, bindReqGuid, isSqlAzure, partitionKey)
	{
	}

	public PersistentSqlSession(SqlSession sqlSess)
		: base(sqlSess)
	{
	}

	public void Dispose()
	{
		if (m_disposed)
		{
			return;
		}
		GC.SuppressFinalize(this);
		try
		{
			if (m_connection != null)
			{
				m_connection.Close();
			}
		}
		finally
		{
			m_connection = null;
		}
		m_disposed = true;
	}

	public void ChangeToOriginalDatabase()
	{
		if (m_databaseName != null)
		{
			m_connection.ChangeDatabase(m_databaseName);
		}
	}

	protected override SqlConnection OpenConnection()
	{
		if (m_connection == null)
		{
			m_connection = base.OpenConnection();
			if (m_databaseName == null)
			{
				m_databaseName = m_connection.Database;
			}
		}
		return m_connection;
	}

	protected override void CloseConnection(SqlConnection sqlConnection)
	{
	}

	protected override void OnExecuteReader(ref CommandBehavior behavior)
	{
		base.OnExecuteReader(ref behavior);
		behavior &= ~CommandBehavior.CloseConnection;
	}

	protected override void LogException(Exception exception, SqlConnection sqlConnection)
	{
		if (!(exception is SqlException { Number: 266 }))
		{
			base.LogException(exception, sqlConnection);
		}
	}

	protected override void LogException(Exception exception, SqlCommand sqlCommand)
	{
		if (!(exception is SqlException { Number: 266 }))
		{
			base.LogException(exception, sqlCommand);
		}
	}
}
