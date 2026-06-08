using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;
using System.Security.Cryptography;
using System.Threading;
using System.Xml;
using Microsoft.AnalysisServices.BackEnd.ConnectionHelper;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public class RelationalOLEDBConnection : IDatabaseConnection, IDisposable
{
	private enum TablesPos
	{
		TABLE_SCHEMA,
		TABLE_NAME,
		CATALOG_NAME
	}

	private enum ForeignKeyPos
	{
		FK_NAME,
		FK_TABLE_SCHEMA,
		FK_TABLE_NAME,
		FK_COLUMN_NAME,
		PK_TABLE_SCHEMA,
		PK_TABLE_NAME,
		PK_COLUMN_NAME
	}

	private const string RESERVED_WORD = "ReservedWord";

	private const string RESERVED_WORD_TOP = "TOP";

	private const string RESERVED_WORD_ROWNUM = "ROWNUM";

	private const string DATA_PROVIDER_NAME = "System.Data.OleDb";

	private const string COLUMN_NAME = "COLUMN_NAME";

	private const string DATA_TYPE = "DATA_TYPE";

	private const string CHARACTER_MAX_LEN = "CHARACTER_MAXIMUM_LENGTH";

	private const string COLUMN_ORDINAL = "ORDINAL_POSITION";

	private static OleDbConnectionHelper connHelper;

	private static Process connHelperServerProcess;

	private static IpcChannel ipcChannelToHelper;

	private bool disposed;

	private OleDbConnection connectionObject;

	private SqlSecureString connectionString;

	private bool? isTopClauseSupported;

	private bool? isRowNumSupported;

	private XmlNode dbMetaCollectionInfo;

	public DbConnection DbConnection => connectionObject;

	public ReadOnlyCollection<IDataTableLight> Tables
	{
		get
		{
			List<IDataTableLight> list = new List<IDataTableLight>();
			string[] restrictionValues = new string[4] { null, null, null, "TABLE" };
			try
			{
				DataTable schema = connectionObject.GetSchema(OleDbMetaDataCollectionNames.Tables, restrictionValues);
				schema = StorageUtility.SortDataTable(schema, TablesPos.TABLE_SCHEMA.ToString(), TablesPos.TABLE_NAME.ToString());
				foreach (DataRow row in schema.Rows)
				{
					RelationalDataTableLight relationalDataTableLight = new RelationalDataTableLight();
					relationalDataTableLight.SchemaName = Convert.ToString(row[TablesPos.TABLE_SCHEMA.ToString()], CultureInfo.InvariantCulture);
					relationalDataTableLight.TableName = Convert.ToString(row[TablesPos.TABLE_NAME.ToString()], CultureInfo.InvariantCulture);
					relationalDataTableLight.DataTableType = TableType.Table;
					list.Add(relationalDataTableLight);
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
			string[] restrictionValues = new string[4] { null, null, null, "VIEW" };
			try
			{
				DataTable schema = connectionObject.GetSchema(OleDbMetaDataCollectionNames.Tables, restrictionValues);
				schema = StorageUtility.SortDataTable(schema, TablesPos.TABLE_SCHEMA.ToString(), TablesPos.TABLE_NAME.ToString());
				foreach (DataRow row in schema.Rows)
				{
					RelationalDataTableLight relationalDataTableLight = new RelationalDataTableLight();
					relationalDataTableLight.SchemaName = Convert.ToString(row[TablesPos.TABLE_SCHEMA.ToString()], CultureInfo.InvariantCulture);
					relationalDataTableLight.TableName = Convert.ToString(row[TablesPos.TABLE_NAME.ToString()], CultureInfo.InvariantCulture);
					relationalDataTableLight.DataTableType = TableType.View;
					list.Add(relationalDataTableLight);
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
				DataTable oleDbSchemaTable = connectionObject.GetOleDbSchemaTable(OleDbSchemaGuid.Foreign_Keys, null);
				Dictionary<string, IForeignKey> dictionary = new Dictionary<string, IForeignKey>();
				bool flag = false;
				for (int i = 0; i < oleDbSchemaTable.Rows.Count; i++)
				{
					string strA = Convert.ToString(oleDbSchemaTable.Rows[i][ForeignKeyPos.FK_NAME.ToString()], CultureInfo.InvariantCulture);
					string strB = ((i < oleDbSchemaTable.Rows.Count - 1) ? Convert.ToString(oleDbSchemaTable.Rows[i + 1][ForeignKeyPos.FK_NAME.ToString()], CultureInfo.InvariantCulture) : null);
					if (string.Compare(strA, strB, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = true;
					}
					else if (flag)
					{
						flag = false;
					}
					else
					{
						AddUniqueForeignKey(dictionary, oleDbSchemaTable.Rows[i]);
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
			DataTable schema = connectionObject.GetSchema(OleDbMetaDataCollectionNames.Catalogs);
			List<string> list = new List<string>();
			foreach (DataRow row in schema.Rows)
			{
				list.Add(row[TablesPos.CATALOG_NAME.ToString()].ToString());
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

	public RelationalOLEDBConnection(SqlSecureString connectionStringInput)
	{
		connectionString = connectionStringInput;
		if (StorageUtility.DoesConnectionUseAceProvider(connectionStringInput) && StorageUtility.UseRemoteServerForAceProvider())
		{
			connectionObject = CreateRemoteConnection(((object)connectionString).ToString());
		}
		else
		{
			connectionObject = new OleDbConnection(((object)connectionString).ToString());
		}
		dbMetaCollectionInfo = StorageUtility.GetRestrictionInfo("System.Data.OleDb");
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
				if (int.TryParse(text2, out var result))
				{
					dataColumn.ExtendedProperties.Add("SourceColumnType", ((OleDbType)result).ToString());
				}
				if (typeFromMapping == typeof(string))
				{
					string s = Convert.ToString(row["CHARACTER_MAXIMUM_LENGTH"], CultureInfo.InvariantCulture);
					if (long.TryParse(s, out var result2) && result2 < 32766 && result2 > 0)
					{
						dataColumn.MaxLength = Convert.ToInt32(result2, CultureInfo.InvariantCulture);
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

	~RelationalOLEDBConnection()
	{
		Dispose(disposing: false);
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

	private static void AddUniqueForeignKey(Dictionary<string, IForeignKey> originalDict, DataRow dataRow)
	{
		string fkTableSchema = Convert.ToString(dataRow[ForeignKeyPos.FK_TABLE_SCHEMA.ToString()], CultureInfo.InvariantCulture);
		string fkTableName = Convert.ToString(dataRow[ForeignKeyPos.FK_TABLE_NAME.ToString()], CultureInfo.InvariantCulture);
		string fkColumnName = Convert.ToString(dataRow[ForeignKeyPos.FK_COLUMN_NAME.ToString()], CultureInfo.InvariantCulture);
		string pkTableSchema = Convert.ToString(dataRow[ForeignKeyPos.PK_TABLE_SCHEMA.ToString()], CultureInfo.InvariantCulture);
		string pkTableName = Convert.ToString(dataRow[ForeignKeyPos.PK_TABLE_NAME.ToString()], CultureInfo.InvariantCulture);
		string pkColumnName = Convert.ToString(dataRow[ForeignKeyPos.PK_COLUMN_NAME.ToString()], CultureInfo.InvariantCulture);
		StorageUtility.AddForeignKey(originalDict, fkTableSchema, fkTableName, fkColumnName, pkTableSchema, pkTableName, pkColumnName);
	}

	private DataTable GetColumnInformation(string schemaName, string tableName)
	{
		try
		{
			string[] restrictionValues = new string[4] { null, schemaName, tableName, null };
			return connectionObject.GetSchema(OleDbMetaDataCollectionNames.Columns, restrictionValues);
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
			string[] restrictions = new string[3] { null, schemaName, tableName };
			DataTable oleDbSchemaTable = connectionObject.GetOleDbSchemaTable(OleDbSchemaGuid.Primary_Keys, restrictions);
			foreach (DataRow row in oleDbSchemaTable.Rows)
			{
				string key = Convert.ToString(row["COLUMN_NAME"], CultureInfo.InvariantCulture);
				dictionary[key] = true;
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	private OleDbConnection CreateRemoteConnection(string connectionString)
	{
		if (connHelperServerProcess == null || connHelperServerProcess.HasExited || connHelper == null)
		{
			string location = Assembly.GetExecutingAssembly().Location;
			string fileName = Path.Combine(Path.GetDirectoryName(location), "ASConnectionHelper.exe");
			RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
			byte[] array = new byte[16];
			rNGCryptoServiceProvider.GetBytes(array);
			string text = new Guid(array).ToString("N");
			EventWaitHandle eventWaitHandle = new EventWaitHandle(initialState: false, EventResetMode.ManualReset, "ASConnectionHelperServerInitialized" + text);
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.FileName = fileName;
			processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			processStartInfo.Arguments = text;
			ProcessStartInfo startInfo = processStartInfo;
			try
			{
				connHelperServerProcess = Process.Start(startInfo);
			}
			catch (Exception innerException)
			{
				throw new StorageException(StorageSR.ConnectionHelper_ProcessStartFailed, innerException);
			}
			if (!eventWaitHandle.WaitOne(30000, exitContext: false))
			{
				throw new StorageException(StorageSR.ConnectionHelper_InitializationTimeout);
			}
			if (ipcChannelToHelper != null)
			{
				try
				{
					ChannelServices.UnregisterChannel(ipcChannelToHelper);
				}
				catch
				{
				}
			}
			IDictionary dictionary = new Hashtable();
			dictionary["name"] = "ipc" + text;
			dictionary["portName"] = "ASConnectionHelperClient" + text;
			ipcChannelToHelper = new IpcChannel(dictionary, null, null);
			ChannelServices.RegisterChannel(ipcChannelToHelper, ensureSecurity: true);
			string url = "ipc://ASConnectionHelperServer" + text + "/OleDbConnectionHelper.rem";
			connHelper = (OleDbConnectionHelper)Activator.GetObject(typeof(OleDbConnectionHelper), url);
		}
		return connHelper.CreateOleDbConnection(connectionString);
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
}
