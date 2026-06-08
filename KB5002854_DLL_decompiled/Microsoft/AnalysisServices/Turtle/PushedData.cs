using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.Turtle;

public class PushedData
{
	private const int ChunkSize = 1000;

	private const int ReportRowChunkSize = 100;

	private Dictionary<Column, string> ColumnMapping;

	public Partition Partition { get; private set; }

	public PushedData(Partition part, Dictionary<Column, string> columnMapping = null)
	{
		Partition = part;
		ColumnMapping = columnMapping;
		if (part.Type == PartitionSourceType.Calculated)
		{
			throw new OopsException("Can't push data into a calculated table");
		}
	}

	private UpdateParameters PrepareUpdate(IXmlaParameter pushedDataParam, bool lastChunk, RefreshType refreshType)
	{
		UpdateParameters updateParameters = new UpdateParameters();
		if ((ColumnMapping != null && ColumnMapping.Count > 0) || Partition.DataSource != null)
		{
			OutOfLineBinding outOfLineBinding = new OutOfLineBinding(Partition);
			if (Partition.DataSource != null)
			{
				outOfLineBinding.Add(Partition, "DataSource", null);
			}
			if (ColumnMapping != null)
			{
				foreach (KeyValuePair<Column, string> item in ColumnMapping)
				{
					outOfLineBinding.Add(item.Key, "SourceColumn", item.Value);
				}
			}
			updateParameters.OOLBindings = new OutOfLineBindings();
			updateParameters.OOLBindings.Add(outOfLineBinding);
		}
		updateParameters.PushedDataParam = pushedDataParam;
		updateParameters.EndOfDataParam = new XmlaParameter("EndOfInputRowset", lastChunk);
		updateParameters.IsUnfinishedPipeline = !lastChunk;
		Partition.Refresh(refreshType);
		return updateParameters;
	}

	private DatabaseUpdateResult SendChunk(IXmlaParameter pushedDataParam, bool lastChunk, RefreshType refreshType, bool throwOnError)
	{
		UpdateParameters updateParams = PrepareUpdate(pushedDataParam, lastChunk, refreshType);
		return Partition.Database.Update(updateParams, throwOnError ? UpdateFlags.ThrowOnError : UpdateFlags.None);
	}

	public UpdateParameters PrepareUpdate(DataTable data, bool lastChunk = true, RefreshType refreshType = RefreshType.DataOnly)
	{
		IXmlaParameter pushedDataParam = new XmlaRowsetParameter("InputRowset", data);
		return PrepareUpdate(pushedDataParam, lastChunk, refreshType);
	}

	public void SendChunk(DataTable data, bool lastChunk = true, RefreshType refreshType = RefreshType.DataOnly, bool throwOnError = true)
	{
		IXmlaParameter pushedDataParam = new XmlaRowsetParameter("InputRowset", data);
		SendChunk(pushedDataParam, lastChunk, refreshType, throwOnError);
	}

	public void SendChunk(IEnumerable<string> columnNames, IEnumerable<string> columnTypes, string xml, bool lastChunk, RefreshType refreshType = RefreshType.DataOnly)
	{
		IXmlaParameter pushedDataParam = new XmlaRowsetParameter("InputRowset", columnNames, columnTypes, xml);
		SendChunk(pushedDataParam, lastChunk, refreshType, throwOnError: true);
	}

	private Dictionary<string, Column> GetReverseColumnMapping()
	{
		Dictionary<string, Column> dictionary = new Dictionary<string, Column>(StringComparer.InvariantCultureIgnoreCase);
		foreach (Column column in Partition.Table.Columns)
		{
			if (column.Type == ColumnType.Data)
			{
				dictionary[column.SourceColumn] = column;
			}
		}
		return dictionary;
	}

	private static string CreateExcelColumnName(int index)
	{
		if (index < 0)
		{
			return null;
		}
		if (index < 26)
		{
			return Convert.ToString((char)(65 + index), CultureInfo.InvariantCulture);
		}
		return CreateExcelColumnName(index / 26 - 1) + CreateExcelColumnName(index % 26);
	}

	private void GetRowsetColumnMapping(IDataReader reader, out List<string> rowsetColumnNames, out List<Type> rowsetColumnTypes, out int[] readerColumnArray, out Dictionary<Column, string> columnMapping)
	{
		DataTable schemaTable = reader.GetSchemaTable();
		rowsetColumnNames = new List<string>();
		rowsetColumnTypes = new List<Type>();
		List<int> list = new List<int>();
		columnMapping = new Dictionary<Column, string>();
		Dictionary<string, Column> reverseColumnMapping = GetReverseColumnMapping();
		int num = 0;
		int num2 = 0;
		foreach (DataRow row in schemaTable.Rows)
		{
			string key = (string)row["ColumnName"];
			if (reverseColumnMapping.TryGetValue(key, out var value))
			{
				string text = CreateExcelColumnName(num2);
				rowsetColumnNames.Add(text);
				rowsetColumnTypes.Add((Type)row["DataType"]);
				list.Add(num);
				columnMapping.Add(value, text);
				num2++;
			}
			num++;
		}
		readerColumnArray = list.ToArray();
	}

	private void GetDataChunk(IDataReader reader, int[] readerColumns, ref int rowCount, Action<int> progressCallback, out IEnumerable<object[]> data, out bool last)
	{
		List<object[]> list = new List<object[]>();
		last = true;
		while (reader.Read())
		{
			rowCount++;
			if (progressCallback != null && rowCount % 100 == 0)
			{
				progressCallback(rowCount);
			}
			object[] array = new object[readerColumns.Length];
			for (int i = 0; i < readerColumns.Length; i++)
			{
				array[i] = reader.GetValue(readerColumns[i]);
			}
			list.Add(array);
			if (list.Count == 1000)
			{
				last = false;
				break;
			}
		}
		data = list;
	}

	public void SendCommandResult(IDbCommand command, Action<int> progressCallback = null, RefreshType refreshType = RefreshType.DataOnly)
	{
		Util.Verify(ColumnMapping == null, "Custom column mappings are not supported");
		using IDataReader reader = command.ExecuteReader();
		GetRowsetColumnMapping(reader, out var rowsetColumnNames, out var rowsetColumnTypes, out var readerColumnArray, out ColumnMapping);
		bool flag = false;
		int rowCount = 0;
		bool last;
		do
		{
			GetDataChunk(reader, readerColumnArray, ref rowCount, progressCallback, out var data, out last);
			if (data != null)
			{
				IXmlaParameter pushedDataParam = new XmlaRowsetParameter("InputRowset", rowsetColumnNames, rowsetColumnTypes, data);
				SendChunk(pushedDataParam, last, refreshType, throwOnError: true);
				flag = last;
			}
			progressCallback?.Invoke(rowCount);
		}
		while (!last);
		if (!flag)
		{
			IXmlaParameter pushedDataParam2 = new XmlaRowsetParameter("InputRowset", rowsetColumnNames, rowsetColumnTypes, null);
			SendChunk(pushedDataParam2, lastChunk: true, refreshType, throwOnError: true);
		}
	}
}
