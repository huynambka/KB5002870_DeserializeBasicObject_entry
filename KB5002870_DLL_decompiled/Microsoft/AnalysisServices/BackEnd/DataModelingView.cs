using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingView : ITableDataView, IDisposable
{
	private const int MAX_PAGE_SIZE = 1000;

	private DataModelingSandbox sandbox;

	private DataModelingTable table;

	private ColumnFilterCollection filterCollection;

	private long? rowCount;

	private string id;

	private ListValueFilterDataLoader filterDataLoader;

	private CacheManager cacheManager;

	private bool isSortDescending;

	private IDataModelingColumn sortColumn;

	private Thread delayedLoadingThread;

	private bool isPagingEnabled;

	private bool isPagingAsynchronous;

	private bool disposed;

	private static Dictionary<DAXAggregation, HashSet<OleDbType>> invalidAggregationTypes;

	public DataModelingTable Table => table;

	public bool IsCalculated => Table.IsCalculated;

	public string QueryForCalculatedTable
	{
		get
		{
			if (Table != null && Table.IsCalculated)
			{
				return Table.QueryForCalculatedTable;
			}
			return null;
		}
	}

	public ReadOnlyCollection<IDataModelingColumn> ColumnList
	{
		get
		{
			if (Table != null && Table.Columns != null)
			{
				return new ReadOnlyCollection<IDataModelingColumn>(Table.Columns.ColumnsView);
			}
			return new ReadOnlyCollection<IDataModelingColumn>(new List<IDataModelingColumn>());
		}
	}

	public long RowCount
	{
		get
		{
			if (!rowCount.HasValue)
			{
				RefreshRowCount();
			}
			return rowCount.Value;
		}
	}

	public int ColumnCount
	{
		get
		{
			if (Table == null || Table.Columns == null)
			{
				return 0;
			}
			return Table.Columns.Count - 1;
		}
	}

	public int NotSpecialColumnCount
	{
		get
		{
			if (Table == null || Table.Columns == null)
			{
				return 0;
			}
			int num = 0;
			foreach (DataModelingColumn column in Table.Columns)
			{
				if (!column.IsRowNumber && !column.IsCalculated)
				{
					num++;
				}
			}
			return num;
		}
	}

	public ColumnFilterCollection ColumnFilters => filterCollection;

	public bool IsFilterEnabled
	{
		get
		{
			return true;
		}
		set
		{
			IsFilterEnabled = value;
		}
	}

	public string TableName
	{
		get
		{
			if (Table != null)
			{
				return Table.Name;
			}
			return string.Empty;
		}
		set
		{
			if (Table != null)
			{
				Table.Name = value;
			}
		}
	}

	public string TableId => Table.Id;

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
				RefreshCache();
				isSortDescending = value;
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
				RefreshCache();
				sortColumn = value;
			}
		}
	}

	public bool IsPagingEnabled
	{
		get
		{
			return isPagingEnabled;
		}
		set
		{
			isPagingEnabled = value;
		}
	}

	public bool SupportAsyncLoadingFilterData => true;

	public ReadOnlyCollection<object> TopDistinctValues => filterDataLoader.TopDistinctValues;

	public event EventHandler TableDataChanged;

	public event EventHandler FinishedLoadingDistinctValues;

	public DataModelingView(DataModelingTable table)
	{
		sandbox = table.Sandbox;
		this.table = table;
		filterCollection = new ColumnFilterCollection(this);
		cacheManager = sandbox.CacheManager;
		id = Convert.ToString(Guid.NewGuid(), CultureInfo.InvariantCulture);
		rowCount = null;
		isPagingEnabled = true;
		isPagingAsynchronous = false;
		filterDataLoader = new ListValueFilterDataLoader(this);
		filterDataLoader.FinishedLoadingDistinctValues += filterDataLoader_FinishedLoadingDistinctValues;
		if (invalidAggregationTypes == null)
		{
			invalidAggregationTypes = new Dictionary<DAXAggregation, HashSet<OleDbType>>();
			HashSet<OleDbType> value = new HashSet<OleDbType>
			{
				OleDbType.WChar,
				OleDbType.BSTR,
				OleDbType.Char,
				OleDbType.LongVarChar,
				OleDbType.LongVarWChar,
				OleDbType.VarChar,
				OleDbType.VarWChar,
				OleDbType.Boolean
			};
			invalidAggregationTypes.Add(DAXAggregation.Sum, value);
			invalidAggregationTypes.Add(DAXAggregation.Min, value);
			invalidAggregationTypes.Add(DAXAggregation.Max, value);
			invalidAggregationTypes.Add(DAXAggregation.Average, value);
			invalidAggregationTypes.Add(DAXAggregation.DistinctCount, new HashSet<OleDbType> { OleDbType.Boolean });
			invalidAggregationTypes.Add(DAXAggregation.StdDev, value);
			invalidAggregationTypes.Add(DAXAggregation.StdDevp, value);
			invalidAggregationTypes.Add(DAXAggregation.Var, value);
			invalidAggregationTypes.Add(DAXAggregation.Varp, value);
		}
		Refresh();
	}

	public void SetNeedCancelCommandSupport(bool needCancelCommandSupport)
	{
		throw new NotImplementedException();
	}

	public void Refresh()
	{
		rowCount = null;
		cacheManager.Flush(id);
		OnTableDataChanged(EventArgs.Empty);
	}

	public void RefreshCache()
	{
		cacheManager.Flush(id);
		OnTableDataChanged(EventArgs.Empty);
	}

	public void Resync()
	{
		string originalSortColumnName = ((sortColumn == null) ? string.Empty : sortColumn.Name);
		bool flag = isSortDescending;
		if (Table != null)
		{
			Table.Refresh();
		}
		Refresh();
		isSortDescending = flag;
		if (ColumnList != null)
		{
			sortColumn = ColumnList.FirstOrDefault((IDataModelingColumn c) => string.CompareOrdinal(c.Name, originalSortColumnName) == 0);
		}
		else
		{
			sortColumn = null;
		}
	}

	public int IndexOf(string columnName)
	{
		IDataModelingColumn dataModelingColumn = ColumnList.First((IDataModelingColumn col) => string.CompareOrdinal(col.Name, columnName) == 0);
		if (dataModelingColumn == null)
		{
			return -1;
		}
		return ColumnList.IndexOf(dataModelingColumn);
	}

	public void CancelCommand()
	{
		throw new NotImplementedException();
	}

	public bool ContainsColumn(IDataModelingColumn columnInterface)
	{
		DataModelingColumn dataModelingColumn = columnInterface as DataModelingColumn;
		foreach (DataModelingColumn column in ColumnList)
		{
			if (string.Equals(column.Id, dataModelingColumn.Id, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	private bool RemoveColumnAfterFailedAdd(DataModelingColumn column)
	{
		if (!column.IsCalculated)
		{
			sandbox.CurrentTransaction.DataSourceAnnotationUpdate(Table.Id);
		}
		Table.Columns.Remove(column, fromFailedAdd: true);
		Refresh();
		return true;
	}

	public bool RemoveColumns(List<DataModelingColumn> items)
	{
		if (items.Count > 0 && items.Exists((DataModelingColumn column) => !column.IsCalculated))
		{
			sandbox.CurrentTransaction.DataSourceAnnotationUpdate(Table.Id);
		}
		List<DataModelingColumn> list = new List<DataModelingColumn>();
		foreach (DataModelingColumn item in items)
		{
			if (item.Table == Table)
			{
				list.Add(item);
			}
		}
		Table.Columns.Remove(list);
		sandbox.Perspectives.CheckForDeletedReferences();
		Table.Sandbox.CommitUpdates();
		Table.Sandbox.RefreshTable();
		foreach (DataModelingColumn item2 in list)
		{
			foreach (ColumnFilter item3 in filterCollection)
			{
				if (item3.Column == item2)
				{
					filterCollection.Remove(item3);
					break;
				}
			}
			if (sortColumn == item2)
			{
				sortColumn = null;
			}
		}
		Refresh();
		return true;
	}

	public object GetCellValue(long rowIndex, int columnIndex, bool cacheOnly)
	{
		if (!IsValidCell(rowIndex, columnIndex))
		{
			return null;
		}
		object value = null;
		if (!cacheManager.GetValue(id, columnIndex, rowIndex, out value) && !cacheOnly)
		{
			if (isPagingAsynchronous)
			{
				cacheManager.AddPendingPage(id, rowIndex, 1000);
				if (delayedLoadingThread == null)
				{
					delayedLoadingThread = new Thread(DelayedLoading);
				}
				else
				{
					delayedLoadingThread.Join();
					delayedLoadingThread = new Thread(DelayedLoading);
				}
				delayedLoadingThread.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
				delayedLoadingThread.Start(rowIndex);
			}
			else
			{
				Array[] values = LoadValues(rowIndex);
				cacheManager.AddPage(id, rowIndex, values);
			}
			bool value2 = cacheManager.GetValue(id, columnIndex, rowIndex, out value);
		}
		return value;
	}

	public string GetSqlClause(ReadOnlyCollection<string> columnListInput, int topRows)
	{
		return string.Empty;
	}

	public IDataModelingColumn AddCalculatedColumn(string columnName)
	{
		return Table.AddCalculatedColumn(columnName);
	}

	public void Update()
	{
		Table.ScheduleUpdate();
		Table.Sandbox.CommitUpdates();
		Resync();
	}

	public XmlaWarningCollection Recalc()
	{
		XmlaWarningCollection result = Table.Sandbox.HandleProcessRecalc(skipImpactToTablesAnalyser: false);
		Refresh();
		return result;
	}

	public IList<string> ChangeFormulas(IList<int> colIndices, IList<string> names, IList<string> expressions)
	{
		return ChangeFormulas(colIndices, names, expressions, suspendImpact: false);
	}

	public IList<string> ChangeFormulas(IList<int> colIndices, IList<string> names, IList<string> expressions, bool suspendImpact)
	{
		List<IDataModelingColumn> addedColumns = new List<IDataModelingColumn>();
		List<string> oldExpressions = new List<string>();
		List<string> list = new List<string>(names.Count);
		int? existingColumnIndex = null;
		try
		{
			if (suspendImpact)
			{
				sandbox.SuspendImpact();
			}
			for (int i = 0; i < colIndices.Count; i++)
			{
				int currentColIndex = colIndices[i];
				string name = names[i];
				string expression = expressions[i];
				string item = ChangeFormulaAtIndex(currentColIndex, name, expression, addedColumns, oldExpressions, existingColumnIndex);
				list.Add(item);
			}
		}
		finally
		{
			if (suspendImpact)
			{
				sandbox.ResumeImpact();
			}
		}
		UpdateAddedColumns(addedColumns, oldExpressions, colIndices);
		return list;
	}

	public void ChangeColumnsDataType(IList<IDataModelingColumn> columns, OleDbType dataType)
	{
		if (columns.Count == 0)
		{
			return;
		}
		Dictionary<IDataModelingColumn, OleDbType> dictionary = new Dictionary<IDataModelingColumn, OleDbType>();
		foreach (IDataModelingColumn column in columns)
		{
			if (column != null)
			{
				if (StorageUtility.TypeChangeIsMetadataChange(column.DataType, dataType))
				{
					sandbox.RequireMetadataDirty();
				}
				dictionary.Add(column, column.DataType);
				column.DataType = dataType;
				DeleteImplicitInvalidMeasures(column);
			}
		}
		try
		{
			Table.ScheduleUpdate();
		}
		catch (Exception ex)
		{
			foreach (KeyValuePair<IDataModelingColumn, OleDbType> item in dictionary)
			{
				item.Key.DataType = item.Value;
			}
			if (!(ex is StorageOperationCancelledException))
			{
				throw new StorageException(StorageSR.FailedToChangeColumnDataType, ex);
			}
		}
	}

	private void DeleteImplicitInvalidMeasures(IDataModelingColumn column)
	{
		OleDbType dataType = column.DataType;
		if (sandbox == null || sandbox.Tables == null || !(column is DataModelingColumn dataModelingColumn))
		{
			return;
		}
		List<DataModelingImplicitMeasure> list = new List<DataModelingImplicitMeasure>();
		DataModelingTable dataModelingTable = dataModelingColumn.Table;
		if (dataModelingTable.Measures == null)
		{
			return;
		}
		foreach (DataModelingMeasure measure in dataModelingTable.Measures)
		{
			if (measure is DataModelingImplicitMeasure dataModelingImplicitMeasure && string.CompareOrdinal(dataModelingImplicitMeasure.AggregatedColumn.ColumnName, column.Name) == 0 && IsMeasureNotValid(dataModelingImplicitMeasure, dataType))
			{
				list.Add(dataModelingImplicitMeasure);
			}
		}
		foreach (DataModelingImplicitMeasure item in list)
		{
			dataModelingTable.Measures.Remove(item.Name);
		}
	}

	private bool IsMeasureNotValid(DataModelingImplicitMeasure implicitMeasure, OleDbType aggregateColumnDataType)
	{
		HashSet<OleDbType> value = null;
		if (invalidAggregationTypes.TryGetValue(implicitMeasure.Aggregation, out value) && value.Contains(aggregateColumnDataType))
		{
			return true;
		}
		return false;
	}

	public string GetAvailableCalculatedColumnName()
	{
		string text = null;
		int num = 1;
		do
		{
			text = StorageSR.CalculatedColumnName(num++);
		}
		while (HasNameCollisionWithCurrentTable(text) || HasNameCollisionWithCalcualtedTableColumns(text));
		return text;
	}

	internal string GetFilterSqlQuery(DataModelingColumn column, int numRows, out CommandParameters parameters)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", GetFilterSelectClause(column, numRows), GenerateFromClause(), GenerateJoinClause(), GenerateFilterSQLWhereClause(column, out parameters));
	}

	private bool HasNameCollisionWithCalcualtedTableColumns(string nameCandidate)
	{
		return sandbox.Tables.Any((DataModelingTable t) => t.IsCalculated && t.Columns.Any((DataModelingColumn c) => c.Name.Equals(nameCandidate, StringComparison.CurrentCulture)));
	}

	private bool HasNameCollisionWithCurrentTable(string nameCandidate)
	{
		return ColumnList.Any((IDataModelingColumn column) => column.Name.Equals(nameCandidate, StringComparison.CurrentCulture));
	}

	private void filterDataLoader_FinishedLoadingDistinctValues(object sender, EventArgs e)
	{
		if (this.FinishedLoadingDistinctValues != null)
		{
			this.FinishedLoadingDistinctValues(sender, e);
		}
	}

	private void DelayedLoading(object rowValue)
	{
		long num = Convert.ToInt64(rowValue, CultureInfo.InvariantCulture);
		Array[] values = LoadValues(num);
		cacheManager.CompletedLoading(id, num, values, 1000);
	}

	private Array[] LoadValues(long rowNum)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		if (ColumnList.Any((IDataModelingColumn e) => (int)e.ProcessingState == 2))
		{
			for (int num = 0; num < ColumnList.Count; num++)
			{
				if ((int)ColumnList[num].ProcessingState == 2)
				{
					dictionary.Add(num, ColumnList[num].Name);
				}
			}
		}
		CommandParameters commandParameters;
		string commandText = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", GenerateSelectClause(rowNum), GenerateFromClause(), GenerateJoinClause(), GenerateSQLWhereClause(out commandParameters), GenerateSQLOrderByClause());
		PrepareDataStructure(out var tableData);
		using (new GeminiAdomdCommand())
		{
			AdomdDataReader val = ExecuteCommand(commandText, commandParameters);
			try
			{
				PopulateValues(val, tableData, dictionary);
				return tableData;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private void PrepareDataStructure(out Array[] tableData)
	{
		tableData = new Array[ColumnCount];
		ReadOnlyCollection<IDataModelingColumn> columnList = ColumnList;
		for (int i = 0; i < ColumnCount; i++)
		{
			Type elementType = StorageUtility.ConvertNullableColumnType(columnList[i].DataType);
			if (isPagingEnabled)
			{
				tableData[i] = Array.CreateInstance(elementType, 1000);
				continue;
			}
			tableData[i] = Array.CreateInstance(elementType, RowCount);
		}
	}

	private AdomdDataReader ExecuteCommand(string commandText, CommandParameters parameters)
	{
		DataModelingSandbox dataModelingSandbox = Table.Sandbox;
		try
		{
			return dataModelingSandbox.AdomdConnectionManager.ExecuteReader(commandText, parameters);
		}
		catch (AdomdErrorResponseException)
		{
			return null;
		}
		catch (AdomdException)
		{
			return null;
		}
		catch (DataModelingSandboxConnection.AdomdInvalidConnection)
		{
			return null;
		}
	}

	private void PopulateValues(AdomdDataReader reader, Array[] tableData, Dictionary<int, string> invalidColumns)
	{
		long num = 0L;
		if (reader == null)
		{
			return;
		}
		while (reader.Read())
		{
			for (int i = 0; i < ColumnCount; i++)
			{
				if (!invalidColumns.ContainsKey(i))
				{
					try
					{
						int ordinal = reader.GetOrdinal(ColumnList[i].Name);
						tableData[i].SetValue(reader.GetValue(ordinal), num);
					}
					catch (InvalidCastException)
					{
					}
				}
			}
			num++;
		}
	}

	private void RefreshRowCount()
	{
		CommandParameters parameters;
		string commandText = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", GetCountSelectClause(), GenerateFromClause(), GenerateJoinClause(), GenerateSQLWhereClause(out parameters));
		DataModelingSandbox sandbox = Table.Sandbox;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		using (new GeminiAdomdCommand())
		{
			try
			{
				DataModelingConnectionRetry.ExecuteOperation<AdomdException>(sandbox.SandboxConnection, retryable: false, (ExecuteRetryCode)delegate
				{
					sandbox.AdomdConnectionManager.Fill(commandText, dataTable, parameters);
				});
			}
			catch (AdomdException)
			{
				rowCount = 0L;
				return;
			}
			object obj = dataTable.Rows[0][0];
			if (obj is DBNull)
			{
				rowCount = 0L;
			}
			else
			{
				rowCount = Convert.ToInt64(obj, CultureInfo.InvariantCulture);
			}
			if (rowCount >= int.MaxValue)
			{
				rowCount = 2147483646L;
			}
		}
	}

	private static string GetCountSelectClause()
	{
		StringBuilder stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "SELECT Count(*) "));
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	private string GenerateSelectClause(long rowNum)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		StringBuilder stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "SELECT "));
		if (IsPagingEnabled)
		{
			if (rowNum > 1)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "SKIP {0} TOP {1} ", rowNum, 1000));
			}
			else
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "TOP {0} ", 1000));
			}
		}
		foreach (DataModelingColumn column in ColumnList)
		{
			if ((int)column.ProcessingState != 2)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "[{0}].[${1}].[{2}], ", GetCubeName(column.Table), column.Table.Name, SandboxNameValidators.EscapeSpecialCharacters(column.Name)));
			}
		}
		stringBuilder.Remove(stringBuilder.Length - 2, 2);
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " "));
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	private string GetFilterSelectClause(DataModelingColumn column, int numRows)
	{
		StringBuilder stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "SELECT "));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "TOP {0} DISTINCT ", numRows));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "[{0}].[${1}].[{2}] ", GetCubeName(column.Table), column.Table.Name, SandboxNameValidators.EscapeSpecialCharacters(column.Name)));
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	private string GenerateFromClause()
	{
		return string.Format(CultureInfo.InvariantCulture, "FROM [{0}].[${1}] ", GetCubeName(Table), Table.Name);
	}

	private string GenerateJoinClause()
	{
		return string.Empty;
	}

	private string GenerateSQLWhereClause(out CommandParameters commandParameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		commandParameters = new CommandParameters();
		IEnumerable<ColumnFilter> enumerable = ColumnFilters.Where((ColumnFilter x) => ((DataModelingColumn)x.Column).IsColumnQueriable);
		if (enumerable.Any())
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "WHERE"));
			foreach (ColumnFilter item in enumerable)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " {0} AND", item.GetSQLClause(out var parameters)));
				commandParameters.AddRange(parameters);
			}
			stringBuilder.Remove(stringBuilder.Length - 4, 4);
		}
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	private string GenerateSQLOrderByClause()
	{
		if (sortColumn == null || !Table.Columns.ContainsName(sortColumn.Name))
		{
			return string.Empty;
		}
		DataModelingColumn dataModelingColumn = Table.Columns[sortColumn.Name];
		if (!dataModelingColumn.IsColumnQueriable)
		{
			return string.Empty;
		}
		string sortByColumnName = dataModelingColumn.SortByColumnName;
		if (!string.IsNullOrEmpty(sortByColumnName))
		{
			DataModelingColumn dataModelingColumn2 = Table.Columns[sortByColumnName];
			if (!dataModelingColumn2.IsColumnQueriable)
			{
				return string.Empty;
			}
		}
		string text = (isSortDescending ? " DESC" : "");
		return string.Format(CultureInfo.InvariantCulture, " ORDER BY [{0}]{1}", SandboxNameValidators.EscapeSpecialCharacters(sortColumn.Name), text);
	}

	private string GenerateFilterSQLWhereClause(DataModelingColumn column, out CommandParameters commandParameters)
	{
		ColumnFilter columnFilter = ColumnFilters[column];
		int num = ColumnFilters.Count;
		if (columnFilter != null)
		{
			num--;
		}
		StringBuilder stringBuilder = new StringBuilder();
		commandParameters = new CommandParameters();
		if (num > 0)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "WHERE"));
			foreach (ColumnFilter columnFilter2 in ColumnFilters)
			{
				if (columnFilter2 != columnFilter)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " {0} AND", columnFilter2.GetSQLClause(out var parameters)));
					commandParameters.AddRange(parameters);
				}
			}
			stringBuilder.Remove(stringBuilder.Length - 4, 4);
		}
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " ORDER BY [{0}]", SandboxNameValidators.EscapeSpecialCharacters(column.Name), CultureInfo.InvariantCulture));
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	private static string GetCubeName(DataModelingTable tableInput)
	{
		return tableInput.Sandbox.ModelName;
	}

	private bool IsValidCell(long rowIndex, int columnIndex)
	{
		if (rowIndex < 0 || rowIndex >= RowCount)
		{
			return false;
		}
		if (columnIndex < 0 || columnIndex >= ColumnCount)
		{
			return false;
		}
		return true;
	}

	private string ChangeFormulaAtIndex(int currentColIndex, string name, string expression, List<IDataModelingColumn> addedColumns, List<string> oldExpressions, int? existingColumnIndex)
	{
		IDataModelingColumn dataModelingColumn;
		if (currentColIndex < 0 || currentColIndex >= ColumnCount)
		{
			if (string.IsNullOrEmpty(name))
			{
				name = GetAvailableCalculatedColumnName();
			}
			dataModelingColumn = AddCalculatedColumn(name);
			name = dataModelingColumn.Name;
			addedColumns.Add(dataModelingColumn);
			oldExpressions.Add(null);
			sandbox.RequireMetadataDirty();
		}
		else
		{
			_ = existingColumnIndex.HasValue;
			existingColumnIndex = currentColIndex;
			dataModelingColumn = ColumnList[currentColIndex];
			oldExpressions.Add(dataModelingColumn.Expression);
			addedColumns.Add(null);
			sandbox.RequireMetadataDirtyOnTypeChange((DataModelingColumn)dataModelingColumn);
		}
		dataModelingColumn.Expression = expression;
		return name;
	}

	private void UpdateAddedColumns(List<IDataModelingColumn> addedColumns, List<string> oldExpressions, IList<int> colIndices)
	{
		try
		{
			Update();
		}
		catch
		{
			for (int i = 0; i < addedColumns.Count; i++)
			{
				if (addedColumns[i] != null)
				{
					RemoveColumnAfterFailedAdd((DataModelingColumn)addedColumns[i]);
				}
				else
				{
					ColumnList[colIndices[i]].Expression = oldExpressions[i];
				}
			}
			throw;
		}
	}

	public bool BeginLoadTopDistinctValues(IDataModelingColumn columnInterface, int topRows)
	{
		return filterDataLoader.BeginLoadTopDistinctValues(columnInterface as DataModelingColumn, topRows);
	}

	public void CancelLoadTopDistinctValues()
	{
		filterDataLoader.Cancel();
	}

	public ReadOnlyCollection<object> GetTopDistinctValues(IDataModelingColumn columnInterface, int topRows)
	{
		DataModelingColumn dataModelingColumn = columnInterface as DataModelingColumn;
		ValidateFilterRequest(dataModelingColumn);
		string filterMDXQuery = filterDataLoader.GetFilterMDXQuery(dataModelingColumn, topRows);
		List<object> list = ExecuteFilterMDXQuery(dataModelingColumn, filterMDXQuery);
		return new ReadOnlyCollection<object>(list);
	}

	private void ValidateFilterRequest(DataModelingColumn column)
	{
		if (!ContainsColumn(column))
		{
			throw new ArgumentException(StorageSR.ColumnNotPartOfTable(column.Name, column.Table.Name));
		}
	}

	private List<object> ExecuteFilterMDXQuery(DataModelingColumn column, string commandText)
	{
		DataModelingSandbox dataModelingSandbox = column.Table.Sandbox;
		List<object> list = new List<object>();
		Type conversionType = OleDbTypeConverter.Convert(column.DataType);
		using (new GeminiAdomdCommand())
		{
			try
			{
				CellSet val = dataModelingSandbox.AdomdConnectionManager.ExecuteCellSet(commandText);
				for (int i = 0; i < val.Axes[1].Set.Tuples.Count; i++)
				{
					string caption = val.Axes[1].Positions[i].Members[0].Caption;
					if (string.IsNullOrEmpty(caption))
					{
						list.Add(null);
					}
					else
					{
						list.Add(Convert.ChangeType(caption, conversionType, CultureInfo.InvariantCulture));
					}
				}
				return list;
			}
			catch (AdomdConnectionException)
			{
				return list;
			}
		}
	}

	private string GenerateMDXWhereClause(DataModelingColumn column)
	{
		ColumnFilter columnFilter = ColumnFilters[column];
		int num = ColumnFilters.Count;
		if (columnFilter != null)
		{
			num--;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (num == 1)
		{
			foreach (ColumnFilter columnFilter2 in ColumnFilters)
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
			foreach (ColumnFilter columnFilter3 in ColumnFilters)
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

	private void OnTableDataChanged(EventArgs eventArgs)
	{
		if (this.TableDataChanged != null)
		{
			this.TableDataChanged(this, eventArgs);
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
		if (disposing)
		{
			sandbox = null;
			if (filterDataLoader != null)
			{
				filterDataLoader.Dispose();
			}
			if (filterCollection != null)
			{
				filterCollection.Dispose();
			}
			cacheManager = null;
		}
		disposed = true;
	}
}
