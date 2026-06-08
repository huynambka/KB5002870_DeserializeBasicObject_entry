using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class PushedDataSource : IDisposable
{
	private static DateTime LastDayOfYear1899 = new DateTime(1899, 12, 31);

	private static DateTime FirstDayOfMarch1900 = new DateTime(1900, 3, 1);

	private readonly DataModelingSandbox sandbox;

	private readonly IDbCommand feedDbCommand;

	private IDataReader feedDataReader;

	private readonly HashSet<string> feedColumnNamesFilter;

	private readonly Action<int> callbackProgress;

	private HtmlParser htmlParser;

	private DataTable dataTable;

	private int currentRowNumber;

	private bool recordColumnDataType;

	private ColumnDataTypeDetector columnDataTypeDetector;

	private bool disposed;

	public Action<int> ProgressCallback => callbackProgress;

	public int RowCount
	{
		get
		{
			if (dataTable != null)
			{
				return dataTable.Rows.Count;
			}
			return 0;
		}
	}

	internal DataTable DataTable => dataTable;

	public PushedDataSource(DataModelingSandbox sandbox)
	{
		this.sandbox = sandbox;
	}

	public PushedDataSource(DataModelingSandbox sandbox, HtmlParser htmlParser, bool recordColumnDataType)
	{
		this.sandbox = sandbox;
		this.htmlParser = htmlParser;
		this.recordColumnDataType = recordColumnDataType;
	}

	public PushedDataSource(DataModelingSandbox sandbox, DataTable dataTable, bool recordColumnDataType)
	{
		this.sandbox = sandbox;
		this.dataTable = dataTable;
		this.recordColumnDataType = recordColumnDataType;
		currentRowNumber = 0;
	}

	public PushedDataSource(DataModelingSandbox sandbox, IDbCommand feedDbCommandInput, IEnumerable<string> columnNamesFilterInput, Action<int> progressCallback)
	{
		this.sandbox = sandbox;
		feedDbCommand = feedDbCommandInput;
		feedColumnNamesFilter = new HashSet<string>(columnNamesFilterInput);
		callbackProgress = progressCallback;
	}

	~PushedDataSource()
	{
		Dispose();
	}

	private static object GetValue(IDataReader reader, int column)
	{
		try
		{
			return reader.GetValue(column);
		}
		catch (InvalidCastException)
		{
			return reader.GetGuid(column).ToString();
		}
	}

	public object[][] GetNextChunkOfRows(int chunkSize)
	{
		if (chunkSize <= 0)
		{
			return null;
		}
		object[][] array = null;
		if (htmlParser != null)
		{
			List<object[]> nextBlockOfRows = htmlParser.GetNextBlockOfRows(chunkSize);
			if (nextBlockOfRows != null && nextBlockOfRows.Count > 0)
			{
				array = nextBlockOfRows.ToArray();
				if (recordColumnDataType)
				{
					if (columnDataTypeDetector == null)
					{
						columnDataTypeDetector = new ColumnDataTypeDetector(array[0].Length, htmlParser.UseExcelFormat);
					}
					columnDataTypeDetector.AddStringSamples(array);
				}
			}
		}
		else if (feedDbCommand != null)
		{
			sandbox.CurrentCancellable = new DbCommandCancellable(feedDbCommand);
			try
			{
				if (feedDataReader == null)
				{
					feedDataReader = feedDbCommand.ExecuteReader(CommandBehavior.SequentialAccess);
				}
				if (feedDataReader.IsClosed)
				{
					return null;
				}
				List<object[]> list = new List<object[]>();
				for (int i = 0; i < chunkSize; i++)
				{
					if (!feedDataReader.Read())
					{
						feedDataReader.Close();
						break;
					}
					object[] array2 = new object[feedColumnNamesFilter.Count];
					int num = 0;
					for (int j = 0; j < feedDataReader.FieldCount; j++)
					{
						if (feedColumnNamesFilter.Contains(feedDataReader.GetName(j)))
						{
							array2[num] = GetValue(feedDataReader, j);
							num++;
						}
					}
					list.Add(array2);
				}
				array = list.ToArray();
			}
			finally
			{
				sandbox.CurrentCancellable = null;
			}
		}
		else if (dataTable != null)
		{
			int count = dataTable.Rows.Count;
			_ = dataTable.Columns.Count;
			if (count > currentRowNumber)
			{
				int num2 = ((count - currentRowNumber > chunkSize) ? chunkSize : (count - currentRowNumber));
				array = new object[num2][];
				for (int k = currentRowNumber; k < currentRowNumber + num2; k++)
				{
					array[k - currentRowNumber] = dataTable.Rows[k].ItemArray;
				}
				currentRowNumber += num2;
				if (columnDataTypeDetector == null)
				{
					columnDataTypeDetector = new ColumnDataTypeDetector(array[0].Length, useExcelDataTypes: true);
				}
				columnDataTypeDetector.AddStringSamples(array);
			}
		}
		return array;
	}

	public OleDbType[] GetColumnDataTypes()
	{
		if (columnDataTypeDetector != null)
		{
			return columnDataTypeDetector.GetColumnDataTypes();
		}
		return null;
	}

	public OleDbType[] GetSuggestedColumnDataTypes()
	{
		if (columnDataTypeDetector != null)
		{
			return columnDataTypeDetector.GetSuggestedColumnDataTypes();
		}
		return null;
	}

	private object GetExcelCellValue(object obj)
	{
		if (obj != null && obj is int)
		{
			return null;
		}
		return obj;
	}

	public void Dispose()
	{
		if (!disposed)
		{
			if (feedDataReader != null)
			{
				feedDataReader.Dispose();
				feedDataReader = null;
			}
			disposed = true;
		}
		GC.SuppressFinalize(this);
	}
}
