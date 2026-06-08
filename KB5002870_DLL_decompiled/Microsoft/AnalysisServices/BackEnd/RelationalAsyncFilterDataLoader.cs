using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Threading;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class RelationalAsyncFilterDataLoader : IDisposable
{
	private RelationalTableDataView tableDataView;

	private RelationalDataSourceConnection dataSourceConnection;

	private IDataReader dataReader;

	private DbCommand command;

	private string commandText;

	private int numTopRows;

	private DataLoaderState loaderState;

	private List<object> topDistinctValues;

	private Thread workerThread;

	private Exception exception;

	private bool disposed;

	private int numOfTopDistinctVals;

	internal ReadOnlyCollection<object> TopDistinctValues
	{
		get
		{
			lock (this)
			{
				if (loaderState == DataLoaderState.Finished || loaderState == DataLoaderState.Canceled)
				{
					if (topDistinctValues.Count >= numOfTopDistinctVals && !topDistinctValues.Contains(DBNull.Value))
					{
						topDistinctValues.Add(DBNull.Value);
					}
					loaderState = DataLoaderState.Ready;
					return new ReadOnlyCollection<object>(topDistinctValues);
				}
				if (loaderState == DataLoaderState.Started && exception != null)
				{
					loaderState = DataLoaderState.Ready;
					throw new StorageException(StorageSR.FailToLoadFilterDataWithReason(exception.Message), exception);
				}
				return null;
			}
		}
	}

	internal event EventHandler FinishedLoadingDistinctValues;

	public RelationalAsyncFilterDataLoader(RelationalTableDataView tableDataViewInput)
	{
		lock (this)
		{
			tableDataView = tableDataViewInput;
			loaderState = DataLoaderState.Ready;
			topDistinctValues = new List<object>();
		}
	}

	~RelationalAsyncFilterDataLoader()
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
					if (loaderState == DataLoaderState.Started && exception == null)
					{
						CancelLoadTopDistinctValues();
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
			command = null;
		}
		workerThread = null;
	}

	private void RetrieveTopDistinctVals()
	{
		try
		{
			command = dataSourceConnection.CreateCommand();
			command.CommandText = commandText;
			command.CommandTimeout = 0;
			dataReader = command.ExecuteReader(CommandBehavior.SingleResult | CommandBehavior.SequentialAccess);
			tableDataView.PopulateFilterValues(dataReader, topDistinctValues, numTopRows);
			loaderState = DataLoaderState.Finished;
			this.FinishedLoadingDistinctValues(this, EventArgs.Empty);
		}
		catch (Exception ex)
		{
			if (string.IsNullOrEmpty(ex.Message) || (ex.Message.IndexOf("canceled", 0, StringComparison.OrdinalIgnoreCase) == -1 && loaderState != DataLoaderState.Canceling))
			{
				exception = ex;
			}
		}
		finally
		{
			Cleanup();
		}
	}

	internal bool BeginLoadTopDistinctValues(RelationalDataSourceConnection dataSourceConnectionInput, string commandTextInput, int numTopRowsInput)
	{
		numOfTopDistinctVals = numTopRowsInput;
		lock (this)
		{
			dataSourceConnection = dataSourceConnectionInput;
			if (loaderState == DataLoaderState.Started && exception == null)
			{
				CancelLoadTopDistinctValues();
			}
			commandText = commandTextInput;
			numTopRows = numTopRowsInput;
			exception = null;
			topDistinctValues.Clear();
			loaderState = DataLoaderState.Started;
			workerThread = new Thread(RetrieveTopDistinctVals);
			workerThread.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
			workerThread.Start();
			return true;
		}
	}

	internal void CancelLoadTopDistinctValues()
	{
		if (loaderState != DataLoaderState.Started)
		{
			return;
		}
		loaderState = DataLoaderState.Canceling;
		if (command != null)
		{
			command.Cancel();
			if (workerThread != null)
			{
				workerThread.Join();
				workerThread = null;
			}
		}
		loaderState = DataLoaderState.Canceled;
	}
}
