using System;
using System.Threading;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class ServerTransUtil : IDisposable
{
	private Server server;

	private DataModelingSandbox sandbox;

	private bool disposed;

	private bool refreshOnRollback;

	private static int isTransactionInProgress;

	public ServerTransUtil(DataModelingSandbox sandboxInput, bool refreshOnRollbackInput)
	{
		sandbox = sandboxInput;
		server = sandboxInput.AMOServer;
		if (Interlocked.CompareExchange(ref isTransactionInProgress, 1, 0) == 1)
		{
			throw new StorageException("Nested Transaction is not supported");
		}
		server.BeginTransaction();
		refreshOnRollback = refreshOnRollbackInput;
	}

	~ServerTransUtil()
	{
		Dispose(disposing: false);
	}

	public bool Commit()
	{
		try
		{
			server.CommitTransaction();
			isTransactionInProgress = 0;
			server = null;
			return true;
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		isTransactionInProgress = 0;
		if (disposing && server != null)
		{
			try
			{
				server.RollbackTransaction();
				try
				{
					if (refreshOnRollback)
					{
						if (!sandbox.IsTabularMetadata)
						{
							((MajorObject)server.Databases.GetByName(sandbox.CatalogName)).Refresh(true);
						}
						else
						{
							sandbox.Refresh();
						}
					}
				}
				catch (Exception)
				{
				}
				server = null;
			}
			catch (Exception)
			{
			}
		}
		disposed = true;
	}
}
