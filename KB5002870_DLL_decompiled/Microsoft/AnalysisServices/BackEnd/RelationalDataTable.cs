using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Xml;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationalDataTable : IDataTable
{
	private string tableName;

	private string friendlyName;

	private string schemaName;

	private TableType dataTableType;

	private List<IDataModelingColumn> columns;

	private ReadOnlyCollection<IDataModelingColumn> readOnlyColumns;

	private ColumnFilterCollection filterCollection;

	private bool importMeasuresAsText;

	private IDataSourceConnection dataSourceConnection;

	private string namedQuery;

	private string tableWidgetSerialization;

	private bool isQueryEditorUsed;

	private string queryEditorSerialization;

	public string TableName => tableName;

	public string FriendlyName
	{
		get
		{
			return friendlyName;
		}
		set
		{
			friendlyName = value;
		}
	}

	public string SchemaName => schemaName;

	public TableType DataTableType
	{
		get
		{
			return dataTableType;
		}
		set
		{
			dataTableType = value;
		}
	}

	public ReadOnlyCollection<IDataModelingColumn> Columns
	{
		get
		{
			if (readOnlyColumns == null)
			{
				readOnlyColumns = new ReadOnlyCollection<IDataModelingColumn>(columns);
			}
			return readOnlyColumns;
		}
	}

	public ColumnFilterCollection ColumnFilters => filterCollection;

	public bool IsFilterEnabled
	{
		get
		{
			if (ColumnFilters != null && ColumnFilters.Count != 0)
			{
				return true;
			}
			if (!string.IsNullOrEmpty(namedQuery))
			{
				return true;
			}
			return false;
		}
	}

	public bool ImportMeasuresAsText
	{
		get
		{
			return importMeasuresAsText;
		}
		set
		{
			importMeasuresAsText = value;
		}
	}

	public string NamedQuery
	{
		get
		{
			return namedQuery;
		}
		set
		{
			namedQuery = value;
		}
	}

	public string SqlQuery => GetCommandText();

	public DataTable ModelingDataTable => GetDataTable();

	public string WhereClause => GetWhereClause();

	public IDataModelingColumn this[string columnName]
	{
		get
		{
			foreach (IDataModelingColumn column in Columns)
			{
				if (string.Compare(columnName, column.Name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return column;
				}
			}
			return null;
		}
	}

	public string TableWidgetSerialization
	{
		get
		{
			return tableWidgetSerialization;
		}
		set
		{
			tableWidgetSerialization = value;
		}
	}

	public bool IsQueryEditorUsed
	{
		get
		{
			return isQueryEditorUsed;
		}
		set
		{
			isQueryEditorUsed = value;
		}
	}

	public string QueryEditorSerialization
	{
		get
		{
			return queryEditorSerialization;
		}
		set
		{
			queryEditorSerialization = value;
		}
	}

	public RelationalDataTable(string tableNameInput, string friendlyNameInput, string schemaNameInput, TableType dataTableTypeInput, IDataSourceConnection dataSourceConnectionInput)
	{
		tableName = tableNameInput;
		friendlyName = friendlyNameInput;
		schemaName = schemaNameInput;
		dataTableType = dataTableTypeInput;
		columns = new List<IDataModelingColumn>();
		dataSourceConnection = dataSourceConnectionInput;
	}

	public void AddColumn(IDataModelingColumn column)
	{
		columns.Add(column);
		readOnlyColumns = null;
	}

	public bool ContainsColumn(string columnName)
	{
		foreach (IDataModelingColumn column in Columns)
		{
			if (string.Compare(columnName, column.Name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public void PrepareModelingDataTable(DataTable dataTable, bool isObjectSupported)
	{
		try
		{
			IDictionary<string, OleDbType> dictionary = null;
			bool isPowerQueryConnection = StorageUtility.IsPowerQueryConnection(dataSourceConnection.ConnectionString);
			DataColumn[] primaryKey = dataTable.PrimaryKey;
			for (int i = 0; i < dataTable.Columns.Count; i++)
			{
				DataColumn dataColumn = dataTable.Columns[i];
				RelationalDataColumn relationalDataColumn = new RelationalDataColumn();
				relationalDataColumn.Name = dataColumn.ColumnName;
				relationalDataColumn.DataType = StorageUtility.GetOleDbType(dataColumn.DataType);
				relationalDataColumn.IsIncluded = true;
				relationalDataColumn.MaxLength = dataColumn.MaxLength;
				relationalDataColumn.FriendlyName = relationalDataColumn.Name;
				relationalDataColumn.IsPrimaryKey = IsPrimaryKeyColumn(dataColumn, primaryKey);
				relationalDataColumn.SourceDataType = (dataColumn.ExtendedProperties.ContainsKey("SourceColumnType") ? dataColumn.ExtendedProperties["SourceColumnType"].ToString() : relationalDataColumn.DataType.ToString());
				if (isObjectSupported && typeof(object) == dataColumn.DataType)
				{
					relationalDataColumn.IsColumnSupported = true;
					if (dataSourceConnection.SourceType == DataSourceType.AnalysisServices && !importMeasuresAsText && dictionary == null)
					{
						dictionary = DiscoverMeasureDataType(NamedQuery, ((object)dataSourceConnection.ConnectionString).ToString());
					}
					if (dictionary != null && dictionary.ContainsKey(relationalDataColumn.Name))
					{
						OleDbType dataType = dictionary[relationalDataColumn.Name];
						Type type = StorageUtility.ConvertColumnType(dataType);
						if (type != null && StorageUtility.IsDataTypeSupported(type))
						{
							relationalDataColumn.DataType = dataType;
						}
						else
						{
							relationalDataColumn.DataType = OleDbType.VarChar;
						}
					}
					else
					{
						relationalDataColumn.DataType = OleDbType.VarChar;
					}
				}
				else
				{
					relationalDataColumn.IsColumnSupported = StorageUtility.IsDataTypeSupported(dataColumn.DataType, isPowerQueryConnection);
				}
				AddColumn(relationalDataColumn);
			}
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	public void RemoveColumn(IDataModelingColumn column)
	{
		columns.Remove(column);
	}

	public void SetColumnFilters(ColumnFilterCollection columnFilters)
	{
		if (filterCollection == null)
		{
			filterCollection = new ColumnFilterCollection(columnFilters);
			return;
		}
		filterCollection.Clear();
		filterCollection.AddRange(columnFilters);
	}

	public void ClearColumnFilters()
	{
		if (filterCollection != null)
		{
			filterCollection.Clear();
		}
	}

	private string GetCommandText()
	{
		SqlQueryGenerator sqlQueryGenerator = new SqlQueryGenerator(dataSourceConnection.Cartridge, dataSourceConnection.IsDataFeedConnection);
		if (dataSourceConnection.IsDataFeedConnection)
		{
			return sqlQueryGenerator.SelectAllQuery(schemaName, tableName);
		}
		string empty = string.Empty;
		empty = ((!IsAllColumnsSelected()) ? sqlQueryGenerator.SelectQuery(schemaName, tableName, GetColumnList()) : sqlQueryGenerator.SelectAllQuery(schemaName, tableName));
		string whereClause = GetWhereClause();
		if (!string.IsNullOrEmpty(whereClause))
		{
			empty = empty + " WHERE " + whereClause;
		}
		return empty.Replace(Environment.NewLine, " ");
	}

	private bool IsAllColumnsSelected()
	{
		foreach (RelationalDataColumn column in columns)
		{
			if (!column.IsIncluded)
			{
				return false;
			}
		}
		return true;
	}

	private ReadOnlyCollection<string> GetColumnList()
	{
		List<string> list = new List<string>();
		foreach (RelationalDataColumn column in columns)
		{
			if (column.IsIncluded)
			{
				list.Add(column.Name);
			}
		}
		return new ReadOnlyCollection<string>(list);
	}

	private string GetWhereClause()
	{
		string text = string.Empty;
		if (filterCollection != null && filterCollection.Count != 0)
		{
			foreach (ColumnFilter item in filterCollection)
			{
				text = text + item.FilterExpression.GetRDMSSQLClause(item.Column, dataSourceConnection.Cartridge) + " AND ";
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Substring(0, text.Length - 4);
			}
		}
		return text;
	}

	private static bool IsPrimaryKeyColumn(DataColumn dataColumn, DataColumn[] dataColumns)
	{
		if (dataColumns == null || dataColumns.Length == 0)
		{
			return false;
		}
		foreach (DataColumn dataColumn2 in dataColumns)
		{
			if (dataColumn2 == dataColumn)
			{
				return true;
			}
		}
		return false;
	}

	private DataTable GetDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.TableName = tableName;
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.ExtendedProperties.Add("FriendlyName", friendlyName);
		List<DataColumn> list = new List<DataColumn>();
		bool flag = true;
		if (dataTableType == TableType.View)
		{
			flag = false;
		}
		foreach (RelationalDataColumn column in columns)
		{
			if (column.IsIncluded && column.IsColumnSupported)
			{
				if (!dataTable.Columns.Contains(column.Name))
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.ColumnName = column.Name;
					dataColumn.DataType = StorageUtility.ConvertColumnType(column.DataType);
					if (column.IsPrimaryKey && flag)
					{
						list.Add(dataColumn);
					}
					dataColumn.Unique = column.IsUnique;
					dataColumn.Caption = column.FriendlyName;
					dataTable.Columns.Add(dataColumn);
				}
			}
			else if (column.IsPrimaryKey)
			{
				flag = false;
				list.Clear();
			}
		}
		if (list.Count > 0 && flag)
		{
			dataTable.PrimaryKey = list.ToArray();
		}
		return dataTable;
	}

	private static IDictionary<string, OleDbType> DiscoverMeasureDataType(string mdxQuery, string connectionString)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		DataSet dataSet = null;
		Dictionary<string, OleDbType> dictionary = null;
		try
		{
			AdomdConnection val = new AdomdConnection(connectionString);
			try
			{
				val.Open();
				string text = RetrieveCubeNameFromMDXQuery(mdxQuery, val);
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				AdomdRestrictionCollection val2 = new AdomdRestrictionCollection();
				val2.Add("CUBE_NAME", (object)text);
				dataSet = val.GetSchemaDataSet("MDSCHEMA_MEASURES", val2);
				if (dataSet.Tables.Count != 1)
				{
					return null;
				}
				DataTable dataTable = dataSet.Tables[0];
				if (dataTable.Rows.Count < 1)
				{
					return null;
				}
				dictionary = new Dictionary<string, OleDbType>(dataTable.Rows.Count);
				foreach (DataRow row in dataTable.Rows)
				{
					string key = Convert.ToString(row["MEASURE_UNIQUE_NAME"], CultureInfo.InvariantCulture);
					OleDbType oleDbType = (OleDbType)(ushort)row["DATA_TYPE"];
					if (oleDbType == OleDbType.Variant && !(row["DEFAULT_FORMAT_STRING"] is DBNull))
					{
						if (string.Equals((string)row["DEFAULT_FORMAT_STRING"], "Currency", StringComparison.OrdinalIgnoreCase))
						{
							oleDbType = OleDbType.Currency;
						}
						else if (string.Equals((string)row["DEFAULT_FORMAT_STRING"], "Percent", StringComparison.OrdinalIgnoreCase))
						{
							oleDbType = OleDbType.Decimal;
						}
					}
					dictionary.Add(key, oleDbType);
				}
				return dictionary;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		finally
		{
			if (dataSet != null)
			{
				dataSet.Dispose();
				dataSet = null;
			}
		}
	}

	private static string RetrieveCubeNameFromMDXQuery(string mdxQuery, AdomdConnection connection)
	{
		AdomdCommand val = connection.CreateCommand();
		try
		{
			val.CommandText = mdxQuery;
			val.Parameters.Add("Content", (object)"Metadata");
			using XmlReader xmlReader = val.ExecuteXmlReader();
			if (xmlReader.ReadToDescendant("Cube"))
			{
				return xmlReader.ReadElementString();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return string.Empty;
	}
}
