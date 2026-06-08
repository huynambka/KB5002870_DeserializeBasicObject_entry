using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Globalization;
using System.Text;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationalTableDataView : ITableDataView, IDisposable
{
	private class CustomStringSort : IComparer<object>
	{
		public int Compare(object x, object y)
		{
			string strA = Convert.ToString(x, CultureInfo.CurrentCulture);
			string strB = Convert.ToString(y, CultureInfo.CurrentCulture);
			return string.Compare(strA, strB, StringComparison.Ordinal);
		}
	}

	private DataTable dataTable;

	private RDMSCartridge cartridge;

	private ColumnFilterCollection filterCollection;

	private RelationalDataSourceConnection dataSourceConnection;

	private string tableId;

	private string tableName;

	private string schemaName;

	private string query;

	private List<IDataModelingColumn> columnList;

	private ReadOnlyCollection<IDataModelingColumn> columnCollection;

	private static object columnListLock = new object();

	private int numRows;

	private bool isSortDescending;

	private IDataModelingColumn sortColumn;

	private bool disposed;

	private bool isFilterEnabled;

	private bool needCancelCommandSupport;

	private GetReaderHelperWithCancelSupport dataReaderHelper;

	private RelationalAsyncFilterDataLoader filterValuesLoader;

	private bool[] isBinaryColumnList;

	public string TableName
	{
		get
		{
			return tableName;
		}
		set
		{
			tableName = value;
		}
	}

	public string TableId
	{
		get
		{
			return tableId;
		}
		set
		{
			tableId = value;
		}
	}

	public long RowCount
	{
		get
		{
			if (dataTable != null)
			{
				return dataTable.Rows.Count;
			}
			return 0L;
		}
	}

	public bool IsCalculated => false;

	public string QueryForCalculatedTable
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public int ColumnCount
	{
		get
		{
			if (dataTable != null)
			{
				return dataTable.Columns.Count;
			}
			return 0;
		}
	}

	public ReadOnlyCollection<IDataModelingColumn> ColumnList
	{
		get
		{
			lock (columnListLock)
			{
				if ((columnList == null || columnList.Count == 0) && dataTable != null)
				{
					for (int i = 0; i < dataTable.Columns.Count; i++)
					{
						RelationalDataColumn relationalDataColumn = new RelationalDataColumn();
						relationalDataColumn.FriendlyName = dataTable.Columns[i].Caption;
						relationalDataColumn.Id = dataTable.Columns[i].ColumnName;
						relationalDataColumn.Name = dataTable.Columns[i].Caption;
						relationalDataColumn.DataType = StorageUtility.GetOleDbType(dataTable.Columns[i].DataType);
						relationalDataColumn.IsBinaryType = isBinaryColumnList[i];
						columnList.Add(relationalDataColumn);
					}
					columnCollection = new ReadOnlyCollection<IDataModelingColumn>(columnList);
				}
			}
			return columnCollection;
		}
	}

	public ColumnFilterCollection ColumnFilters => filterCollection;

	public bool IsFilterEnabled
	{
		get
		{
			return isFilterEnabled;
		}
		set
		{
			isFilterEnabled = value;
		}
	}

	public bool IsSortDescending
	{
		get
		{
			return isSortDescending;
		}
		set
		{
			if (isSortDescending != value)
			{
				isSortDescending = value;
				Refresh();
			}
		}
	}

	public IDataModelingColumn SortColumn
	{
		get
		{
			return sortColumn;
		}
		set
		{
			if (sortColumn != value)
			{
				sortColumn = value;
				Refresh();
			}
		}
	}

	public bool SupportAsyncLoadingFilterData => true;

	public ReadOnlyCollection<object> TopDistinctValues => filterValuesLoader.TopDistinctValues;

	public event EventHandler FinishedLoadingDistinctValues;

	public RelationalTableDataView(IDataTableLight dataTable, RelationalDataSourceConnection dataSourceConnection, string queryInput, int noOfRows)
	{
		tableName = dataTable.TableName;
		tableId = dataTable.TableName;
		schemaName = dataTable.SchemaName;
		query = queryInput;
		this.dataSourceConnection = dataSourceConnection;
		cartridge = dataSourceConnection.Cartridge;
		numRows = noOfRows;
		filterCollection = new ColumnFilterCollection(this);
		columnList = new List<IDataModelingColumn>();
		columnCollection = new ReadOnlyCollection<IDataModelingColumn>(columnList);
		isFilterEnabled = true;
		dataReaderHelper = new GetReaderHelperWithCancelSupport();
		filterValuesLoader = new RelationalAsyncFilterDataLoader(this);
		filterValuesLoader.FinishedLoadingDistinctValues += filterValuesLoader_FinishedLoadingDistinctValues;
	}

	public void SetNeedCancelCommandSupport(bool needCancelCommandSupport)
	{
		this.needCancelCommandSupport = needCancelCommandSupport;
	}

	public object GetCellValue(long rowIndex, int columnIndex, bool cacheOnly)
	{
		if (dataTable != null)
		{
			int index = Convert.ToInt32(rowIndex, CultureInfo.InvariantCulture);
			return dataTable.Rows[index][columnIndex];
		}
		return null;
	}

	public ReadOnlyCollection<object> GetTopDistinctValues(IDataModelingColumn columnInterface, int topRows)
	{
		string filterSelectClause = GetFilterSelectClause(tableName, columnInterface.Name);
		List<object> list = new List<object>();
		lock (dataSourceConnection)
		{
			using IDataReader reader = GetDataReader(filterSelectClause);
			PopulateFilterValues(reader, list, topRows);
		}
		return new ReadOnlyCollection<object>(list);
	}

	public void Refresh()
	{
		LoadData();
	}

	public void Resync()
	{
		throw new NotImplementedException();
	}

	public bool ContainsColumn(IDataModelingColumn columnInterface)
	{
		if (ColumnList == null || ColumnList.Count == 0)
		{
			return false;
		}
		foreach (IDataModelingColumn column in ColumnList)
		{
			if (string.Compare(column.Name, columnInterface.Name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public string GetSqlClause(ReadOnlyCollection<string> columnListInput, int topRows)
	{
		return GetCommandText(columnListInput, topRows);
	}

	public IDataModelingColumn AddCalculatedColumn(string columnName)
	{
		throw new NotSupportedException();
	}

	public void Update(UpdateOptions updateOptions)
	{
		throw new NotSupportedException();
	}

	public int IndexOf(string columnName)
	{
		throw new NotSupportedException();
	}

	public XmlaWarningCollection Recalc()
	{
		throw new NotSupportedException();
	}

	public IList<string> ChangeFormulas(IList<int> colIndices, IList<string> names, IList<string> expressions)
	{
		throw new NotSupportedException();
	}

	public void ChangeColumnsDataType(IList<IDataModelingColumn> columns, OleDbType dataType)
	{
		throw new NotSupportedException();
	}

	public string GetAvailableCalculatedColumnName()
	{
		throw new NotSupportedException();
	}

	public bool BeginLoadTopDistinctValues(IDataModelingColumn columnInterface, int topRows)
	{
		string filterSelectClause = GetFilterSelectClause(tableName, columnInterface.Name);
		return filterValuesLoader.BeginLoadTopDistinctValues(dataSourceConnection, filterSelectClause, topRows);
	}

	public void CancelLoadTopDistinctValues()
	{
		filterValuesLoader.CancelLoadTopDistinctValues();
	}

	public void CancelCommand()
	{
		dataReaderHelper.CancelGetReader();
	}

	public bool AreSampleRowsInCommonNonTextDataType(int columnIndex, int maxTopNRows)
	{
		if (dataTable != null && dataTable.Columns.Count < columnIndex && columnIndex < 0)
		{
			return false;
		}
		if (RowCount < 2)
		{
			return false;
		}
		int num = maxTopNRows;
		if (num > RowCount)
		{
			num = (int)RowCount;
		}
		DataTypeStatistics dataTypeStatistics = new DataTypeStatistics();
		for (int i = 1; i < num; i++)
		{
			object value = dataTable.Rows[i].ItemArray[columnIndex];
			ColumnDataTypeDetector.DetectDataTypeFromString(dataTypeStatistics, value, useExcelDataType: false);
		}
		if (ColumnDataTypeDetector.IsTypeTextType(dataTypeStatistics.GetDataType()))
		{
			return false;
		}
		return true;
	}

	public void AnalyzeFirstRow(out bool hasEmptyValue, out bool hasUnEmptyFirstItemNonTextColumn, out string firstRowValuesAsString)
	{
		hasUnEmptyFirstItemNonTextColumn = false;
		hasEmptyValue = false;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < dataTable.Columns.Count; i++)
		{
			object obj = dataTable.Rows[0].ItemArray[i];
			if (obj == null)
			{
				stringBuilder.Append(string.Empty);
				hasEmptyValue = true;
				continue;
			}
			string text = Convert.ToString(obj, CultureInfo.CurrentCulture);
			stringBuilder.Append(text);
			if (text.Length == 0)
			{
				hasEmptyValue = true;
			}
			else if (!ColumnDataTypeDetector.IsTypeTextType(StorageUtility.GetOleDbType(dataTable.Columns[i].DataType)))
			{
				hasUnEmptyFirstItemNonTextColumn = true;
			}
		}
		firstRowValuesAsString = stringBuilder.ToString();
	}

	private void filterValuesLoader_FinishedLoadingDistinctValues(object sender, EventArgs e)
	{
		if (this.FinishedLoadingDistinctValues != null)
		{
			this.FinishedLoadingDistinctValues(sender, e);
		}
	}

	private void LoadData()
	{
		string commandText = query;
		if (string.IsNullOrEmpty(commandText))
		{
			commandText = GetCommandText(null, 50);
		}
		lock (dataSourceConnection)
		{
			if (needCancelCommandSupport)
			{
				using IDataReader dataReader = dataReaderHelper.GetReader(dataSourceConnection, tableName, commandText);
				dataTable = new DataTable(tableName);
				dataTable.Locale = CultureInfo.InvariantCulture;
				lock (columnListLock)
				{
					columnList.Clear();
				}
				if (dataReader != null)
				{
					PrepareTable(dataReader);
					PopulateValues(dataReader);
				}
			}
			else
			{
				using IDataReader dataReader2 = GetDataReader(commandText);
				dataTable = new DataTable(tableName);
				dataTable.Locale = CultureInfo.InvariantCulture;
				lock (columnListLock)
				{
					columnList.Clear();
				}
				if (dataReader2 != null)
				{
					PrepareTable(dataReader2);
					PopulateValues(dataReader2);
				}
			}
		}
		RemoveUnsupportedColumn(dataTable);
	}

	private void RemoveUnsupportedColumn(DataTable dataTableInput)
	{
		DataTable dataTable = PrepareStandBySchemaTable();
		if (dataTableInput == null || dataTableInput.Columns.Count == 0)
		{
			return;
		}
		for (int num = dataTableInput.Columns.Count - 1; num >= 0; num--)
		{
			DataColumn dataColumn = dataTableInput.Columns[num];
			if (dataColumn != null && !StorageUtility.IsDataTypeSupported(dataColumn.DataType))
			{
				string name = Convert.ToString(dataColumn.ColumnName, CultureInfo.InvariantCulture);
				if (dataTable == null || !dataTable.Columns.Contains(name) || !StorageUtility.IsDataTypeSupported(dataTable.Columns[name].DataType))
				{
					dataTableInput.Columns.Remove(dataTableInput.Columns[num]);
				}
			}
		}
	}

	private string GetCommandText(ReadOnlyCollection<string> columnListInput, int topRows)
	{
		SqlQueryGenerator sqlQueryGenerator = new SqlQueryGenerator(cartridge, dataSourceConnection.IsDataFeedConnection);
		if (dataSourceConnection.IsDataFeedConnection)
		{
			return sqlQueryGenerator.SelectAllQuery(schemaName, tableName);
		}
		string empty = string.Empty;
		empty = ((columnListInput != null && columnListInput.Count != 0) ? sqlQueryGenerator.SelectQuery(schemaName, tableName, columnListInput, topRows) : sqlQueryGenerator.SelectAllQuery(schemaName, tableName, topRows));
		string whereClause = GetWhereClause();
		if (!string.IsNullOrEmpty(whereClause))
		{
			empty = empty + " WHERE " + whereClause;
		}
		if (sortColumn != null)
		{
			empty += string.Format(CultureInfo.InvariantCulture, " ORDER BY {0}{1}{2}", cartridge.IdentStartQuote, SandboxNameValidators.EscapeCharacters(sortColumn.Name, cartridge.IdentEndQuote), cartridge.IdentEndQuote);
			if (isSortDescending)
			{
				empty += " DESC ";
			}
		}
		return sqlQueryGenerator.HandleTopRows(empty, dataSourceConnection);
	}

	internal IDataReader GetDataReader(string commandText)
	{
		DbCommand dbCommand = null;
		try
		{
			dbCommand = dataSourceConnection.CreateCommand();
			dbCommand.CommandText = commandText;
			return dbCommand.ExecuteReader(CommandBehavior.SingleResult | CommandBehavior.SequentialAccess);
		}
		catch (Exception ex)
		{
			throw new StorageException(StorageSR.FailedToRetrieveData(tableName, ex.Message), ex);
		}
		finally
		{
			if (dbCommand != null)
			{
				dbCommand.Dispose();
				dbCommand = null;
			}
		}
	}

	private void PrepareTable(IDataReader reader)
	{
		DataTable dataTable = null;
		try
		{
			dataTable = reader.GetSchemaTable();
			if (dataTable.Rows.Count > 0)
			{
				isBinaryColumnList = new bool[dataTable.Rows.Count];
			}
			int num = 0;
			foreach (DataRow row in dataTable.Rows)
			{
				Type type = (Type)row["DataType"];
				bool flag = false;
				if (type == typeof(byte[]))
				{
					isBinaryColumnList[num++] = true;
					type = typeof(string);
					flag = true;
				}
				else
				{
					isBinaryColumnList[num++] = false;
				}
				string columnName = Convert.ToString(row["ColumnName"], CultureInfo.InvariantCulture);
				DataColumn dataColumn = new DataColumn(columnName, type);
				if (type == typeof(string))
				{
					int num2 = Convert.ToInt32(row["ColumnSize"], CultureInfo.InvariantCulture);
					if (flag && num2 < StorageSR.PreviewBinaryColumnText.Length)
					{
						num2 = StorageSR.PreviewBinaryColumnText.Length;
					}
					dataColumn.MaxLength = num2;
				}
				if (!this.dataTable.Columns.Contains(dataColumn.ColumnName))
				{
					this.dataTable.Columns.Add(dataColumn);
					continue;
				}
				dataColumn.Expression = dataColumn.ColumnName;
				int num3 = 1;
				string empty = string.Empty;
				while (true)
				{
					empty = string.Format(CultureInfo.InvariantCulture, "{0} {1}", dataColumn.ColumnName, num3);
					if (!this.dataTable.Columns.Contains(empty))
					{
						break;
					}
					num3++;
				}
				dataColumn.ColumnName = empty;
				this.dataTable.Columns.Add(dataColumn);
			}
		}
		catch (Exception ex)
		{
			throw new StorageException(StorageSR.FailedToRetrieveData(tableName, ex.Message), ex);
		}
		finally
		{
			dataTable?.Dispose();
		}
	}

	private DataTable PrepareStandBySchemaTable()
	{
		try
		{
			if (!dataSourceConnection.IsDataFeedConnection && !StorageUtility.IsODataDataSourceType(dataSourceConnection.SourceType) && dataSourceConnection.SourceType != DataSourceType.Sybase)
			{
				return dataSourceConnection.GetTableSchemaInfo(schemaName, tableName, isView: false);
			}
		}
		catch
		{
		}
		return null;
	}

	private void PopulateValues(IDataReader reader)
	{
		try
		{
			int fieldCount = reader.FieldCount;
			object[] array = new object[fieldCount];
			int num = numRows;
			if (fieldCount <= 0)
			{
				return;
			}
			bool flag = true;
			bool flag2 = false;
			while (num > 0 && reader.Read())
			{
				if (StorageUtility.DoesConnectionUseAceProvider(dataSourceConnection.ConnectionString) && StorageUtility.UseRemoteServerForAceProvider())
				{
					GetValuesOneByOne(reader, array);
				}
				else
				{
					reader.GetValues(array);
				}
				if (flag || flag2)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] != null && array[i].GetType() == typeof(byte[]))
						{
							array.SetValue(StorageSR.PreviewBinaryColumnText, i);
							flag2 = true;
						}
					}
					flag = false;
				}
				dataTable.Rows.Add(array);
				num--;
			}
		}
		catch (Exception ex)
		{
			throw new StorageException(StorageSR.FailedToRetrieveData(tableName, ex.Message), ex);
		}
	}

	private string GetWhereClause()
	{
		string text = string.Empty;
		if (filterCollection.Count != 0)
		{
			foreach (ColumnFilter item in filterCollection)
			{
				text = text + item.FilterExpression.GetRDMSSQLClause(item.Column, cartridge) + " AND ";
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Substring(0, text.Length - 4);
			}
		}
		return text;
	}

	private void GetValuesOneByOne(IDataReader reader, object[] values)
	{
		int fieldCount = reader.FieldCount;
		if (fieldCount < values.Length)
		{
			return;
		}
		for (int i = 0; i < fieldCount; i++)
		{
			if (reader.IsDBNull(i))
			{
				values[i] = null;
				continue;
			}
			try
			{
				Type fieldType = reader.GetFieldType(i);
				if (fieldType == typeof(string))
				{
					values[i] = reader.GetString(i);
				}
				else if (fieldType == typeof(Guid))
				{
					values[i] = reader.GetGuid(i);
				}
				else if (fieldType == typeof(byte))
				{
					values[i] = reader.GetByte(i);
				}
				else if (fieldType == typeof(DateTime))
				{
					values[i] = reader.GetDateTime(i);
				}
				else if (fieldType == typeof(bool))
				{
					values[i] = reader.GetBoolean(i);
				}
				else if (fieldType == typeof(decimal))
				{
					values[i] = reader.GetDecimal(i);
				}
				else if (fieldType == typeof(double))
				{
					values[i] = reader.GetDouble(i);
				}
				else if (fieldType == typeof(float))
				{
					values[i] = reader.GetFloat(i);
				}
				else if (fieldType == typeof(short))
				{
					values[i] = reader.GetInt16(i);
				}
				else if (fieldType == typeof(int))
				{
					values[i] = reader.GetInt32(i);
				}
				else if (fieldType == typeof(long))
				{
					values[i] = reader.GetInt64(i);
				}
				else
				{
					values[i] = null;
				}
			}
			catch (Exception)
			{
				values[i] = null;
			}
		}
	}

	private string GetFilterSelectClause(string tableNameInput, string columnName)
	{
		SqlQueryGenerator sqlQueryGenerator = new SqlQueryGenerator(cartridge, dataSourceConnection.IsDataFeedConnection);
		if (dataSourceConnection.IsDataFeedConnection)
		{
			return tableNameInput;
		}
		string text = sqlQueryGenerator.SelectDistinctQuery(schemaName, tableNameInput, columnName);
		string filterWhereClause = GetFilterWhereClause(columnName);
		if (!string.IsNullOrEmpty(filterWhereClause))
		{
			text = (filterWhereClause.Contains(" WHERE ") ? string.Format(CultureInfo.InvariantCulture, "{0} AND {1}", text, filterWhereClause) : string.Format(CultureInfo.InvariantCulture, "{0} WHERE {1}", text, filterWhereClause));
		}
		return sqlQueryGenerator.HandleTopRows(text, dataSourceConnection);
	}

	internal void PopulateFilterValues(IDataReader reader, List<object> values, int topRows)
	{
		try
		{
			while (topRows > 0 && reader.Read())
			{
				values.Add(reader.GetValue(0));
				topRows--;
			}
			try
			{
				values.Sort();
			}
			catch (InvalidOperationException)
			{
				try
				{
					values.Sort(new CustomStringSort());
				}
				catch (InvalidOperationException)
				{
				}
			}
		}
		catch (Exception ex3)
		{
			throw new StorageException(StorageSR.FailedToRetrieveData(tableName, ex3.Message), ex3);
		}
	}

	private string GetFilterWhereClause(string columnName)
	{
		string text = string.Empty;
		if (filterCollection.Count != 0)
		{
			foreach (ColumnFilter item in filterCollection)
			{
				if (string.Compare(item.Column.Name, columnName, StringComparison.OrdinalIgnoreCase) != 0)
				{
					text = text + item.FilterExpression.GetRDMSSQLClause(item.Column, cartridge) + " AND ";
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Substring(0, text.Length - 4);
			}
		}
		return text;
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
		if (disposing)
		{
			if (dataReaderHelper != null)
			{
				dataReaderHelper.Dispose();
			}
			if (filterValuesLoader != null)
			{
				filterValuesLoader.Dispose();
			}
			if (dataTable != null)
			{
				dataTable.Dispose();
			}
			if (filterCollection != null)
			{
				filterCollection.Dispose();
			}
		}
		disposed = true;
	}

	public object GetCellValueOnEditableColumn(long rowIndex, int columnIndex, bool cacheOnly)
	{
		throw new NotSupportedException();
	}

	public void RecordEdit(long rowIndex, int columnIndex, object value)
	{
		throw new NotSupportedException();
	}
}
