using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Globalization;
using System.Net;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationalDataStorage : IDataStorage, IDisposable
{
	private DataModelingSandbox sandbox;

	private RelationalDataSourceConnection dataSourceConnection;

	private ReadOnlyCollection<IDataTableLight> tables;

	private ReadOnlyCollection<IDataTableLight> views;

	private ReadOnlyCollection<IForeignKey> foreignKeys;

	private static ProviderInfo providerInfoObject;

	private bool disposed;

	public bool IsFilterEnabled => true;

	public IDataSourceConnection DataSourceConnection => dataSourceConnection;

	public ReadOnlyCollection<IDataTableLight> Tables
	{
		get
		{
			if (tables == null || DataSourceConnection.ConnectionStringUpdated)
			{
				tables = dataSourceConnection.Tables;
				if (dataSourceConnection.SourceType == DataSourceType.SqlAzure)
				{
					foreach (IDataTableLight table in tables)
					{
						table.SchemaName = string.Empty;
					}
				}
			}
			return tables;
		}
	}

	public ReadOnlyCollection<IDataTableLight> Views
	{
		get
		{
			if (views == null || DataSourceConnection.ConnectionStringUpdated)
			{
				views = dataSourceConnection.Views;
			}
			return views;
		}
	}

	internal static ProviderInfo ProviderInfoObject
	{
		get
		{
			if (providerInfoObject == null)
			{
				providerInfoObject = new ProviderInfo();
			}
			return providerInfoObject;
		}
	}

	private ReadOnlyCollection<IForeignKey> ForeignKeys
	{
		get
		{
			if (foreignKeys == null || DataSourceConnection.ConnectionStringUpdated)
			{
				foreignKeys = dataSourceConnection.ForeignKeys;
			}
			return foreignKeys;
		}
	}

	public RelationalDataStorage(DataSourceType dataSourceType)
	{
		sandbox = null;
		dataSourceConnection = new RelationalDataSourceConnection(dataSourceType, null);
	}

	public RelationalDataStorage(DataSourceType dataSourceType, DataModelingSandbox sandbox)
	{
		this.sandbox = sandbox;
		dataSourceConnection = new RelationalDataSourceConnection(dataSourceType, sandbox);
	}

	public DataSourceType GetSpecificDataSourceType()
	{
		if (DataSourceConnection.SourceType != DataSourceType.Unspecified)
		{
			return DataSourceConnection.SourceType;
		}
		string connectionString = Convert.ToString(DataSourceConnection.ConnectionString, CultureInfo.InvariantCulture);
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(connectionString);
		if (connectionStringBuilder.ContainsParameter("Provider"))
		{
			string providerName = connectionStringBuilder["Provider"];
			return ProviderInfoObject.TryGetSpecificSourceTypeForUnManagedProvider(providerName, connectionString);
		}
		string dataProvider = DataSourceConnection.DataProvider;
		return ProviderInfoObject.TryGetSpecificSourceTypeForManagedProvider(dataProvider);
	}

	public IDataTable GetModelingDataTable(IDataTableLight dataTableLight)
	{
		RelationalDataTable relationalDataTable = new RelationalDataTable(dataTableLight.TableName, dataTableLight.FriendlyName, dataTableLight.SchemaName, dataTableLight.DataTableType, dataSourceConnection);
		bool isView = dataTableLight.DataTableType == TableType.View;
		DataTable tableSchema = GetTableSchema(relationalDataTable.SchemaName, dataTableLight.TableName, isView);
		relationalDataTable.PrepareModelingDataTable(tableSchema, isObjectSupported: false);
		return relationalDataTable;
	}

	public IDataTable GetModelingDataTable(string query, string friendlyName)
	{
		return GetModelingDataTable(query, friendlyName, importMeasuresAsText: false);
	}

	public IDataTable GetModelingDataTable(string query, string friendlyName, bool importMeasuresAsText)
	{
		DataTable tableSchema = GetTableSchema(query);
		return GetModelingDataTable(query, friendlyName, importMeasuresAsText, tableSchema);
	}

	public IDataTable GetModelingDataTable(string query, string friendlyName, bool importMeasuresAsText, DataTable dataTable)
	{
		RelationalDataTable relationalDataTable = new RelationalDataTable(friendlyName, friendlyName, null, TableType.View, dataSourceConnection);
		relationalDataTable.NamedQuery = query;
		dataTable.TableName = friendlyName;
		bool isObjectSupported = false;
		if (dataSourceConnection.SourceType == DataSourceType.AnalysisServices)
		{
			relationalDataTable.ImportMeasuresAsText = importMeasuresAsText;
			isObjectSupported = true;
		}
		relationalDataTable.PrepareModelingDataTable(dataTable, isObjectSupported);
		if (dataSourceConnection.SourceType == DataSourceType.AnalysisServices)
		{
			relationalDataTable = ManipulateColumnName(relationalDataTable);
		}
		return relationalDataTable;
	}

	public IDataTableLight GetModelingDataTableLight(string tableName, string friendlyName, string schemaName, TableType tableType)
	{
		RelationalDataTableLight relationalDataTableLight = new RelationalDataTableLight();
		relationalDataTableLight.TableName = tableName;
		relationalDataTableLight.SchemaName = schemaName;
		relationalDataTableLight.FriendlyName = friendlyName;
		relationalDataTableLight.DataTableType = tableType;
		return relationalDataTableLight;
	}

	public ITableDataView GetTopRowsFromTable(IDataTableLight dataTableLight, long noOfRows, string queryCommand)
	{
		int noOfRows2 = Convert.ToInt32(noOfRows, CultureInfo.InvariantCulture);
		RelationalTableDataView relationalTableDataView = new RelationalTableDataView(dataTableLight, dataSourceConnection, queryCommand, noOfRows2);
		if (!string.IsNullOrEmpty(queryCommand))
		{
			relationalTableDataView.IsFilterEnabled = false;
		}
		relationalTableDataView.Refresh();
		return relationalTableDataView;
	}

	public void RefreshWithTopRowsFromTable(IDataTableLight dataTableLight, long noOfRows, string queryCommand, ITableDataView tableDataView)
	{
		if (!string.IsNullOrEmpty(queryCommand))
		{
			tableDataView.IsFilterEnabled = false;
		}
		tableDataView.Refresh();
	}

	public ITableDataView GetTableDataView(IDataTableLight dataTableLight, long noOfRows, string queryCommand)
	{
		int noOfRows2 = Convert.ToInt32(noOfRows, CultureInfo.InvariantCulture);
		return new RelationalTableDataView(dataTableLight, dataSourceConnection, queryCommand, noOfRows2);
	}

	public ReadOnlyCollection<IForeignKey> GetForeignKeysAmongTables(ReadOnlyCollection<IDataTable> readOnlyTables)
	{
		if (readOnlyTables == null)
		{
			throw new ArgumentNullException("readOnlyTables");
		}
		Dictionary<string, IDataTable> dictionary = new Dictionary<string, IDataTable>();
		foreach (IDataTable readOnlyTable in readOnlyTables)
		{
			if (readOnlyTable != null)
			{
				dictionary.Add(CreateTableKey(readOnlyTable.SchemaName, readOnlyTable.TableName), readOnlyTable);
			}
		}
		List<IForeignKey> list = new List<IForeignKey>();
		foreach (IForeignKey foreignKey in ForeignKeys)
		{
			if (dictionary.ContainsKey(CreateTableKey(foreignKey.FKTableSchema, foreignKey.FKTableName)) && dictionary.ContainsKey(CreateTableKey(foreignKey.PKTableSchema, foreignKey.PKTableName)))
			{
				IDataModelingColumn dataModelingColumn = dictionary[CreateTableKey(foreignKey.FKTableSchema, foreignKey.FKTableName)][foreignKey.FKColumnName];
				IDataModelingColumn dataModelingColumn2 = dictionary[CreateTableKey(foreignKey.PKTableSchema, foreignKey.PKTableName)][foreignKey.PKColumnName];
				if (dataModelingColumn != null && dataModelingColumn2 != null && dataModelingColumn.IsIncluded && dataModelingColumn.IsColumnSupported && dataModelingColumn2.IsIncluded && dataModelingColumn2.IsColumnSupported)
				{
					list.Add(foreignKey);
				}
			}
		}
		return new ReadOnlyCollection<IForeignKey>(list);
	}

	public ReadOnlyCollection<IDataTable> GetRelatedTables(ReadOnlyCollection<IDataTableLight> readOnlyTables, RelatedTableOption option)
	{
		if (readOnlyTables == null)
		{
			throw new ArgumentNullException("readOnlyTables");
		}
		Dictionary<string, IDataTableLight> dictionary = new Dictionary<string, IDataTableLight>();
		foreach (IDataTableLight readOnlyTable in readOnlyTables)
		{
			if (readOnlyTable != null)
			{
				dictionary.Add(CreateTableKey(readOnlyTable.SchemaName, readOnlyTable.TableName), readOnlyTable);
			}
		}
		Dictionary<string, IDataTableLight> dictionary2 = new Dictionary<string, IDataTableLight>();
		foreach (IDataTableLight table in Tables)
		{
			string key = CreateTableKey(table.SchemaName, table.TableName);
			if (!dictionary2.ContainsKey(key))
			{
				dictionary2.Add(key, table);
			}
		}
		foreach (IDataTableLight view in Views)
		{
			string key2 = CreateTableKey(view.SchemaName, view.TableName);
			if (!dictionary2.ContainsKey(key2))
			{
				dictionary2.Add(key2, view);
			}
		}
		Dictionary<string, IDataTable> dictionary3 = new Dictionary<string, IDataTable>();
		Dictionary<string, IDataTable> dictionary4 = new Dictionary<string, IDataTable>();
		foreach (IForeignKey foreignKey in ForeignKeys)
		{
			if (dataSourceConnection != null && dataSourceConnection.SourceType == DataSourceType.SqlAzure)
			{
				foreignKey.FKTableSchema = string.Empty;
				foreignKey.PKTableSchema = string.Empty;
			}
			string key3 = CreateTableKey(foreignKey.FKTableSchema, foreignKey.FKTableName);
			string key4 = CreateTableKey(foreignKey.PKTableSchema, foreignKey.PKTableName);
			if (dictionary.ContainsKey(key3) && dictionary.ContainsKey(key4))
			{
				continue;
			}
			if (dictionary.ContainsKey(key3))
			{
				IDataTable modelingDataTable = GetModelingDataTable(dictionary[key3]);
				IDataModelingColumn dataModelingColumn = modelingDataTable[foreignKey.FKColumnName];
				if (dataModelingColumn != null && dataModelingColumn.IsIncluded && dataModelingColumn.IsColumnSupported)
				{
					IDataTable modelingDataTable2 = GetModelingDataTable(dictionary2[key4]);
					IDataModelingColumn dataModelingColumn2 = modelingDataTable2[foreignKey.PKColumnName];
					if (dataModelingColumn2 != null && dataModelingColumn2.IsIncluded && dataModelingColumn2.IsColumnSupported && !dictionary4.ContainsKey(key4))
					{
						dictionary4.Add(key4, modelingDataTable2);
					}
				}
			}
			else
			{
				if (!dictionary.ContainsKey(key4))
				{
					continue;
				}
				IDataTable modelingDataTable3 = GetModelingDataTable(dictionary[key4]);
				IDataModelingColumn dataModelingColumn3 = modelingDataTable3[foreignKey.PKColumnName];
				if (dataModelingColumn3 != null && dataModelingColumn3.IsIncluded && dataModelingColumn3.IsColumnSupported)
				{
					IDataTable modelingDataTable4 = GetModelingDataTable(dictionary2[key3]);
					IDataModelingColumn dataModelingColumn4 = modelingDataTable4[foreignKey.FKColumnName];
					if (dataModelingColumn4 != null && dataModelingColumn4.IsIncluded && dataModelingColumn4.IsColumnSupported && !dictionary3.ContainsKey(key3))
					{
						dictionary3.Add(key3, modelingDataTable4);
					}
				}
			}
		}
		List<IDataTable> list = new List<IDataTable>();
		switch (option)
		{
		case RelatedTableOption.IncomingOnly:
			list.AddRange(dictionary3.Values);
			break;
		case RelatedTableOption.OutgoingOnly:
			list.AddRange(dictionary4.Values);
			break;
		default:
			foreach (string key5 in dictionary3.Keys)
			{
				if (!dictionary4.ContainsKey(key5))
				{
					dictionary4.Add(key5, dictionary3[key5]);
				}
			}
			list.AddRange(dictionary4.Values);
			break;
		}
		return new ReadOnlyCollection<IDataTable>(list);
	}

	public DataTable GetTableSchema(string schemaName, string tableName, bool isView)
	{
		try
		{
			if (!dataSourceConnection.IsDataFeedConnection && dataSourceConnection.SourceType != DataSourceType.Sybase && dataSourceConnection.SourceType != DataSourceType.Text)
			{
				lock (dataSourceConnection)
				{
					return dataSourceConnection.GetTableSchemaInfo(schemaName, tableName, isView);
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			using DbCommand dbCommand = dataSourceConnection.CreateCommand();
			SqlQueryGenerator sqlQueryGenerator = new SqlQueryGenerator(dataSourceConnection.Cartridge, dataSourceConnection.IsDataFeedConnection);
			string selectClause = sqlQueryGenerator.SelectAllQuery(schemaName, tableName, 1);
			dbCommand.CommandText = sqlQueryGenerator.HandleTopRows(selectClause, dataSourceConnection);
			DataTable dataTable = null;
			lock (dataSourceConnection)
			{
				sandbox.CurrentCancellable = new DbCommandCancellable(dbCommand);
				try
				{
					using IDataReader dataReader = dbCommand.ExecuteReader(CommandBehavior.SchemaOnly | CommandBehavior.KeyInfo);
					dataTable = new DataTable(tableName);
					dataTable.Locale = CultureInfo.InvariantCulture;
					dataTable.Load(dataReader);
					dataReader?.Close();
				}
				finally
				{
					sandbox.CurrentCancellable = null;
				}
			}
			return dataTable;
		}
		catch (OleDbException ex2)
		{
			throw new StorageException(ex2.Message, ex2);
		}
		catch (OdbcException ex3)
		{
			throw new StorageException(ex3.Message, ex3);
		}
		catch (WebException ex4)
		{
			if (!dataSourceConnection.IsDataFeedConnection)
			{
				throw new StorageException(ex4.Message, ex4);
			}
			if (ex4.Status == WebExceptionStatus.ProtocolError)
			{
				throw new StorageException(tableName + ": " + ex4.Message, ex4);
			}
			throw new StorageException(StorageSR.DataFeedCollectionNotExist(tableName), ex4);
		}
		catch (Exception ex5)
		{
			throw new StorageException(ex5.Message, ex5);
		}
	}

	private DataTable GetTableSchema(string query)
	{
		try
		{
			using DbCommand dbCommand = dataSourceConnection.CreateCommand();
			dbCommand.CommandText = query;
			dbCommand.CommandTimeout = 0;
			DataTable dataTable = null;
			lock (dataSourceConnection)
			{
				lock (dataSourceConnection)
				{
					using IDataReader dataReader = StorageUtility.GetDbDataReader(dbCommand, sandbox);
					dataTable = new DataTable();
					dataTable.Locale = CultureInfo.InvariantCulture;
					dataTable.Load(dataReader);
					dataReader?.Close();
				}
			}
			return dataTable;
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	public static string CreateTableKey(string schemaName, string tableName)
	{
		if (!string.IsNullOrEmpty(schemaName))
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", schemaName, tableName);
		}
		return tableName;
	}

	private RelationalDataTable ManipulateColumnName(RelationalDataTable dataTable)
	{
		if (dataTable == null || dataTable.Columns.Count == 0)
		{
			return dataTable;
		}
		List<IDataModelingColumn> list = new List<IDataModelingColumn>();
		for (int num = dataTable.Columns.Count - 1; num >= 0; num--)
		{
			IDataModelingColumn dataModelingColumn = dataTable.Columns[num];
			if (dataModelingColumn.Name.EndsWith(".[PARENT_UNIQUE_NAME]", StringComparison.OrdinalIgnoreCase) || dataModelingColumn.Name.EndsWith(".[LEVEL_NUMBER]", StringComparison.OrdinalIgnoreCase))
			{
				list.Add(dataModelingColumn);
			}
			else if (dataModelingColumn.Name.EndsWith(".[MEMBER_UNIQUE_NAME]", StringComparison.OrdinalIgnoreCase))
			{
				dataTable.RemoveColumn(dataModelingColumn);
			}
			else
			{
				if (dataModelingColumn.FriendlyName.EndsWith(".[MEMBER_CAPTION]", StringComparison.OrdinalIgnoreCase))
				{
					dataModelingColumn.FriendlyName = dataModelingColumn.FriendlyName.Replace(".[MEMBER_CAPTION]", "");
				}
				dataModelingColumn.FriendlyName = dataModelingColumn.FriendlyName.Replace("].[", "");
				dataModelingColumn.FriendlyName = dataModelingColumn.FriendlyName.Replace("[", "");
				dataModelingColumn.FriendlyName = dataModelingColumn.FriendlyName.Replace("]", "");
			}
		}
		foreach (IDataModelingColumn item in list)
		{
			dataTable.RemoveColumn(item);
		}
		return dataTable;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				dataSourceConnection.Dispose();
			}
			disposed = true;
		}
	}
}
