using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class TaxonomyTransactionalSqlSession : TaxonomySqlSession, ISqlSession, IDisposable
{
	private SqlConnection sqlConnection;

	private SqlTransaction transaction;

	internal SqlTransaction Transaction
	{
		get
		{
			if (transaction != null && transaction.Connection == null)
			{
				transaction = null;
				ULS.SendTraceTag(1701995622u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Transaction is no longer valid.");
			}
			return transaction;
		}
		set
		{
			transaction = value;
		}
	}

	internal TaxonomyTransactionalSqlSession(TaxonomyDatabaseAdapterBase databaseAdapter, TaxonomyDatabaseConnectionType connectionType)
		: base(databaseAdapter, connectionType)
	{
	}

	protected override void CloseConnection(SqlConnection connection)
	{
	}

	protected override void OnExecuteReader(ref CommandBehavior behavior)
	{
		behavior &= ~CommandBehavior.CloseConnection;
	}

	protected override SqlConnection OpenConnection()
	{
		if (sqlConnection == null || sqlConnection.State == ConnectionState.Closed)
		{
			sqlConnection = base.OpenConnection();
		}
		return sqlConnection;
	}

	internal void BeginTransaction()
	{
		OpenConnection();
		if (Transaction == null)
		{
			Transaction = sqlConnection.BeginTransaction();
		}
	}

	internal void CommitTransaction()
	{
		if (Transaction != null)
		{
			Transaction.Commit();
			Transaction = null;
		}
	}

	internal void RollbackTransaction()
	{
		if (Transaction != null)
		{
			Transaction.Rollback();
			Transaction = null;
		}
	}

	public void Dispose()
	{
		RollbackTransaction();
		if (sqlConnection != null)
		{
			sqlConnection.Dispose();
			sqlConnection = null;
		}
	}

	void ISqlSession.ChangeToOriginalDatabase()
	{
		throw new NotSupportedException();
	}

	void ISqlSession.Commit()
	{
		throw new NotSupportedException();
	}

	int ISqlSession.ExecuteNonQuery(SqlCommand command)
	{
		return ExecuteNonQuery(command);
	}

	SqlDataReader ISqlSession.ExecuteReader(SqlCommand command, CommandBehavior behavior)
	{
		return ExecuteReader(command, behavior);
	}

	SqlDataReader ISqlSession.ExecuteReader(SqlCommand command)
	{
		return ExecuteReader(command);
	}

	void ISqlSession.ExecuteScript(TextReader textReader, int commandTimeout)
	{
		ExecuteScript(textReader, commandTimeout);
	}

	void ISqlSession.ExecuteScript(string path, int commandTimeout)
	{
		ExecuteScript(path, commandTimeout);
	}

	void ISqlSession.ExecuteScript(string path)
	{
		ExecuteScript(path);
	}

	void ISqlSession.Rollback()
	{
		throw new NotSupportedException();
	}
}
