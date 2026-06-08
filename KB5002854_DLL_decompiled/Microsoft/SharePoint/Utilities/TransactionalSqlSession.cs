using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class TransactionalSqlSession : SqlSession, ISqlSession, IDisposable
{
	private SqlTransaction m_transaction;

	private string m_transactionName = "DefaultTransactionName";

	private IsolationLevel m_isolationLevel = IsolationLevel.ReadCommitted;

	private bool m_allowCommit = true;

	private SqlConnection m_connection;

	private string m_databaseName;

	private bool m_IsDisposed;

	public TransactionalSqlSession(string connectionString, SqlPartitionKey partKey)
		: base(connectionString, SqlSessionIdentity.Process, partKey)
	{
	}

	public TransactionalSqlSession(string connectionString, SPFeatureId qosFeatureId, bool? isSqlAzure = null)
		: base(connectionString, qosFeatureId, isSqlAzure)
	{
	}

	private TransactionalSqlSession(string connectionString, bool allowCommit, string transactionName, IsolationLevel isolationLevel, SqlSessionIdentity identity, SqlPartitionKey partKey = null, bool? isSqlAzure = null, SPFeatureId qosFeatureId = SPFeatureId.SPDatabase_Unknown)
		: base(connectionString, identity, 0, bindReqGuid: true, isSqlAzure, qosFeatureId, partKey)
	{
		m_allowCommit = allowCommit;
		if (!string.IsNullOrWhiteSpace(transactionName))
		{
			m_transactionName = transactionName;
		}
		m_isolationLevel = isolationLevel;
	}

	public new static TransactionalSqlSession GetSession(string connectionString)
	{
		return GetSession(connectionString, allowCommit: true, null, IsolationLevel.ReadCommitted, SqlSessionIdentity.Process);
	}

	public new static TransactionalSqlSession GetSession(string connectionString, SqlSessionIdentity identity)
	{
		return GetSession(connectionString, allowCommit: true, null, IsolationLevel.ReadCommitted, identity);
	}

	public static TransactionalSqlSession GetSession(string connectionString, bool allowCommit, SPFeatureId qosFeatureId = SPFeatureId.SPDatabase_Unknown)
	{
		return GetSession(connectionString, allowCommit, null, IsolationLevel.ReadCommitted, SqlSessionIdentity.Process, null, qosFeatureId);
	}

	public static TransactionalSqlSession GetSession(string connectionString, bool allowCommit, string transactionName, IsolationLevel isolationLevel)
	{
		return GetSession(connectionString, allowCommit, transactionName, isolationLevel, SqlSessionIdentity.Process);
	}

	public static TransactionalSqlSession GetSession(SqlSession session, bool allowCommit, string transactionName, IsolationLevel isolationLevel)
	{
		return GetSession(session.ConnectionString, allowCommit, transactionName, isolationLevel, SqlSessionIdentity.Process, session.IsSqlAzure);
	}

	private static TransactionalSqlSession GetSession(string connectionString, bool allowCommit, string transactionName, IsolationLevel isolationLevel, SqlSessionIdentity identity, bool? isSqlAzure = null, SPFeatureId qosFeatureId = SPFeatureId.SPDatabase_Unknown)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		string text = sqlConnectionStringBuilder.ApplicationName;
		if (text.Length + "+TSS".Length > 128)
		{
			text = text.Substring(0, 0);
		}
		sqlConnectionStringBuilder.ApplicationName = text + "+TSS";
		return new TransactionalSqlSession(sqlConnectionStringBuilder.ToString(), allowCommit, transactionName, isolationLevel, identity, null, isSqlAzure, qosFeatureId);
	}

	public void Commit()
	{
		if (!m_allowCommit)
		{
			return;
		}
		try
		{
			if (m_transaction != null)
			{
				m_transaction.Commit();
				m_transaction.Dispose();
				m_transaction = null;
				_CloseConnection();
				m_connection = null;
			}
		}
		catch (Exception exception)
		{
			LogException(exception, m_connection);
			throw;
		}
	}

	public void Rollback()
	{
		try
		{
			if (m_transaction == null)
			{
				return;
			}
			if (m_transaction.Connection != null)
			{
				m_transaction.Rollback(m_transactionName);
				return;
			}
			try
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High))
				{
					ULS.SendTraceTag(927711u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Skipping rollback for '{0}'! Transaction object has null Connection property (which usually means the transaction was rolledback by SQL Server). ConnectionString: '{1}'\r\n ConnectionState: {2} ConnectionTimeout: {3}", m_transactionName, SqlSession.GetConnectionStringForLogging(m_connection.ConnectionString), m_connection.State, m_connection.ConnectionTimeout));
				}
			}
			catch
			{
			}
		}
		finally
		{
			try
			{
				if (m_transaction != null)
				{
					m_transaction.Dispose();
				}
			}
			finally
			{
				m_transaction = null;
			}
			try
			{
				_CloseConnection();
			}
			finally
			{
				m_connection = null;
			}
		}
	}

	public void Dispose()
	{
		if (m_IsDisposed)
		{
			return;
		}
		m_IsDisposed = true;
		GC.SuppressFinalize(this);
		try
		{
			if (m_transaction != null)
			{
				m_transaction.Dispose();
			}
		}
		finally
		{
			m_transaction = null;
		}
		try
		{
			_CloseConnection();
		}
		finally
		{
			m_connection = null;
		}
	}

	public void ChangeToOriginalDatabase()
	{
		if (m_databaseName != null)
		{
			m_connection.ChangeDatabase(m_databaseName);
		}
	}

	internal void ChangeToDatabase(string dbName)
	{
		m_connection.ChangeDatabase(dbName);
	}

	protected override SqlConnection OpenConnection()
	{
		if (m_connection == null)
		{
			if (m_transaction != null)
			{
				m_transaction.Dispose();
				m_transaction = null;
			}
			RetrySqlConnectionInitialization(delegate(SqlConnection connection)
			{
				m_transaction = connection.BeginTransaction(m_isolationLevel, m_transactionName);
				m_connection = connection;
			});
			if (m_databaseName == null)
			{
				m_databaseName = m_connection.Database;
			}
		}
		if (m_transaction == null)
		{
			throw new InvalidOperationException("The transaction must have been opened by the connection.");
		}
		return m_connection;
	}

	private void RetrySqlConnectionInitialization(Action<SqlConnection> initializer)
	{
		int num = 0;
		while (true)
		{
			SqlConnection sqlConnection = base.OpenConnection();
			try
			{
				initializer(sqlConnection);
				break;
			}
			catch (Exception exception)
			{
				LogException(exception, sqlConnection);
				sqlConnection.Close();
				if (num >= MaximumRetryCount || !IsTransientSqlException(exception))
				{
					throw;
				}
			}
			num++;
		}
	}

	private bool IsTransientSqlException(Exception exception)
	{
		if (!(exception is SqlException ex))
		{
			return false;
		}
		if (ex.Number == 233)
		{
			return true;
		}
		return ShouldRetryForException(ex);
	}

	private void _CloseConnection()
	{
		if (m_connection != null)
		{
			m_connection.Close();
			m_connection = null;
		}
	}

	protected override void CloseConnection(SqlConnection sqlConnection)
	{
	}

	protected override void OnExecuteReader(ref CommandBehavior behavior)
	{
		if ((behavior & CommandBehavior.CloseConnection) != CommandBehavior.Default)
		{
			throw new ArgumentException();
		}
	}

	protected override void OnPreExecuteCommand(SqlCommand command)
	{
		if (m_connection == null)
		{
			throw new InvalidOperationException("The connection must be opened before OnPreExecuteCommand is called.");
		}
		command.Transaction = m_transaction;
		base.OnPreExecuteCommand(command);
	}

	protected override SqlBulkCopy CreateSqlBulkCopy(SqlConnection sqlConnection, SqlBulkCopyOptions bulkCopyOptions)
	{
		return new SqlBulkCopy(sqlConnection, bulkCopyOptions, m_transaction);
	}
}
