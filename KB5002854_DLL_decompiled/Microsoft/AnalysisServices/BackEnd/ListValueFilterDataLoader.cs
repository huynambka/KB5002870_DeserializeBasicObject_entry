using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class ListValueFilterDataLoader : IDisposable
{
	private DataModelingView tableView;

	private DataModelingColumn column;

	private int numTopRows;

	private DataLoaderState loaderState;

	private List<object> topDistinctValues;

	private AdomdCommand adomdCommand;

	private AdomdDataReader adomdReader;

	private Thread workerThread;

	private Exception exception;

	private bool disposed;

	internal ReadOnlyCollection<object> TopDistinctValues
	{
		get
		{
			lock (this)
			{
				if (exception != null && loaderState == DataLoaderState.Started)
				{
					loaderState = DataLoaderState.Ready;
					throw new StorageException(StorageSR.FailToLoadFilterData, exception);
				}
				if (loaderState == DataLoaderState.Finished || loaderState == DataLoaderState.Canceled)
				{
					loaderState = DataLoaderState.Ready;
					return new ReadOnlyCollection<object>(topDistinctValues);
				}
				return null;
			}
		}
	}

	internal event EventHandler FinishedLoadingDistinctValues;

	public ListValueFilterDataLoader(DataModelingView tableView)
	{
		lock (this)
		{
			this.tableView = tableView;
			loaderState = DataLoaderState.Ready;
			topDistinctValues = new List<object>();
		}
	}

	~ListValueFilterDataLoader()
	{
		Dispose(disposing: false);
	}

	public void Run()
	{
		lock (this)
		{
			loaderState = DataLoaderState.Started;
		}
		DataModelingTable table = column.Table;
		DataModelingSandbox sandbox = table.Sandbox;
		string filterSqlQuery;
		CommandParameters parameters;
		try
		{
			filterSqlQuery = tableView.GetFilterSqlQuery(column, numTopRows, out parameters);
		}
		catch (Exception ex)
		{
			exception = ex;
			return;
		}
		Type conversionType = OleDbTypeConverter.Convert(column.DataType);
		using (new GeminiAdomdCommand())
		{
			try
			{
				adomdReader = sandbox.AdomdConnectionManager.ExecuteReader(filterSqlQuery, parameters);
			}
			catch (Exception ex2)
			{
				Cleanup();
				if (!(ex2 is AdomdErrorResponseException) || loaderState != DataLoaderState.Canceling)
				{
					exception = ex2;
				}
				return;
			}
			while (loaderState == DataLoaderState.Started && adomdReader.Read())
			{
				object value = adomdReader.GetValue(0);
				if (value == null)
				{
					topDistinctValues.Add(value);
					continue;
				}
				object item = null;
				try
				{
					item = Convert.ChangeType(value, conversionType, CultureInfo.InvariantCulture);
				}
				catch (InvalidCastException)
				{
				}
				topDistinctValues.Add(item);
			}
			loaderState = DataLoaderState.Finished;
			Cleanup();
		}
		this.FinishedLoadingDistinctValues(this, EventArgs.Empty);
	}

	private void Cleanup()
	{
		if (adomdReader != null)
		{
			adomdReader.Close();
			adomdReader.Dispose();
			adomdReader = null;
		}
		if (adomdCommand != null)
		{
			((Component)(object)adomdCommand).Dispose();
			adomdCommand = null;
		}
		workerThread = null;
	}

	public void Cancel()
	{
		lock (this)
		{
			if (loaderState == DataLoaderState.Started)
			{
				loaderState = DataLoaderState.Canceling;
				if (adomdCommand != null)
				{
					adomdCommand.Cancel();
				}
				if (workerThread != null)
				{
					workerThread.Join();
					workerThread = null;
				}
				loaderState = DataLoaderState.Canceled;
			}
		}
	}

	public bool BeginLoadTopDistinctValues(DataModelingColumn col, int numberOfTopRows)
	{
		lock (this)
		{
			if (loaderState == DataLoaderState.Started && exception == null)
			{
				Cancel();
			}
			column = col;
			numTopRows = numberOfTopRows;
			topDistinctValues.Clear();
			exception = null;
			workerThread = new Thread(Run);
			workerThread.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
			workerThread.Start();
			return true;
		}
	}

	public string GetFilterMDXQuery(DataModelingColumn col, int numberOfTopRows)
	{
		DataModelingTable table = col.Table;
		TabularNotImplementedException.ThrowIfTabular(table.Sandbox, "TODO: TMXLNOW: GetFilterMDXQuery");
		Measure countMeasure = GetCountMeasure((DataModelingTableAmo)table);
		bool flag = false;
		ColumnFilter columnFilter = tableView.ColumnFilters[col];
		foreach (ColumnFilter columnFilter2 in tableView.ColumnFilters)
		{
			if (columnFilter2 != columnFilter)
			{
				flag = true;
				break;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "WITH MEMBER [MEASURES].NullMeasure AS NULL SELECT NullMeasure ON COLUMNS,"));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " "));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Head("));
		if (flag)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "NonEmpty("));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}.Members", DataModelingUtil.GetLevelUniqueName(table.Name, col.Name)));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ", "));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "[Measures].[{0}]", ((NamedComponent)countMeasure).Name));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ")"));
		}
		else
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}.Members", DataModelingUtil.GetLevelUniqueName(table.Name, col.Name)));
		}
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ", {0})", numberOfTopRows.ToString(CultureInfo.InvariantCulture)));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " "));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "ON ROWS"));
		string text = string.Format(CultureInfo.InvariantCulture, "FROM");
		text += string.Format(CultureInfo.InvariantCulture, " ");
		text += string.Format(CultureInfo.InvariantCulture, "[{0}]", table.Sandbox.ModelName);
		string value = GenerateMDXWhereClause(col);
		StringBuilder stringBuilder2 = new StringBuilder(stringBuilder.ToString());
		stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, " "));
		stringBuilder2.Append(text);
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, " "));
			stringBuilder2.Append(value);
		}
		return Convert.ToString(stringBuilder2, CultureInfo.InvariantCulture);
	}

	private static Measure GetCountMeasure(DataModelingTableAmo table)
	{
		Measure val = table.MeasureGroup.Measures.FindByName(((NamedComponent)table.Dimension).Name);
		if (val == null)
		{
			throw new InvalidOperationException(StorageSR.NotIMBISandbox);
		}
		return val;
	}

	private void ExecuteFilterMDXQuery(string commandText)
	{
		DataModelingSandbox sandbox = tableView.Table.Sandbox;
		Type conversionType = OleDbTypeConverter.Convert(column.DataType);
		AdomdDataReader val = null;
		try
		{
			using (new GeminiAdomdCommand())
			{
				val = sandbox.AdomdConnectionManager.ExecuteReader(commandText);
				while (val.Read())
				{
					object value = val.GetValue(0);
					if (value == null)
					{
						topDistinctValues.Add(value);
					}
					else
					{
						topDistinctValues.Add(Convert.ChangeType(value, conversionType, CultureInfo.InvariantCulture));
					}
				}
			}
		}
		catch (AdomdConnectionException)
		{
		}
		finally
		{
			if (val != null)
			{
				val.Close();
			}
		}
	}

	private string GenerateMDXWhereClause(DataModelingColumn col)
	{
		ColumnFilter columnFilter = tableView.ColumnFilters[col];
		int num = tableView.ColumnFilters.Count;
		if (columnFilter != null)
		{
			num--;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (num == 1)
		{
			foreach (ColumnFilter columnFilter2 in tableView.ColumnFilters)
			{
				if (columnFilter2 != columnFilter)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "WHERE {0}", columnFilter2.GetMDXClause()));
					break;
				}
			}
		}
		else if (num >= 2)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "WHERE "));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "CrossJoin("));
			foreach (ColumnFilter columnFilter3 in tableView.ColumnFilters)
			{
				if (columnFilter3 != columnFilter)
				{
					stringBuilder.Append(columnFilter3.GetMDXClause());
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ", "));
				}
			}
			stringBuilder.Remove(stringBuilder.Length - 2, 2);
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ")"));
		}
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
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
						Cancel();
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
}
