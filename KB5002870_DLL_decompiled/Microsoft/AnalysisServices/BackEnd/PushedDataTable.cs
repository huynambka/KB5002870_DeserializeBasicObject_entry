using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class PushedDataTable
{
	public const int NumberOfRowsLimit = 10000;

	internal const int BatchSize = 200;

	internal const string SHORT_COLUMN_ID = "ShortColumnId";

	private DataModelingSandbox sandbox;

	private PushedDataTableImpl impl;

	public DataModelingSandbox Sandbox => sandbox;

	public PushedDataTable(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		this.sandbox = sandbox;
		if (sandbox.IsTabularMetadata)
		{
			impl = new PushedDataTableImplTabular(this);
		}
		else
		{
			impl = new PushedDataTableImplAmo(this);
		}
	}

	public static Dictionary<DataModelingColumn, object[]> GetNoncalculatedColumnsWithData(DataModelingView tableView, int numRows)
	{
		if (tableView == null)
		{
			throw new ArgumentNullException("tableView");
		}
		Dictionary<DataModelingColumn, object[]> dictionary = new Dictionary<DataModelingColumn, object[]>();
		long rowCount = tableView.RowCount;
		numRows = (int)((numRows < rowCount) ? numRows : rowCount);
		List<int> noncalculatedColumnIndices = GetNoncalculatedColumnIndices(tableView.Table);
		for (int i = 0; i < noncalculatedColumnIndices.Count; i++)
		{
			object[] array = new object[numRows];
			for (int j = 0; j < numRows; j++)
			{
				array[j] = tableView.GetCellValue(j, noncalculatedColumnIndices[i], cacheOnly: false);
			}
			dictionary.Add(tableView.Table.Columns[noncalculatedColumnIndices[i]], array);
		}
		return dictionary;
	}

	public void ImportData(DataModelingTable table, IDataTable dataTable, IDbCommand feedDbCommand, Action<int> progressCallback)
	{
		if (dataTable == null)
		{
			throw new ArgumentNullException("input");
		}
		if (feedDbCommand == null)
		{
			throw new ArgumentNullException("feedDbCommand");
		}
		DataTable modelingDataTable = dataTable.ModelingDataTable;
		using PushedDataSource pushedDataSource = new PushedDataSource(sandbox, feedDbCommand, from DataColumn column in modelingDataTable.Columns
			select column.ColumnName, progressCallback);
		PushedDataInfo pushedDataInfo = new PushedDataInfo(PushedDataInfo.PasteType.PasteCreate);
		PushData(table, pushedDataSource, pushedDataInfo, null);
	}

	public void ConvertPastedTablesToMetadataEmbedding(out List<DataModelingTable> truncatedTables)
	{
		impl.ConvertPastedTablesToMetadataEmbedding(out truncatedTables);
	}

	public PushedDataInfo CreateTable(string tableName, string htmlContent, bool useExcelFormat, List<DataModelingColumnInfo> columnInfoList, CopyPasteActionType copyPasteType)
	{
		if (string.IsNullOrEmpty(tableName))
		{
			throw new ArgumentException("tableName");
		}
		if (string.IsNullOrEmpty(htmlContent))
		{
			throw new ArgumentException("htmlContent");
		}
		if (columnInfoList == null || columnInfoList.Count == 0)
		{
			throw new StorageException(StorageSR.PasteFromGeminiNoColumnInfo, new StorageException(StorageSR.PasteFromGeminiNoColumnInfo));
		}
		PushedDataInfo pushedDataInfo = new PushedDataInfo(PushedDataInfo.PasteType.PasteCreate, copyPasteType);
		pushedDataInfo.ColumnInfoList = columnInfoList;
		string[] array = new string[columnInfoList.Count];
		OleDbType[] array2 = new OleDbType[columnInfoList.Count];
		FormatInformation[] array3 = new FormatInformation[columnInfoList.Count];
		for (int i = 0; i < columnInfoList.Count; i++)
		{
			array[i] = columnInfoList[i].Name;
			array2[i] = columnInfoList[i].DataType;
			array3[i] = columnInfoList[i].FormatInformation;
		}
		HtmlParser htmlParser = new HtmlParser(htmlContent, useExcelFormat);
		PushedDataSource pushedDataSource = new PushedDataSource(sandbox, htmlParser, recordColumnDataType: false);
		CreateTableParameters createTableParameters = new CreateTableParameters();
		createTableParameters.tableName = tableName;
		createTableParameters.columnNames = array;
		createTableParameters.columnTypes = array2;
		createTableParameters.columnFormats = array3;
		createTableParameters.pushedDataSource = pushedDataSource;
		createTableParameters.pushedDataInfo = pushedDataInfo;
		CreateTableInternal(createTableParameters);
		return pushedDataInfo;
	}

	public PushedDataInfo CreateTable(string tableName, object[] headers, string htmlContent, bool useExcelFormat, bool firstRowAsHeaders, CopyPasteActionType copyPasteType)
	{
		if (string.IsNullOrEmpty(tableName))
		{
			throw new ArgumentException("tableName");
		}
		if (firstRowAsHeaders && (headers == null || headers.Length == 0))
		{
			throw new ArgumentException("headers");
		}
		if (string.IsNullOrEmpty(htmlContent))
		{
			throw new ArgumentException("htmlContent");
		}
		PushedDataInfo pushedDataInfo = new PushedDataInfo(PushedDataInfo.PasteType.PasteCreate, copyPasteType);
		HtmlParser htmlParser = new HtmlParser(htmlContent, useExcelFormat);
		PushedDataSource pushedDataSource = new PushedDataSource(sandbox, htmlParser, recordColumnDataType: true);
		if (firstRowAsHeaders)
		{
			htmlParser.JumpToTable();
			htmlParser.GetNextBlockOfRows(1);
		}
		OleDbType[] array = new OleDbType[headers.Length];
		FormatInformation[] array2 = new FormatInformation[headers.Length];
		for (int i = 0; i < headers.Length; i++)
		{
			array[i] = OleDbTypeConverter.GetRestrictedOleDbType(typeof(string));
			array2[i] = FormatInformation.DefaultFormating;
		}
		string[] columnNames = null;
		if (headers != null)
		{
			columnNames = headers.Select((object h) => Convert.ToString(h, CultureInfo.CurrentCulture)).ToArray();
		}
		CreateTableParameters createTableParameters = new CreateTableParameters();
		createTableParameters.tableName = tableName;
		createTableParameters.columnNames = columnNames;
		createTableParameters.columnTypes = array;
		createTableParameters.columnFormats = array2;
		createTableParameters.pushedDataSource = pushedDataSource;
		createTableParameters.pushedDataInfo = pushedDataInfo;
		CreateTableInternal(createTableParameters);
		return pushedDataInfo;
	}

	public PushedDataInfo CreateTable(DataTable dataTable, CopyPasteActionType copyPasteType, bool makeSystemTable = false)
	{
		if (dataTable == null || dataTable.Columns == null || dataTable.Rows == null)
		{
			throw new ArgumentNullException("dataTable");
		}
		PushedDataInfo pushedDataInfo = new PushedDataInfo(PushedDataInfo.PasteType.PasteCreate, copyPasteType);
		PushedDataSource pushedDataSource = new PushedDataSource(sandbox, dataTable, recordColumnDataType: false);
		int count = dataTable.Columns.Count;
		string[] array = new string[count];
		OleDbType[] array2 = new OleDbType[count];
		FormatInformation[] array3 = new FormatInformation[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = dataTable.Columns[i].ColumnName;
			array2[i] = OleDbTypeConverter.GetRestrictedOleDbType(dataTable.Columns[i].DataType);
			array3[i] = FormatInformation.DefaultFormating;
		}
		CreateTableParameters createTableParameters = new CreateTableParameters();
		createTableParameters.tableName = dataTable.TableName;
		createTableParameters.columnNames = array;
		createTableParameters.columnTypes = array2;
		createTableParameters.columnFormats = array3;
		createTableParameters.pushedDataSource = pushedDataSource;
		createTableParameters.pushedDataInfo = pushedDataInfo;
		createTableParameters.makeSystemTable = makeSystemTable;
		CreateTableInternal(createTableParameters);
		return pushedDataInfo;
	}

	internal PushedDataInfo CreateLinkedTable(string tableName, string[] headers, OleDbType[] columnTypes)
	{
		if (string.IsNullOrEmpty(tableName))
		{
			throw new ArgumentNullException("tableName");
		}
		if (headers == null)
		{
			throw new ArgumentNullException("headers");
		}
		if (columnTypes == null)
		{
			throw new ArgumentNullException("columnTypes");
		}
		PushedDataInfo pushedDataInfo = new PushedDataInfo(PushedDataInfo.PasteType.PasteCreate);
		new PushedDataSource(sandbox);
		pushedDataInfo.LinkTableAction = PushedDataInfo.LinkTableType.Create;
		CreateTableParameters createTableParameters = new CreateTableParameters();
		createTableParameters.tableName = tableName;
		createTableParameters.columnNames = headers;
		createTableParameters.columnTypes = columnTypes;
		createTableParameters.pushedDataInfo = pushedDataInfo;
		createTableParameters.IdentifierBase = tableName + "-" + Guid.NewGuid().ToString();
		CreateLinkedTableInternal(createTableParameters);
		return pushedDataInfo;
	}

	public PushedDataInfo PasteAppendTable(DataModelingTable table, string htmlContent, bool useExcelFormat, bool firstRowAsHeaders, Dictionary<DataModelingColumn, int> columnOrderMap)
	{
		if (table == null)
		{
			throw new ArgumentNullException("table");
		}
		if (string.IsNullOrEmpty(htmlContent))
		{
			throw new ArgumentException("htmlContent");
		}
		CopyPasteActionType actionType = (table.IsInternalDataSource ? CopyPasteActionType.Embedding : CopyPasteActionType.Processing);
		PushedDataInfo pushedDataInfo = new PushedDataInfo(PushedDataInfo.PasteType.PasteAppend, actionType);
		PasteAppendReplaceTable(table, htmlContent, useExcelFormat, firstRowAsHeaders, columnOrderMap, pushedDataInfo);
		return pushedDataInfo;
	}

	public PushedDataInfo PasteReplaceTable(DataModelingTable table, string htmlContent, bool useExcelFormat, bool firstRowAsHeaders, Dictionary<DataModelingColumn, int> columnOrderMap)
	{
		if (table == null)
		{
			throw new ArgumentNullException("table");
		}
		if (string.IsNullOrEmpty(htmlContent))
		{
			throw new ArgumentException("htmlContent");
		}
		CopyPasteActionType actionType = (table.IsInternalDataSource ? CopyPasteActionType.Embedding : CopyPasteActionType.Processing);
		PushedDataInfo pushedDataInfo = new PushedDataInfo(PushedDataInfo.PasteType.PasteReplace, actionType);
		PasteAppendReplaceTable(table, htmlContent, useExcelFormat, firstRowAsHeaders, columnOrderMap, pushedDataInfo);
		return pushedDataInfo;
	}

	public static string CreateColumnName(int index)
	{
		return StorageSR.GeneratedColumnName(GetDefaultColumnName(), Convert.ToString(index, CultureInfo.InvariantCulture));
	}

	public static string GetDefaultTableName()
	{
		return StorageSR.DefaultTableName;
	}

	public static string GetDefaultColumnName()
	{
		return StorageSR.DefaultColumnName;
	}

	private void CreateTableInternal(CreateTableParameters parameters)
	{
		impl.CreateTable(parameters);
	}

	private void CreateLinkedTableInternal(CreateTableParameters parameters)
	{
		Util.DebugVerify(parameters.pushedDataSource == null);
		impl.CreateLinkedTable(parameters, out var columnIDs);
		Util.DebugVerify(columnIDs.Length == parameters.pushedDataInfo.ColumnInfoList.Count);
		LinkedTableInfo linkedTableInfo = new LinkedTableInfo();
		linkedTableInfo.ExcelTableName = parameters.pushedDataInfo.TableName;
		linkedTableInfo.GeminiTableId = parameters.pushedDataInfo.TableID;
		for (int i = 0; i < parameters.columnNames.Length; i++)
		{
			LinkedColumnInfo linkedColumnInfo = new LinkedColumnInfo();
			linkedColumnInfo.ExcelColumnName = Convert.ToString(parameters.columnNames[i], CultureInfo.CurrentCulture);
			linkedColumnInfo.GeminiColumnId = columnIDs[i];
			linkedTableInfo.AddColumn(linkedColumnInfo);
		}
		parameters.pushedDataInfo.AddLinkedTable(linkedTableInfo);
	}

	internal static object[][] ReorderColumns(object[][] data, List<string> oldColumnOrder, Dictionary<string, int> columnOrderMap)
	{
		if (data == null)
		{
			return null;
		}
		if (data.Length == 0)
		{
			return new object[0][];
		}
		int num = data[0].Length;
		if (num <= 0)
		{
			return null;
		}
		object[][] array = new object[data.Length][];
		for (int i = 0; i < data.Length; i++)
		{
			array[i] = new object[num];
		}
		int num2 = 0;
		foreach (string item in oldColumnOrder)
		{
			for (int j = 0; j < data.Length; j++)
			{
				array[j][num2] = data[j][columnOrderMap[item]];
			}
			num2++;
		}
		return array;
	}

	private static Type[] GetLinkedTableColumnTypes(string[] headers)
	{
		int num = headers.Length;
		Type[] array = new Type[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = typeof(string);
		}
		return array;
	}

	private void PasteAppendReplaceTable(DataModelingTable table, string htmlContent, bool useExcelFormat, bool firstRowAsHeaders, Dictionary<DataModelingColumn, int> columnOrderMap, PushedDataInfo pushedDataInfo)
	{
		if (!table.IsPushedData)
		{
			throw new StorageException(StorageSR.Error_CannotPasteToTableWithSource);
		}
		HtmlParser htmlParser = new HtmlParser(htmlContent, useExcelFormat);
		PushedDataSource pushedDataSource = new PushedDataSource(sandbox, htmlParser, recordColumnDataType: false);
		if (firstRowAsHeaders)
		{
			htmlParser.JumpToTable();
			htmlParser.GetNextBlockOfRows(1);
		}
		pushedDataInfo.TableID = table.Id;
		pushedDataInfo.TableName = table.Name;
		Dictionary<string, int> dictionary = null;
		if (columnOrderMap != null)
		{
			dictionary = new Dictionary<string, int>();
			foreach (DataModelingColumn key in columnOrderMap.Keys)
			{
				dictionary.Add(key.Id, columnOrderMap[key]);
			}
		}
		try
		{
			PushData(table, pushedDataSource, pushedDataInfo, dictionary);
		}
		catch (StorageOperationCancelledException)
		{
			throw;
		}
		catch (Exception innerException)
		{
			throw new StorageException(StorageSR.PastingDataFailed, innerException);
		}
	}

	internal static string CreateExcelColumnName(int index)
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

	public static void SetExcelSourceColumnIndex(DataModelingColumn column, int idx)
	{
		column.SetAnnotation("ShortColumnId", CreateExcelColumnName(idx));
	}

	public void PushData(DataModelingTable table, string xml, bool lastChunk)
	{
		impl.PushDataForExcel(table, xml, lastChunk);
	}

	internal static string GetExcelXmlTypeFromOleDbType(OleDbType type)
	{
		switch (type)
		{
		case OleDbType.Boolean:
			return "xsd:boolean";
		case OleDbType.Double:
		case OleDbType.Currency:
			return "xsd:double";
		case OleDbType.BigInt:
			return "xsd:long";
		case OleDbType.Date:
			return "xsd:dateTime";
		case OleDbType.WChar:
			return "xsd:string";
		default:
			throw new Exception();
		}
	}

	internal static string GetShortColumnId(DataModelingColumn column)
	{
		return column.GetAnnotation("ShortColumnId");
	}

	internal void PushData(DataModelingTable table, PushedDataSource pushedDataSource, PushedDataInfo pushedDataInfo, Dictionary<string, int> newColumnOrderMap)
	{
		impl.PushData(table, pushedDataSource, pushedDataInfo, newColumnOrderMap);
	}

	private static List<int> GetNoncalculatedColumnIndices(DataModelingTable table)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < table.Columns.Count; i++)
		{
			if (!table.Columns[i].IsSpecialColumn)
			{
				list.Add(i);
			}
		}
		return list;
	}

	internal static object[][] GetNextChunkOfRowsFromReader(AdomdDataReader reader, int chunkSize, List<int> filter)
	{
		if (chunkSize <= 0)
		{
			throw new ArgumentException("chunkSize <= 0", "chunkSize");
		}
		object[][] array = null;
		if (reader != null)
		{
			if (reader.IsClosed)
			{
				return null;
			}
			List<object[]> list = new List<object[]>();
			for (int i = 0; i < chunkSize; i++)
			{
				if (!reader.Read())
				{
					reader.Close();
					break;
				}
				object[] array2 = new object[filter.Count];
				int num = 0;
				for (int j = 0; j < reader.FieldCount; j++)
				{
					if (filter.Contains(j))
					{
						array2[num] = reader.GetValue(j);
						num++;
					}
				}
				list.Add(array2);
			}
			return list.ToArray();
		}
		throw new ArgumentException("Null data reader", "reader");
	}
}
