using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;
using Microsoft.Data.ConnectionUI;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationalDataSourceConnection : IDataSourceConnection, IDisposable
{
	private string xslDirectory;

	private SqlSecureString connectionString;

	private SqlSecureString secureConnectionString;

	private bool firstTimeSettingConnectionString = true;

	private bool connectionStringUpdated;

	private string dataProvider;

	private DataProvider connectionUIDataProvider;

	private volatile IDatabaseConnection connectionObject;

	private volatile Dictionary<string, IDatabaseConnection> connectionObjects;

	private RDMSCartridge cartridge;

	private IDbSchema dbSchema;

	private DataSourceType dataSourceType;

	private string connectionName;

	private ImpersonationInfo impersonationInfo;

	private string customParameters;

	private bool isProviderManaged;

	private bool isDataFeedConnection;

	private bool disposed;

	private string connectionUISource;

	private readonly DataModelingSandbox sandbox;

	private bool isODataV1CompatibilityMode;

	public SqlSecureString ConnectionString
	{
		get
		{
			return connectionString;
		}
		set
		{
			connectionString = value;
			if (!firstTimeSettingConnectionString)
			{
				connectionStringUpdated = true;
			}
			if (firstTimeSettingConnectionString)
			{
				firstTimeSettingConnectionString = false;
			}
		}
	}

	public SqlSecureString SecureConnectionString
	{
		get
		{
			return secureConnectionString;
		}
		set
		{
			secureConnectionString = value;
			if (!firstTimeSettingConnectionString)
			{
				connectionStringUpdated = true;
			}
			if (firstTimeSettingConnectionString)
			{
				firstTimeSettingConnectionString = false;
			}
		}
	}

	public DbConnection DbConnection => connectionObject.DbConnection;

	public bool ConnectionStringUpdated
	{
		get
		{
			return connectionStringUpdated;
		}
		set
		{
			connectionStringUpdated = value;
		}
	}

	public RDMSCartridge Cartridge => cartridge;

	public string DataProvider
	{
		get
		{
			return dataProvider;
		}
		set
		{
			dataProvider = value;
		}
	}

	public DataProvider ConnectionUIDataProvider => connectionUIDataProvider;

	public string ConnectionName
	{
		get
		{
			return connectionName;
		}
		set
		{
			connectionName = value;
		}
	}

	public DataSourceType SourceType
	{
		get
		{
			return dataSourceType;
		}
		set
		{
			dataSourceType = value;
		}
	}

	public ImpersonationInfo ImpersonationInfo
	{
		get
		{
			return impersonationInfo;
		}
		set
		{
			impersonationInfo = value;
		}
	}

	public string CustomParameters
	{
		get
		{
			return customParameters;
		}
		set
		{
			customParameters = value;
		}
	}

	public bool IsProviderManaged
	{
		get
		{
			return isProviderManaged;
		}
		set
		{
			isProviderManaged = value;
		}
	}

	public bool IsDataFeedConnection
	{
		get
		{
			return isDataFeedConnection;
		}
		set
		{
			isDataFeedConnection = value;
		}
	}

	public bool IsODataV1CompatibilityMode
	{
		get
		{
			return isODataV1CompatibilityMode;
		}
		set
		{
			isODataV1CompatibilityMode = value;
			if (connectionObject != null && connectionObject is RelationalManagedConnection)
			{
				(connectionObject as RelationalManagedConnection).IsODataV1CompatibilityMode = isODataV1CompatibilityMode;
			}
		}
	}

	public ReadOnlyCollection<IDataTableLight> Tables => connectionObject.Tables;

	public ReadOnlyCollection<IDataTableLight> Views => connectionObject.Views;

	public ReadOnlyCollection<IForeignKey> ForeignKeys => connectionObject.ForeignKeys;

	public ReadOnlyCollection<string> Databases => connectionObject.Databases;

	public bool IsTopClauseSupported => connectionObject.IsTopClauseSupported;

	public bool IsRowNumSupported => connectionObject.IsRowNumSupported;

	public string ConnectionUISource
	{
		get
		{
			return connectionUISource;
		}
		set
		{
			connectionUISource = value;
		}
	}

	public string ServerVersion { get; private set; }

	public RelationalDataSourceConnection(DataSourceType dataSourceTypeInput, DataModelingSandbox sandbox)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		this.sandbox = sandbox;
		dataSourceType = dataSourceTypeInput;
		impersonationInfo = new ImpersonationInfo((ImpersonationMode)3);
		isDataFeedConnection = StorageUtility.IsODataDataSourceType(dataSourceTypeInput);
		connectionObjects = new Dictionary<string, IDatabaseConnection>();
	}

	~RelationalDataSourceConnection()
	{
		Dispose(disposing: false);
	}

	public DbCommand CreateCommand()
	{
		if (connectionObject != null)
		{
			return connectionObject.DbConnection.CreateCommand();
		}
		throw new InvalidOperationException(StorageSR.ConnectionIsNotOpened);
	}

	public void Open()
	{
		Open(out var _);
	}

	public void Open(out string connectionIdentifier)
	{
		connectionIdentifier = Guid.NewGuid().ToString();
		Close();
		InitializeConnectionObject(connectionIdentifier);
		if (!isDataFeedConnection)
		{
			InitializeXSLPath();
		}
		InitializeCartridge();
		InitializeDBSchema();
	}

	public void Close()
	{
		lock (connectionObjects)
		{
			List<string> list = new List<string>();
			foreach (string key in connectionObjects.Keys)
			{
				list.Add(key);
			}
			foreach (string item in list)
			{
				Close(item);
			}
		}
	}

	public void Close(string connectionID)
	{
		IDatabaseConnection value;
		lock (connectionObjects)
		{
			if (!connectionObjects.TryGetValue(connectionID, out value))
			{
				return;
			}
		}
		try
		{
			if (value != null && value.DbConnection != null)
			{
				value.DbConnection.Close();
				value.DbConnection.Dispose();
			}
		}
		catch
		{
		}
		lock (connectionObjects)
		{
			try
			{
				connectionObjects.Remove(connectionID);
			}
			catch
			{
			}
		}
	}

	public DataTable GetTableSchemaInfo(string schemaName, string tableName, bool isView)
	{
		return connectionObject.GetTableSchemaInfo(schemaName, tableName, isView);
	}

	internal static void ConnectionStringBuilderRemovePasswordInfo(ref ConnectionStringBuilder csBuilder)
	{
		if (csBuilder.ContainsParameter("Password"))
		{
			csBuilder.RemoveParameter("Password");
		}
		csBuilder = null;
	}

	private IDbSchema GetSchemaFromAssemblyInfo()
	{
		if (isDataFeedConnection)
		{
			return null;
		}
		SchemaClassInfo assemblyInfoFromCartridge = GetAssemblyInfoFromCartridge();
		if (assemblyInfoFromCartridge == null)
		{
			return null;
		}
		Assembly assembly = Assembly.Load(assemblyInfoFromCartridge.AssemblyName);
		if (assembly == null)
		{
			return null;
		}
		return assembly.CreateInstance(assemblyInfoFromCartridge.ClassName) as IDbSchema;
	}

	private SchemaClassInfo GetAssemblyInfoFromCartridge()
	{
		string key = (string.IsNullOrEmpty(dataProvider) ? "System.Data.OleDb" : dataProvider);
		return cartridge.SchemaClasses[key] as SchemaClassInfo;
	}

	private void InitializeXSLPath()
	{
		string cartridgePath = StorageUtility.GetCartridgePath();
		if (string.IsNullOrEmpty(cartridgePath))
		{
			throw new StorageException(StorageSR.CartridgeDirectoryNotFound);
		}
		if (!Directory.Exists(cartridgePath))
		{
			throw new StorageException(StorageSR.CartridgeDirectoryDoesntExists);
		}
		xslDirectory = cartridgePath;
	}

	private void InitializeConnectionObject(string connectionIdentifier)
	{
		try
		{
			lock (connectionObjects)
			{
				connectionObject = PrepareConnectionObject();
				connectionObjects.Add(connectionIdentifier, connectionObject);
			}
			connectionObject.DbConnection.Open();
			DataSourceUtilities.GetDbProviderNameAndVersion(connectionObject.DbConnection, out var _, out var providerVersion);
			ServerVersion = providerVersion;
		}
		catch (Exception ex)
		{
			throw new StorageException(StorageSR.FailToConnectToServer(ex.Message), ex);
		}
	}

	private void InitializeCartridge()
	{
		_ = isDataFeedConnection;
		DataSourceUtilities.GetDbProviderNameAndVersion(connectionObject.DbConnection, out var providerName, out var providerVersion);
		RDMSCartridge.ImplementationFlavor implementationFlavor = (isProviderManaged ? RDMSCartridge.ImplementationFlavor.Managed : (implementationFlavor = RDMSCartridge.ImplementationFlavor.NativeOledb));
		cartridge = new RDMSCartridge();
		string provider = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", providerName, providerVersion);
		if (!isDataFeedConnection)
		{
			cartridge.LoadXSL(xslDirectory, provider, implementationFlavor);
		}
	}

	private void InitializeDBSchema()
	{
		try
		{
			dbSchema = GetSchemaFromAssemblyInfo();
			if (dbSchema != null)
			{
				dbSchema.DbConnection = connectionObject.DbConnection;
			}
		}
		catch (FileNotFoundException)
		{
		}
		catch (FileLoadException)
		{
		}
		catch (NullReferenceException)
		{
		}
	}

	private IDatabaseConnection PrepareConnectionObject()
	{
		SqlSecureString val = connectionString;
		if (secureConnectionString != (SqlSecureString)null && secureConnectionString.Length > 0)
		{
			val = secureConnectionString;
		}
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(((object)val).ToString());
		if (IsProviderManaged)
		{
			SetConnectionUIManagedDataProvider(dataProvider);
			RelationalManagedConnection relationalManagedConnection = new RelationalManagedConnection(val, dataProvider, sandbox);
			relationalManagedConnection.IsODataV1CompatibilityMode = isODataV1CompatibilityMode;
			return relationalManagedConnection;
		}
		if (!connectionStringBuilder.ContainsParameter("Provider"))
		{
			throw new StorageException(StorageSR.ProviderInformationMissing);
		}
		string text = connectionStringBuilder["Provider"].ToString();
		if (text.Contains("MSDASQL"))
		{
			connectionUIDataProvider = DataProvider.OdbcDataProvider;
			return new RelationalODBCConnection(val);
		}
		if (text.Contains("Microsoft.Mashup.OleDb.1"))
		{
			string text2 = ((object)val).ToString();
			connectionUIDataProvider = DataProvider.OleDBDataProvider;
			if (string.Compare(connectionStringBuilder["Data Source"], "$workbook$", ignoreCase: true) == 0)
			{
				connectionStringBuilder["Data Source"] = sandbox.SandboxConnection.WorkbookFullName;
				text2 = Convert.ToString(connectionStringBuilder, CultureInfo.InvariantCulture);
			}
			return new RelationalOLEDBConnection(SqlSecureString.op_Implicit(text2));
		}
		connectionUIDataProvider = DataProvider.OleDBDataProvider;
		return new RelationalOLEDBConnection(val);
	}

	private void SetConnectionUIManagedDataProvider(string dataProviderString)
	{
		if (string.Equals(dataProviderString, "System.Data.SqlClient", StringComparison.OrdinalIgnoreCase))
		{
			connectionUIDataProvider = DataProvider.SqlDataProvider;
		}
		else if (string.Equals(dataProviderString, "System.Data.OracleClient", StringComparison.OrdinalIgnoreCase))
		{
			connectionUIDataProvider = DataProvider.OracleDataProvider;
		}
		else if (!string.Equals(dataProviderString, "Teradata.Client.Provider", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(dataProviderString, "Oracle.DataAccess.Client", StringComparison.OrdinalIgnoreCase))
			{
				connectionUIDataProvider = GetDataProviderForOracleDataAccessProvider();
			}
			else
			{
				connectionUIDataProvider = null;
			}
		}
	}

	private static DataProvider GetDataProviderForOracleDataAccessProvider()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		string assemblyString = "Oracle.DataAccess, Version=2.111.0.0, Culture=neutral, PublicKeyToken=89b483f429c47342";
		string name = "Oracle.DataAccess.Client.OracleConnection";
		string text = "Oracle.DataAccess";
		try
		{
			Assembly assembly = Assembly.Load(assemblyString);
			if (assembly != null)
			{
				Type type = assembly.GetType(name);
				if (type != null)
				{
					return new DataProvider(text, string.Empty, string.Empty, string.Empty, type);
				}
			}
		}
		catch (ArgumentException)
		{
		}
		catch (FileNotFoundException)
		{
		}
		catch (BadImageFormatException)
		{
		}
		catch (SecurityException)
		{
		}
		return null;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		try
		{
			if (disposed)
			{
				return;
			}
			if (disposing)
			{
				foreach (IDatabaseConnection value in connectionObjects.Values)
				{
					try
					{
						if (value != null && value.DbConnection != null)
						{
							value.DbConnection.Close();
							value.DbConnection.Dispose();
						}
					}
					catch
					{
					}
				}
				connectionObjects.Clear();
			}
			disposed = true;
		}
		catch (Exception)
		{
		}
	}
}
