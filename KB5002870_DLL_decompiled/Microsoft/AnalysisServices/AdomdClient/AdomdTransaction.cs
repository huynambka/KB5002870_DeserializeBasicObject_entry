using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AdomdTransaction : IDbTransaction, IDisposable
{
	private const string mdxBeginTransaction = "BEGIN TRANSACTION";

	private const string mdxCommitTransaction = "COMMIT TRANSACTION";

	private const string mdxRollbackTransaction = "ROLLBACK TRANSACTION";

	private AdomdConnection connection;

	private bool complete = true;

	internal bool IsCompleted => complete;

	public AdomdConnection Connection
	{
		get
		{
			CheckDisposed();
			return connection;
		}
	}

	public IsolationLevel IsolationLevel
	{
		get
		{
			CheckDisposed();
			return IsolationLevel.ReadCommitted;
		}
	}

	IDbConnection IDbTransaction.Connection => Connection;

	internal AdomdTransaction(AdomdConnection connection)
	{
		if (connection == null)
		{
			throw new ArgumentNullException("connection");
		}
		this.connection = connection;
		ExecuteMdx("BEGIN TRANSACTION");
		complete = false;
	}

	~AdomdTransaction()
	{
	}

	public void Rollback()
	{
		CheckDisposed();
		if (!complete)
		{
			ExecuteMdx("ROLLBACK TRANSACTION");
			complete = true;
			return;
		}
		throw new InvalidOperationException(SR.TransactionAlreadyComplete);
	}

	public void Commit()
	{
		CheckDisposed();
		if (!complete)
		{
			ExecuteMdx("COMMIT TRANSACTION");
			complete = true;
			return;
		}
		throw new InvalidOperationException(SR.TransactionAlreadyComplete);
	}

	public void Dispose()
	{
		try
		{
			if (!complete && connection != null)
			{
				Rollback();
			}
			connection = null;
		}
		catch (AdomdException)
		{
		}
	}

	private void ExecuteMdx(string mdx)
	{
		AdomdCommand adomdCommand = new AdomdCommand(mdx, connection);
		adomdCommand.ExecuteNonQuery();
	}

	private void CheckDisposed()
	{
		if (connection == null)
		{
			throw new ObjectDisposedException("AdomdTransaction");
		}
	}
}
