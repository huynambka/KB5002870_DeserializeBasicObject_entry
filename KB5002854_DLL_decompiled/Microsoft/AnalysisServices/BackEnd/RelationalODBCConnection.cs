using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Globalization;
using System.Xml;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal class RelationalODBCConnection : IDatabaseConnection, IDisposable
{
	private enum TablesPos
	{
		TABLE_SCHEM,
		TABLE_NAME,
		TABLE_CAT,
		TABLE_TYPE
	}

	private const string EXTENDED_PROPERTIES = "Extended Properties";

	private const string RESERVED_WORD = "ReservedWord";

	private const string RESERVED_WORD_TOP = "TOP";

	private const string RESERVED_WORD_ROWNUM = "ROWNUM";

	private const string COLUMN_NAME = "COLUMN_NAME";

	private const string DATA_TYPE = "TYPE_NAME";

	private const string CHARACTER_MAX_LEN = "COLUMN_SIZE";

	private const string DATA_PROVIDER_NAME = "System.Data.ODBC";

	private const string COLUMN_ORDINAL = "ORDINAL_POSITION";

	private OdbcConnection connectionObject;

	private SqlSecureString connectionString;

	private bool? isTopClauseSupported;

	private bool? isRowNumSupported;

	private XmlNode dbMetaCollectionInfo;

	private bool disposed;

	public DbConnection DbConnection => connectionObject;

	public ReadOnlyCollection<IDataTableLight> Tables
	{
		get
		{
			List<IDataTableLight> list = new List<IDataTableLight>();
			try
			{
				DataTable schema = connectionObject.GetSchema(OdbcMetaDataCollectionNames.Tables);
				schema = StorageUtility.SortDataTable(schema, TablesPos.TABLE_SCHEM.ToString(), TablesPos.TABLE_NAME.ToString());
				DataView dataView = new DataView(schema);
				dataView.RowFilter = "TABLE_TYPE='TABLE'";
				foreach (DataRow row in dataView.Table.Rows)
				{
					string strA = Convert.ToString(row[TablesPos.TABLE_TYPE.ToString()], CultureInfo.InvariantCulture);
					string text = Convert.ToString(row[TablesPos.TABLE_SCHEM.ToString()], CultureInfo.InvariantCulture);
					if (string.Compare(strA, "SYSTEM TABLE", StringComparison.OrdinalIgnoreCase) != 0 && !string.Equals(text, "sys", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "INFORMATION_SCHEMA", StringComparison.OrdinalIgnoreCase))
					{
						RelationalDataTableLight relationalDataTableLight = new RelationalDataTableLight();
						relationalDataTableLight.SchemaName = text;
						relationalDataTableLight.TableName = Convert.ToString(row[TablesPos.TABLE_NAME.ToString()], CultureInfo.InvariantCulture);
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
				DataTable schema = connectionObject.GetSchema(OdbcMetaDataCollectionNames.Views);
				schema = StorageUtility.SortDataTable(schema, TablesPos.TABLE_SCHEM.ToString(), TablesPos.TABLE_NAME.ToString());
				DataView dataView = new DataView(schema);
				dataView.RowFilter = "TABLE_TYPE='VIEW'";
				foreach (DataRow row in dataView.Table.Rows)
				{
					string strA = Convert.ToString(row[TablesPos.TABLE_TYPE.ToString()], CultureInfo.InvariantCulture);
					string text = Convert.ToString(row[TablesPos.TABLE_SCHEM.ToString()], CultureInfo.InvariantCulture);
					if (string.Compare(strA, "SYSTEM TABLE", StringComparison.OrdinalIgnoreCase) != 0 && !string.Equals(text, "sys", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "INFORMATION_SCHEMA", StringComparison.OrdinalIgnoreCase))
					{
						RelationalDataTableLight relationalDataTableLight = new RelationalDataTableLight();
						relationalDataTableLight.SchemaName = text;
						relationalDataTableLight.TableName = Convert.ToString(row[TablesPos.TABLE_NAME.ToString()], CultureInfo.InvariantCulture);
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

	public ReadOnlyCollection<IForeignKey> ForeignKeys
	{
		get
		{
			List<IForeignKey> list = new List<IForeignKey>();
			return new ReadOnlyCollection<IForeignKey>(list);
		}
	}

	public ReadOnlyCollection<string> Databases
	{
		get
		{
			DataTable schema = connectionObject.GetSchema(OdbcMetaDataCollectionNames.Tables);
			List<string> list = new List<string>();
			foreach (DataRow row in schema.Rows)
			{
				string item = row[TablesPos.TABLE_CAT.ToString()].ToString();
				if (!list.Contains(item))
				{
					list.Add(item);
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

	internal RelationalODBCConnection(SqlSecureString connectionStringInput)
	{
		connectionString = connectionStringInput;
		connectionObject = new OdbcConnection(GetFormattedConnectionString());
		dbMetaCollectionInfo = StorageUtility.GetRestrictionInfo("System.Data.ODBC");
	}

	private string GetFormattedConnectionString()
	{
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(Convert.ToString(connectionString, CultureInfo.InvariantCulture));
		connectionStringBuilder.RemoveParameter("Provider");
		if (connectionStringBuilder.ContainsParameter("Data Source"))
		{
			connectionStringBuilder.RemoveParameter("Data Source");
			connectionStringBuilder.AddParameter("DSN", connectionStringBuilder["Data Source"]);
		}
		string result = Convert.ToString(connectionStringBuilder, CultureInfo.InvariantCulture);
		if (connectionStringBuilder.ContainsParameter("Extended Properties"))
		{
			string text = connectionStringBuilder["Extended Properties"];
			connectionStringBuilder.RemoveParameter("Extended Properties");
			result = Convert.ToString(connectionStringBuilder, CultureInfo.InvariantCulture);
			result = result + ";" + text;
		}
		return result;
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

	private DataTable GetColumnInformation(string schemaName, string tableName)
	{
		try
		{
			string[] restrictionValues = new string[4] { null, schemaName, tableName, null };
			return connectionObject.GetSchema(OdbcMetaDataCollectionNames.Columns, restrictionValues);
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
			string[] restrictionValues = new string[3] { null, schemaName, tableName };
			DataTable schema = connectionObject.GetSchema(OdbcMetaDataCollectionNames.Indexes, restrictionValues);
			foreach (DataRow row in schema.Rows)
			{
				string strA = Convert.ToString(row["TYPE"], CultureInfo.InvariantCulture);
				if (string.CompareOrdinal(strA, "1") == 0)
				{
					string key = Convert.ToString(row["COLUMN_NAME"], CultureInfo.InvariantCulture);
					dictionary[key] = true;
				}
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	private void Dispose(bool disposing)
	{
		if (disposing && !disposed)
		{
			if (connectionObject != null)
			{
				connectionObject.Dispose();
			}
			disposed = true;
		}
	}

	~RelationalODBCConnection()
	{
		Dispose(disposing: false);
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
				string text2 = Convert.ToString(row["TYPE_NAME"], CultureInfo.InvariantCulture);
				Type typeFromMapping = StorageUtility.GetTypeFromMapping(dbMetaCollectionInfo, text2);
				DataColumn dataColumn = new DataColumn(text, typeFromMapping);
				dataColumn.ExtendedProperties.Add("SourceColumnType", text2);
				if (typeFromMapping == typeof(string))
				{
					string s = Convert.ToString(row["COLUMN_SIZE"], CultureInfo.InvariantCulture);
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

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
