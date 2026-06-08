using System;
using System.Data;
using System.Data.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class GetReaderHelperWithCancelSupport : IDisposable
{
	private enum ExecuteState
	{
		Started,
		Cancelled,
		Ready,
		Finished
	}

	private IDataReader dataReader;

	private DbCommand command;

	private ExecuteState state;

	private Exception exception;

	private bool disposed;

	public GetReaderHelperWithCancelSupport()
	{
		lock (this)
		{
			state = ExecuteState.Ready;
		}
	}

	~GetReaderHelperWithCancelSupport()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		try
		{
			if (disposed)
			{
				return;
			}
			if (disposing)
			{
				lock (this)
				{
					if (state == ExecuteState.Started && exception == null)
					{
						CancelGetReader();
					}
				}
				Cleanup();
			}
			disposed = true;
		}
		catch (Exception)
		{
		}
	}

	internal IDataReader GetReader(RelationalDataSourceConnection dataSourceConnection, string tableName, string commandText)
	{
		lock (this)
		{
			try
			{
				if (state == ExecuteState.Started && exception == null)
				{
					CancelGetReader();
				}
				state = ExecuteState.Started;
				exception = null;
				command = dataSourceConnection.CreateCommand();
				command.CommandText = commandText;
				command.CommandTimeout = 0;
				dataReader = command.ExecuteReader(CommandBehavior.SingleResult | CommandBehavior.SequentialAccess);
				state = ExecuteState.Finished;
			}
			catch (Exception ex)
			{
				Exception ex2 = (exception = ex);
				throw new StorageException(StorageSR.FailedToRetrieveData(tableName, ex2.Message), ex2);
			}
			finally
			{
				if (command != null)
				{
					command.Dispose();
				}
				state = ExecuteState.Ready;
			}
			return dataReader;
		}
	}

	internal void CancelGetReader()
	{
		if (state == ExecuteState.Started)
		{
			try
			{
				if (command != null)
				{
					command.Cancel();
					command = null;
				}
			}
			catch (Exception)
			{
			}
		}
		state = ExecuteState.Cancelled;
	}

	private void Cleanup()
	{
		if (dataReader != null)
		{
			dataReader.Close();
			dataReader.Dispose();
			dataReader = null;
		}
		if (command != null)
		{
			command.Dispose();
		}
	}
}
