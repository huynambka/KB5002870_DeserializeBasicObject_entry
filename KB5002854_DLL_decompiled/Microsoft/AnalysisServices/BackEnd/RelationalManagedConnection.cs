using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Xml;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.Common;
using Microsoft.Data.DataFeedClient;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal class RelationalManagedConnection : IDatabaseConnection
{
	private const string DATABASE_COLLECTION_NAME = "DatabaseCollectionName";

	private const string DATABASE_RESTRICTION_NAME = "DatabaseRestrictionName";

	private const string DATABASE_RESTRICTION_COLUMN_NAME = "DatabaseRestrictionColumnName";

	private const string DATABASE_RESTRICTION_COLUMN_VALUE = "DatabaseRestrictionColumnValue";

	private const string TABLE_COLLECTION_NAME = "TableCollectionName";

	private const string TABLE_RESTRICTION_SCHEMA_NAME = "TableRestrictionSchemaName";

	private const string TABLE_RESTRICTION_TABLE_NAME = "TableRestrictionTableName";

	private const string TABLE_RESTRICTION_COLUMN_NAME = "TableRestrictionColumnName";

	private const string TABLE_RESTRICTION_COLUMN_VALUE = "TableRestrictionColumnValue";

	private const string VIEW_COLLECTION_NAME = "ViewCollectionName";

	private const string VIEW_RESTRICTION_SCHEMA_NAME = "ViewRestrictionSchemaName";

	private const string VIEW_RESTRICTION_VIEW_NAME = "ViewRestrictionViewName";

	private const string VIEW_RESTRICTION_COLUMN_NAME = "ViewRestrictionColumnName";

	private const string VIEW_RESTRICTION_COLUMN_VALUE = "ViewRestrictionColumnValue";

	private const string RESERVED_WORD = "ReservedWord";

	private const string RESERVED_WORD_TOP = "TOP";

	private const string RESERVED_WORD_ROWNUM = "ROWNUM";

	private const string FOREIGN_KEY_COLLECTION_NAME = "ForeignKeyCollectionName";

	private const string FOREIGN_KEY_SQL = "ForeignKeyQuery";

	private const string FOREIGN_KEY_SCHEMA_NAME = "ForeignKeySchemaName";

	private const string FOREIGN_KEY_TABLE_NAME = "ForeignKeyTableName";

	private const string FOREIGN_KEY_COLUMN1_NAME = "ForeignKeyColumn1Name";

	private const string PRIMARY_KEY_SQL = "PrimaryKeyQuery";

	private const string PRIMARY_KEY_SCHEMA_NAME = "PrimaryKeySchemaName";

	private const string PRIMARY_KEY_TABLE_NAME = "PrimaryKeyTableName";

	private const string PRIMARY_KEY_COLUMN1_NAME = "PrimaryKeyColumn1Name";

	private const string PRIMARY_KEY_COLLECTION_NAME = "PrimaryKeyCollectionName";

	private const string PRIMARY_KEY_COLLECTION_SCHEMA_NAME = "PrimaryKeyCollectionSchemaName";

	private const string PRIMARY_KEY_COLLECTION_TABLE_NAME = "PrimaryKeyCollectionTableName";

	private const string PRIMARY_KEY_COLLECTION_COLUMN_NAME = "PrimaryKeyCollectionColumnName";

	private const string COLUMN_NAME = "COLUMN_NAME";

	private const string DATA_TYPE = "DATA_TYPE";

	private const string CHARACTER_MAX_LEN = "CHARACTER_MAXIMUM_LENGTH";

	private const string COLUMN_ORDINAL = "ORDINAL_POSITION";

	private const string ODATA_V1_DEFAULT_TABLE_NAME = "Data Feed Content";

	private DbConnection connectionObject;

	private SqlSecureString connectionString;

	private string dataProvider;

	private XmlNode dbMetaCollectionInfo;

	private bool? isTopClauseSupported;

	private bool? isRowNumSupported;

	private DataTable primaryKeyDataTable;

	private DataTable foreignKeyDataTable;

	private bool isODataV1CompatibilityMode;

	private DataModelingSandbox sandbox;

	public DbConnection DbConnection => connectionObject;

	public bool IsODataV1CompatibilityMode
	{
		get
		{
			return isODataV1CompatibilityMode;
		}
		set
		{
			isODataV1CompatibilityMode = value;
		}
	}

	public ReadOnlyCollection<IDataTableLight> Tables
	{
		get
		{
			List<IDataTableLight> list = new List<IDataTableLight>();
			try
			{
				string childElementValue = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "TableCollectionName");
				if (string.IsNullOrEmpty(childElementValue))
				{
					return new ReadOnlyCollection<IDataTableLight>(list);
				}
				DataTable schema = connectionObject.GetSchema(childElementValue);
				string childElementValue2 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "TableRestrictionTableName");
				string childElementValue3 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "TableRestrictionSchemaName");
				string childElementValue4 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "TableRestrictionColumnName");
				string childElementValue5 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "TableRestrictionColumnValue");
				schema = StorageUtility.SortDataTable(schema, childElementValue3, childElementValue2);
				foreach (DataRow row in schema.Rows)
				{
					if (string.IsNullOrEmpty(childElementValue4) || string.IsNullOrEmpty(childElementValue5) || !IsColumnRestrictionFound(row, childElementValue4, childElementValue5))
					{
						RelationalDataTableLight relationalDataTableLight = new RelationalDataTableLight();
						relationalDataTableLight.SchemaName = string.Empty;
						if (!string.IsNullOrEmpty(childElementValue3))
						{
							relationalDataTableLight.SchemaName = GetRowValue(row, childElementValue3);
						}
						relationalDataTableLight.TableName = GetRowValue(row, childElementValue2);
						if (IsODataV1CompatibilityMode && IsODataProviderUsed() && ContainsBaseUrl() && schema.Rows.Count == 1)
						{
							relationalDataTableLight.TableName = "Data Feed Content";
						}
						relationalDataTableLight.DataTableType = TableType.Table;
						list.Add(relationalDataTableLight);
					}
				}
			}
			catch (Exception)
			{
			}
			return new ReadOnlyCollection<IDataTableLight>(list);
		}
	}

	public ReadOnlyCollection<IDataTableLight> Views
	{
		get
		{
			List<IDataTableLight> list = new List<IDataTableLight>();
			try
			{
				string childElementValue = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "ViewCollectionName");
				if (string.IsNullOrEmpty(childElementValue))
				{
					return new ReadOnlyCollection<IDataTableLight>(list);
				}
				DataTable schema = connectionObject.GetSchema(childElementValue);
				string childElementValue2 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "ViewRestrictionViewName");
				string childElementValue3 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "ViewRestrictionSchemaName");
				string childElementValue4 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "ViewRestrictionColumnName");
				string childElementValue5 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "ViewRestrictionColumnValue");
				schema = StorageUtility.SortDataTable(schema, childElementValue3, childElementValue2);
				foreach (DataRow row in schema.Rows)
				{
					if (string.IsNullOrEmpty(childElementValue4) || string.IsNullOrEmpty(childElementValue5) || !IsColumnRestrictionFound(row, childElementValue4, childElementValue5))
					{
						RelationalDataTableLight relationalDataTableLight = new RelationalDataTableLight();
						relationalDataTableLight.SchemaName = string.Empty;
						if (!string.IsNullOrEmpty(childElementValue3))
						{
							relationalDataTableLight.SchemaName = GetRowValue(row, childElementValue3);
						}
						relationalDataTableLight.TableName = GetRowValue(row, childElementValue2);
						if (IsODataV1CompatibilityMode && IsODataProviderUsed() && ContainsBaseUrl() && schema.Rows.Count == 1)
						{
							relationalDataTableLight.TableName = "Data Feed Content";
						}
						relationalDataTableLight.DataTableType = TableType.View;
						list.Add(relationalDataTableLight);
					}
				}
			}
			catch (Exception)
			{
			}
			return new ReadOnlyCollection<IDataTableLight>(list);
		}
	}

	public ReadOnlyCollection<IForeignKey> ForeignKeys
	{
		get
		{
			try
			{
				Dictionary<string, IForeignKey> dictionary = new Dictionary<string, IForeignKey>();
				if (foreignKeyDataTable == null)
				{
					string childElementValue = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "ForeignKeyCollectionName");
					if (!string.IsNullOrEmpty(childElementValue))
					{
						foreignKeyDataTable = GetDataTableFromCollection(childElementValue);
					}
					if (foreignKeyDataTable == null)
					{
						string childElementValue2 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "ForeignKeyQuery");
						if (!string.IsNullOrEmpty(childElementValue2))
						{
							foreignKeyDataTable = GetDataTableFromSQL(childElementValue2);
						}
					}
				}
				if (foreignKeyDataTable != null)
				{
					string childElementValue3 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "ForeignKeySchemaName");
					string childElementValue4 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "ForeignKeyTableName");
					string childElementValue5 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "ForeignKeyColumn1Name");
					string childElementValue6 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "PrimaryKeySchemaName");
					string childElementValue7 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "PrimaryKeyTableName");
					string childElementValue8 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "PrimaryKeyColumn1Name");
					for (int i = 0; i < foreignKeyDataTable.Rows.Count; i++)
					{
						AddUniqueForeignKey(dictionary, foreignKeyDataTable.Rows[i], childElementValue3, childElementValue4, childElementValue5, childElementValue6, childElementValue7, childElementValue8);
					}
				}
				return new ReadOnlyCollection<IForeignKey>(new List<IForeignKey>(dictionary.Values));
			}
			catch (Exception)
			{
				return new ReadOnlyCollection<IForeignKey>(new List<IForeignKey>());
			}
		}
	}

	public ReadOnlyCollection<string> Databases
	{
		get
		{
			List<string> list = new List<string>();
			string childElementValue = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "DatabaseCollectionName");
			if (string.IsNullOrEmpty(childElementValue))
			{
				return new ReadOnlyCollection<string>(list);
			}
			DataTable schema = connectionObject.GetSchema(childElementValue);
			string childElementValue2 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "DatabaseRestrictionName");
			string childElementValue3 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "DatabaseRestrictionColumnName");
			string childElementValue4 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "DatabaseRestrictionColumnValue");
			foreach (DataRow row in schema.Rows)
			{
				if (string.IsNullOrEmpty(childElementValue3) || string.IsNullOrEmpty(childElementValue4) || !IsColumnRestrictionFound(row, childElementValue3, childElementValue4))
				{
					list.Add(GetRowValue(row, childElementValue2));
				}
			}
			return new ReadOnlyCollection<string>(list);
		}
	}

	public bool IsTopClauseSupported
	{
		get
		{
			if (!isTopClauseSupported.HasValue)
			{
				isTopClauseSupported = IsReservedWordFound("TOP");
			}
			return Convert.ToBoolean(isTopClauseSupported, CultureInfo.InvariantCulture);
		}
	}

	public bool IsRowNumSupported
	{
		get
		{
			if (!isRowNumSupported.HasValue)
			{
				isRowNumSupported = IsReservedWordFound("ROWNUM");
			}
			return Convert.ToBoolean(isRowNumSupported, CultureInfo.InvariantCulture);
		}
	}

	internal RelationalManagedConnection(SqlSecureString connectionStringInput, string dataProviderInput, DataModelingSandbox sandbox)
	{
		this.sandbox = sandbox;
		connectionString = connectionStringInput;
		dataProvider = dataProviderInput.Trim();
		DbProviderFactory dbProviderFactory = null;
		connectionObject = ((!IsODataProviderUsed()) ? DbProviderFactories.GetFactory(dataProvider) : ((DbProviderFactory)(object)DataFeedProviderFactory.Instance)).CreateConnection();
		SetUserAgent();
		SetConnectionString();
		primaryKeyDataTable = null;
		foreignKeyDataTable = null;
		dbMetaCollectionInfo = StorageUtility.GetRestrictionInfo(dataProvider);
	}

	private bool IsODataProviderUsed()
	{
		return string.Compare(dataProvider, "Microsoft.Data.DataFeedClient", StringComparison.OrdinalIgnoreCase) == 0;
	}

	private bool ContainsBaseUrl()
	{
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(((object)connectionString).ToString());
		return connectionStringBuilder.ContainsParameter("Base Url");
	}

	private bool IsColumnRestrictionFound(DataRow dataRow, string tableRestrictionColumnName, string tableRestrictionColumnValue)
	{
		string rowValue = GetRowValue(dataRow, tableRestrictionColumnName);
		string[] array = tableRestrictionColumnValue.Split(',');
		string[] array2 = array;
		foreach (string b in array2)
		{
			if (string.Equals(rowValue, b, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private string GetRowValue(DataRow dataRow, string columnName)
	{
		if (dataRow.Table.Columns.Contains(columnName))
		{
			return Convert.ToString(dataRow[columnName], CultureInfo.InvariantCulture);
		}
		return string.Empty;
	}

	private bool IsReservedWordFound(string reservedWord)
	{
		try
		{
			DataTable schema = connectionObject.GetSchema(DbMetaDataCollectionNames.ReservedWords);
			foreach (DataRow row in schema.Rows)
			{
				if (string.Equals(GetRowValue(row, "ReservedWord"), reservedWord, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}
		catch
		{
		}
		return false;
	}

	private DataTable GetColumnInformation(string schemaName, string tableName)
	{
		try
		{
			string[] restrictionValues = new string[4] { null, schemaName, tableName, null };
			return connectionObject.GetSchema("Columns", restrictionValues);
		}
		catch (Exception)
		{
			throw;
		}
	}

	private Dictionary<string, bool> GetPKInfo(string schemaName, string tableName)
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		try
		{
			string childElementValue = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "PrimaryKeyCollectionName");
			if (!string.IsNullOrEmpty(childElementValue))
			{
				primaryKeyDataTable = GetDataTableFromCollection(childElementValue);
			}
			else
			{
				string childElementValue2 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "PrimaryKeyQuery");
				primaryKeyDataTable = GetDataTableFromSQL(childElementValue2);
			}
			tableName = tableName.Replace("'", "''");
			if (!string.IsNullOrEmpty(schemaName))
			{
				schemaName = schemaName.Replace("'", "''");
			}
			if (primaryKeyDataTable != null && primaryKeyDataTable.Rows.Count > 0)
			{
				DataView dataView = new DataView(primaryKeyDataTable);
				string childElementValue3 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "PrimaryKeyCollectionSchemaName");
				string childElementValue4 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "PrimaryKeyCollectionTableName");
				string childElementValue5 = StorageUtility.GetChildElementValue(dbMetaCollectionInfo, "PrimaryKeyCollectionColumnName");
				if (!string.IsNullOrEmpty(schemaName))
				{
					dataView.RowFilter = string.Format(CultureInfo.InvariantCulture, "{0}='{1}' AND {2}='{3}'", childElementValue4, tableName, childElementValue3, schemaName);
				}
				else
				{
					dataView.RowFilter = string.Format(CultureInfo.InvariantCulture, "{0}='{1}'", childElementValue4, tableName);
				}
				if (dataView.Table.Rows.Count > 0)
				{
					foreach (DataRow row in dataView.Table.Rows)
					{
						string key = Convert.ToString(row[childElementValue5], CultureInfo.InvariantCulture);
						dictionary[key] = true;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	private DataTable GetDataTableFromSQL(string sqlQuery)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DbCommand dbCommand = connectionObject.CreateCommand();
		dbCommand.CommandText = sqlQuery;
		try
		{
			if (sandbox != null)
			{
				sandbox.CurrentCancellable = new DbCommandCancellable(dbCommand);
			}
			try
			{
				using IDataReader reader = dbCommand.ExecuteReader();
				dataTable.Load(reader);
			}
			finally
			{
				if (sandbox != null)
				{
					sandbox.CurrentCancellable = null;
				}
			}
			return dataTable;
		}
		catch
		{
			return null;
		}
	}

	private DataTable GetDataTableFromCollection(string collectionName)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		try
		{
			return connectionObject.GetSchema(collectionName);
		}
		catch
		{
			return null;
		}
	}

	private static void AddUniqueForeignKey(Dictionary<string, IForeignKey> originalDict, DataRow dataRow, string fkSchemaColumnName, string fkTableColumnName, string fkColumnColumnName, string pkSchemaColumnName, string pkTableColumnName, string pkColumnColumnName)
	{
		string fkTableSchema = Convert.ToString(dataRow[fkSchemaColumnName], CultureInfo.InvariantCulture);
		string fkTableName = Convert.ToString(dataRow[fkTableColumnName], CultureInfo.InvariantCulture);
		string fkColumnName = Convert.ToString(dataRow[fkColumnColumnName], CultureInfo.InvariantCulture);
		string pkTableSchema = Convert.ToString(dataRow[pkSchemaColumnName], CultureInfo.InvariantCulture);
		string pkTableName = Convert.ToString(dataRow[pkTableColumnName], CultureInfo.InvariantCulture);
		string pkColumnName = Convert.ToString(dataRow[pkColumnColumnName], CultureInfo.InvariantCulture);
		StorageUtility.AddForeignKey(originalDict, fkTableSchema, fkTableName, fkColumnName, pkTableSchema, pkTableName, pkColumnName);
	}

	private void SetUserAgent()
	{
		if (string.Equals(dataProvider, "Microsoft.Data.DataFeedClient", StringComparison.OrdinalIgnoreCase))
		{
			DbConnection dbConnection = connectionObject;
			DataFeedConnection val = (DataFeedConnection)(object)((dbConnection is DataFeedConnection) ? dbConnection : null);
			if (val != null)
			{
				val.UserAgent = DataMarketConnectionInfo.GetConnectionInfo().OAuthClientId;
			}
		}
	}

	private void SetConnectionString()
	{
		if (string.Equals(dataProvider, "Microsoft.Data.DataFeedClient", StringComparison.OrdinalIgnoreCase))
		{
			connectionObject.ConnectionString = StorageUtility.RebuildConnectionString(connectionString);
		}
		else
		{
			connectionObject.ConnectionString = Convert.ToString(connectionString, CultureInfo.InvariantCulture);
		}
	}

	public DataTable GetTableSchemaInfo(string schemaName, string tableName, bool isView)
	{
		try
		{
			if (string.IsNullOrEmpty(schemaName))
			{
				schemaName = null;
			}
			DataTable columnInformation = GetColumnInformation(schemaName, tableName);
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			if (!isView)
			{
				dictionary = GetPKInfo(schemaName, tableName);
			}
			DataTable dataTable = new DataTable(tableName);
			dataTable.Locale = CultureInfo.InvariantCulture;
			List<DataColumn> list = new List<DataColumn>();
			columnInformation = StorageUtility.SortDataTable(columnInformation, "ORDINAL_POSITION");
			foreach (DataRow row in columnInformation.Rows)
			{
				string text = Convert.ToString(row["COLUMN_NAME"], CultureInfo.InvariantCulture);
				string text2 = Convert.ToString(row["DATA_TYPE"], CultureInfo.InvariantCulture);
				Type typeFromMapping = StorageUtility.GetTypeFromMapping(dbMetaCollectionInfo, text2);
				DataColumn dataColumn = new DataColumn(text, typeFromMapping);
				dataColumn.ExtendedProperties.Add("SourceColumnType", text2);
				if (typeFromMapping == typeof(string))
				{
					string s = Convert.ToString(row["CHARACTER_MAXIMUM_LENGTH"], CultureInfo.InvariantCulture);
					if (long.TryParse(s, out var result) && result < 32766 && result > 0)
					{
						dataColumn.MaxLength = Convert.ToInt32(result, CultureInfo.InvariantCulture);
					}
				}
				if (!isView && dictionary.ContainsKey(text))
				{
					list.Add(dataColumn);
				}
				dataTable.Columns.Add(dataColumn);
			}
			if (!isView && list.Count >= 1)
			{
				dataTable.PrimaryKey = list.ToArray();
			}
			return dataTable;
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}
}
