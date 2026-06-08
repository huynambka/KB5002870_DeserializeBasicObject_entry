using System;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Access.Services.Database;

internal class ElevatedSqlConnectionScope : ElevatedConnectionScope, ISqlConnectionFactory
{
	private SecureSqlConnection m_connection;

	public SecureSqlConnection Connection
	{
		get
		{
			if ((ConnectionState.Broken & m_connection.State) != ConnectionState.Closed)
			{
				throw new InvalidOperationException();
			}
			return m_connection;
		}
	}

	public ElevatedSqlConnectionScope(SecureSqlConnection connection, bool fRevert)
		: base(fRevert)
	{
		if ((m_connection = connection) == null)
		{
			throw new ArgumentNullException("connection", "Connection must not be null.");
		}
		OpenConnection();
		ExecutePostOpenConnectionActions();
		RestoreSecurityContext();
	}

	public override void Dispose()
	{
		base.Dispose();
		m_connection.Dispose();
	}

	public override void ClearConnectionPool()
	{
		SqlConnection.ClearPool(((IUnsafeSqlConnection)m_connection).UnsafeSqlConnection);
	}

	public void ResetConnection()
	{
		if (m_connection.State != ConnectionState.Open)
		{
			OpenConnection();
		}
	}

	protected void OpenConnection()
	{
		SqlRetryUtil.OpenConnection(m_connection);
	}

	private void ExecutePostOpenConnectionActions()
	{
		if (m_connection is RetryableSqlConnection)
		{
			((RetryableSqlConnection)m_connection).SetSqlConnectionFactory(this);
		}
	}
}
