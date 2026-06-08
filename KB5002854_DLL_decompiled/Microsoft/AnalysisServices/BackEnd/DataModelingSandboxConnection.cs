using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Globalization;
using System.Windows;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingSandboxConnection : IDisposable
{
	internal enum MetadataType
	{
		None,
		UDM,
		TM
	}

	public sealed class AdomdInvalidConnection : Exception
	{
	}

	public sealed class AdomdConnectionManager
	{
		private DataModelingSandboxConnection sandboxConnection;

		internal ConnectionState State => sandboxConnection.adomdConnection.State;

		internal string ConnectionString => sandboxConnection.adomdConnection.ConnectionString;

		internal AdomdConnectionManager(DataModelingSandboxConnection dataModelingSandboxConnection)
		{
			sandboxConnection = dataModelingSandboxConnection;
		}

		internal CellSet ExecuteCellSet(string commandText)
		{
			AdomdCommand command = sandboxConnection.adomdConnection.CreateCommand();
			try
			{
				command.CommandText = commandText;
				return ExecuteWithRetry(() => command.ExecuteCellSet());
			}
			finally
			{
				if (command != null)
				{
					((IDisposable)command).Dispose();
				}
			}
		}

		internal AdomdDataReader ExecuteReader(string commandText)
		{
			return ExecuteReader(commandText, null);
		}

		internal AdomdDataReader ExecuteReader(string commandText, CommandParameters parameters)
		{
			return ExecuteReader(commandText, parameters, CommandBehavior.Default);
		}

		internal AdomdDataReader ExecuteReader(string commandText, CommandParameters parameters, CommandBehavior behavior)
		{
			if (State != ConnectionState.Open)
			{
				throw new AdomdInvalidConnection();
			}
			AdomdCommand command = sandboxConnection.adomdConnection.CreateCommand();
			try
			{
				command.CommandText = commandText;
				parameters?.SetCommandParameters(command);
				return ExecuteWithRetry(() => command.ExecuteReader(behavior));
			}
			finally
			{
				if (command != null)
				{
					((IDisposable)command).Dispose();
				}
			}
		}

		internal DataSet GetSchemaDataSet(string schemaName, AdomdRestrictionCollection adomdRestrictions)
		{
			return ExecuteWithRetry(() => sandboxConnection.adomdConnection.GetSchemaDataSet(schemaName, adomdRestrictions));
		}

		internal int Fill(string commandText, DataTable dataTable)
		{
			return Fill(commandText, dataTable, null);
		}

		internal int Fill(string commandText, DataTable dataTable, CommandParameters parameters)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			AdomdCommand val = new AdomdCommand(commandText, sandboxConnection.adomdConnection);
			try
			{
				parameters?.SetCommandParameters(val);
				AdomdDataAdapter adapter = new AdomdDataAdapter(val);
				try
				{
					return ExecuteWithRetry(() => ((DbDataAdapter)(object)adapter).Fill(dataTable));
				}
				finally
				{
					if (adapter != null)
					{
						((IDisposable)adapter).Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		private T ExecuteWithRetry<T>(Func<T> function)
		{
			//IL_002d: Expected O, but got Unknown
			try
			{
				if (!sandboxConnection.Connected)
				{
					RefreshAdomdConnection();
				}
				try
				{
					return function();
				}
				catch (AdomdConnectionException)
				{
					RefreshAdomdConnection();
					return function();
				}
			}
			catch (AdomdConnectionException ex2)
			{
				AdomdConnectionException ex3 = ex2;
				sandboxConnection.OnConnectionDropped(sandboxConnection, new ExtendedCancelEventArgs((Exception)(object)ex3));
				throw;
			}
		}

		private void RefreshAdomdConnection()
		{
			sandboxConnection.adomdConnection.Close(false);
			sandboxConnection.adomdConnection.Open();
		}
	}

	private const string ExcelAmoFacadeClass = "Microsoft.Office.PowerPivot.BackEnd.PowerPivotFacade";

	private const int EN_US_LOCALE_ID = 1033;

	private string hostAppName = "PowerPivot Modeler";

	private string connectionString;

	private Server amoServer;

	private AdomdConnection adomdConnection;

	private AdomdConnection valueCacheConnection;

	private AdomdConnectionManager adomdConnectionManager;

	private bool disposed;

	private bool isUpgrading;

	private volatile bool isTraceEnabled;

	private volatile bool enableTracing;

	private string tracingID;

	private string traceLogFilePath;

	private string connectionIdentifier;

	private bool isAMOServerExternal;

	private static Action<Action> actionMainThreadInvoke;

	private string workbookName;

	private string workbookFullName;

	private bool xlServer;

	private Action<bool> openAdomdConnectionInvoker;

	private static HashSet<string> failureTables;

	private static HashSet<string> successTables;

	private DataModelingSandbox sandbox;

	internal bool IsUpgrading => isUpgrading;

	public string ConnectionIdentifier => connectionIdentifier;

	public string ConnectionString => connectionString;

	public static Action<bool> TransactionGateNotification { get; set; }

	public static Func<bool> TransactionStartReady { get; set; }

	public static Func<bool> TransactionStartFromExternalReady { get; set; }

	public string WorkbookFullName
	{
		get
		{
			if (string.IsNullOrEmpty(workbookFullName))
			{
				return WorkbookName;
			}
			return workbookFullName;
		}
		set
		{
			workbookFullName = value;
		}
	}

	public string WorkbookName
	{
		get
		{
			return workbookName;
		}
		set
		{
			workbookName = value;
			OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(connectionString);
			if (oleDbConnectionStringBuilder.ContainsKey("Location"))
			{
				oleDbConnectionStringBuilder["Location"] = value;
				connectionString = oleDbConnectionStringBuilder.ToString();
			}
		}
	}

	internal Server AMOServer => amoServer;

	internal bool IsForTestConnection
	{
		get
		{
			if (adomdConnection != null)
			{
				return adomdConnection.IsForTestConnection;
			}
			return false;
		}
	}

	internal static Action<Action> InvokeActionMainThread => actionMainThreadInvoke;

	internal Action<Action> InvokeAction => InvokeActionMainThread;

	internal DataModelingSandbox Sandbox
	{
		private get
		{
			return sandbox;
		}
		set
		{
			sandbox = value;
		}
	}

	internal AdomdConnection ADOMDConnection => adomdConnection;

	internal AdomdConnectionManager ADOMDConnectionManager => adomdConnectionManager;

	internal AdomdConnection ValueCacheConnection => valueCacheConnection;

	internal string CatalogName
	{
		get
		{
			OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(ConnectionString);
			if (oleDbConnectionStringBuilder.ContainsKey("Initial Catalog"))
			{
				return Convert.ToString(oleDbConnectionStringBuilder["Initial Catalog"], CultureInfo.InvariantCulture);
			}
			return null;
		}
		set
		{
			OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(ConnectionString);
			if (oleDbConnectionStringBuilder.ContainsKey("Initial Catalog"))
			{
				oleDbConnectionStringBuilder["Initial Catalog"] = value;
			}
			else
			{
				oleDbConnectionStringBuilder.Add("Initial Catalog", value);
			}
			connectionString = oleDbConnectionStringBuilder.ToString();
			if (adomdConnection != null)
			{
				Reconnect();
			}
		}
	}

	public DateTime LastUpdatedTime => GetMaxLastProcessed();

	public bool IsTraceEnabled
	{
		get
		{
			return isTraceEnabled;
		}
		set
		{
			isTraceEnabled = value;
		}
	}

	public bool EnableTracing
	{
		get
		{
			return enableTracing;
		}
		set
		{
			enableTracing = value;
		}
	}

	public string TraceLogFilePath
	{
		get
		{
			if (string.IsNullOrEmpty(traceLogFilePath))
			{
				traceLogFilePath = ConfigurationUtility.GetTraceLogFilePath();
			}
			return traceLogFilePath;
		}
		set
		{
			traceLogFilePath = value;
		}
	}

	public bool IsAutoReconnectEnabled { get; set; }

	public int NoOfReconnectAttempts { get; set; }

	public bool KeepCatalog { get; set; }

	internal MetadataType DatabaseMetadata { get; set; }

	public bool Connected
	{
		get
		{
			if (AMOServer != null)
			{
				return ((Server)AMOServer).Connected;
			}
			return false;
		}
	}

	internal Server TabularServer { get; private set; }

	public event EventHandler<ExtendedCancelEventArgs> ConnectionDropped;

	public event EventHandler ReconnectComplete;

	internal DataModelingSandboxConnection(ConnectionStringBuilder connStringBuilder)
		: this(connStringBuilder, new CultureInfo(1033))
	{
	}

	internal DataModelingSandboxConnection(ConnectionStringBuilder connectionStringBuilder, CultureInfo currentUICulture)
	{
		ConstructConnectionString(connectionStringBuilder, currentUICulture);
		adomdConnectionManager = new AdomdConnectionManager(this);
		StorageSR.Culture = currentUICulture;
		connectionIdentifier = Guid.NewGuid().ToString();
		IsAutoReconnectEnabled = true;
		NoOfReconnectAttempts = 0;
	}

	public DataModelingSandboxConnection(string connectionStringInput, CultureInfo currentUICulture)
		: this(new ConnectionStringBuilder(connectionStringInput), currentUICulture)
	{
	}

	public DataModelingSandboxConnection(string connectionString, bool xlServer)
	{
		openAdomdConnectionInvoker = OpenADOMDConnection;
		adomdConnectionManager = new AdomdConnectionManager(this);
		this.connectionString = connectionString;
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(connectionString);
		WorkbookFullName = connectionStringBuilder["Location"];
		connectionIdentifier = Guid.NewGuid().ToString();
		IsAutoReconnectEnabled = true;
		NoOfReconnectAttempts = 0;
		this.xlServer = xlServer;
	}

	public DataModelingSandboxConnection(string connectionStringInput, string workbook, Action<Action> invokeAction, Action<bool> transactionGateNotification, Func<bool> transactionStartReady, Func<bool> transactionStartFromExternalReady, CultureInfo currentUICulture)
		: this(connectionStringInput, workbook, invokeAction, transactionGateNotification, transactionStartReady, transactionStartFromExternalReady, currentUICulture, isUpgrading: false)
	{
	}

	public DataModelingSandboxConnection(string connectionStringInput, string workbook, Action<Action> invokeAction, Action<bool> transactionGateNotification, Func<bool> transactionStartReady, Func<bool> transactionStartFromExternalReady, CultureInfo currentUICulture, bool isUpgrading)
		: this(connectionStringInput, currentUICulture)
	{
		WorkbookName = workbook;
		this.isUpgrading = isUpgrading;
		if (actionMainThreadInvoke == null)
		{
			actionMainThreadInvoke = invokeAction;
			TransactionGateNotification = transactionGateNotification;
			TransactionStartReady = transactionStartReady;
			TransactionStartFromExternalReady = transactionStartFromExternalReady;
			actionMainThreadInvoke(delegate
			{
				HandshakeControllers();
			});
		}
	}

	public DataModelingSandboxConnection(string connectionStringInput)
		: this(connectionStringInput, new CultureInfo(1033))
	{
	}

	public bool IsSubscribedUser()
	{
		try
		{
			bool isSubscription = false;
			InvokeAction(delegate
			{
				IAddinInterface addInInterface = GetAddInInterface();
				isSubscription = addInInterface.IsSubscribedUser();
			});
			return isSubscription;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool IsDogfoodUser()
	{
		try
		{
			bool isDogfood = false;
			InvokeAction(delegate
			{
				IAddinInterface addInInterface = GetAddInInterface();
				isDogfood = addInInterface.IsDogfoodUser();
			});
			return isDogfood;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool IsHostAllowedByEDP(string dataSource)
	{
		try
		{
			bool isAllowedByEDP = true;
			InvokeAction(delegate
			{
				IAddinInterface addInInterface = GetAddInInterface();
				isAllowedByEDP = addInInterface.IsHostAllowedByEDP(dataSource);
			});
			return isAllowedByEDP;
		}
		catch (Exception)
		{
			return true;
		}
	}

	public bool IsPasteAllowedByEDP()
	{
		try
		{
			bool isAllowedByEDP = true;
			InvokeAction(delegate
			{
				IAddinInterface addInInterface = GetAddInInterface();
				isAllowedByEDP = addInInterface.IsPasteAllowedByEDP();
			});
			return isAllowedByEDP;
		}
		catch (Exception)
		{
			return true;
		}
	}

	public bool SetClipboard(DataObject obj)
	{
		try
		{
			bool isClipboardSet = false;
			InvokeAction(delegate
			{
				IAddinInterface addInInterface = GetAddInInterface();
				isClipboardSet = addInInterface.SetClipboard(obj);
			});
			return isClipboardSet;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool IsChangeGateEnabled(string changeGateName, DateTime fork)
	{
		try
		{
			bool isChangeGateEnabled = false;
			InvokeAction(delegate
			{
				IAddinInterface addInInterface = GetAddInInterface();
				isChangeGateEnabled = addInInterface.InvokeMethod("IsChangeGateEnabled", new object[2] { changeGateName, fork }, out var returnValue) && (bool)returnValue;
			});
			return isChangeGateEnabled;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool IsConnectionReferencedByQuery(string connectionName)
	{
		try
		{
			bool isConnectionReferencedByQuery = false;
			InvokeAction(delegate
			{
				IAddinInterface addInInterface = GetAddInInterface();
				isConnectionReferencedByQuery = !addInInterface.InvokeMethod("IsConnectionReferencedByQuery", new object[1] { connectionName }, out var returnValue) || (bool)returnValue;
			});
			return isConnectionReferencedByQuery;
		}
		catch (Exception)
		{
			return true;
		}
	}

	public void SetDataModelingSandboxConnectionExcelProps(string workbook, Action<Action> invokeAction, Action<bool> transactionGateNotification, Func<bool> transactionStartReady, Func<bool> transactionStartFromExternalReady, CultureInfo currentUICulture, bool isUpgrading, bool isTraceRequestPending)
	{
		WorkbookName = workbook;
		this.isUpgrading = isUpgrading;
		EnableTracing = isTraceRequestPending;
		if (actionMainThreadInvoke == null)
		{
			actionMainThreadInvoke = invokeAction;
			TransactionGateNotification = transactionGateNotification;
			TransactionStartReady = transactionStartReady;
			TransactionStartFromExternalReady = transactionStartFromExternalReady;
			actionMainThreadInvoke(delegate
			{
				HandshakeControllers();
			});
		}
	}

	public void Open()
	{
		Open(isServerInTransaction: false);
	}

	public void Open(bool isServerInTransaction)
	{
		IAsyncResult result = null;
		bool flag = xlServer;
		if (flag)
		{
			result = openAdomdConnectionInvoker.BeginInvoke(isServerInTransaction, null, null);
		}
		OpenAMOConnection();
		if (flag)
		{
			openAdomdConnectionInvoker.EndInvoke(result);
		}
		else
		{
			OpenADOMDConnection(isServerInTransaction);
		}
		if (enableTracing && !isTraceEnabled)
		{
			EnableGlobalTracing();
		}
	}

	public void EnableGlobalTracing()
	{
		try
		{
			if (!isTraceEnabled)
			{
				tracingID = string.Format(CultureInfo.InvariantCulture, "IMBI_{0}", Guid.NewGuid());
				ConfigurationUtility configurationUtility = new ConfigurationUtility();
				traceLogFilePath = configurationUtility.EnableTracing(AMOServer, tracingID, TraceLogFilePath);
				isTraceEnabled = true;
			}
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	public void StopGlobalTracing()
	{
		try
		{
			if (isTraceEnabled && AMOServer != null)
			{
				TraceLogFilePath = string.Empty;
				if (((NamedComponentCollection)AMOServer.Traces).ContainsName(tracingID))
				{
					Trace val = AMOServer.Traces[tracingID];
					((MajorObject)val).Drop();
					isTraceEnabled = false;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void IssueDMVCommands()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if (!isTraceEnabled)
		{
			return;
		}
		string text = connectionString + ";Protocol Format=XML;ResponseEncoding=UTF-16;";
		try
		{
			AdomdConnection val = new AdomdConnection(Corrections.ConditionallyCorrectConnectionString(text));
			try
			{
				val.Open();
				GetSchemaInformation(val, "DISCOVER_OBJECT_MEMORY_USAGE");
				GetSchemaInformation(val, "DISCOVER_OBJECT_ACTIVITY");
				GetSchemaInformation(val, "DISCOVER_COMMAND_OBJECTS");
				GetSchemaInformation(val, "DISCOVER_STORAGE_TABLES");
				GetSchemaInformation(val, "DISCOVER_STORAGE_TABLE_COLUMNS");
				GetSchemaInformation(val, "DISCOVER_STORAGE_TABLE_COLUMN_SEGMENTS");
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception)
		{
		}
	}

	public bool IsSandboxNonEmpty()
	{
		if (AMOServer == null)
		{
			return false;
		}
		if (((ModelComponentCollection)AMOServer.Databases).Count == 0)
		{
			return false;
		}
		if (string.IsNullOrEmpty(CatalogName))
		{
			return false;
		}
		if (!((NamedComponentCollection)AMOServer.Databases).ContainsName(CatalogName))
		{
			return false;
		}
		if (((ModelComponentCollection)AMOServer.Databases.GetByName(CatalogName).Cubes).Count == 0)
		{
			return false;
		}
		if (((ModelComponentCollection)AMOServer.Databases.GetByName(CatalogName).Cubes[0].Dimensions).Count == 0)
		{
			return false;
		}
		return true;
	}

	public string GetExecutionMode()
	{
		if (adomdConnection == null || adomdConnection.State != ConnectionState.Open)
		{
			return StorageSR.Execution_Mode_Not_Available;
		}
		try
		{
			lock (adomdConnection)
			{
				string result = StorageSR.Execution_Mode_Not_Available;
				using (new GeminiAdomdCommand())
				{
					AdomdDataReader val = adomdConnectionManager.ExecuteReader("select * from $system.discover_properties where PropertyName='MemoryLockingMode'");
					try
					{
						if (val.Read())
						{
							string text = Convert.ToString(val["Value"], CultureInfo.InvariantCulture);
							if (!string.IsNullOrEmpty(text))
							{
								if (string.Equals(text, "1", StringComparison.OrdinalIgnoreCase))
								{
									result = StorageSR.Execution_Mode_High_Privilege;
								}
								else if (string.Equals(text, "0", StringComparison.OrdinalIgnoreCase))
								{
									result = StorageSR.Execution_Mode_Low_Privilege;
								}
							}
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				return result;
			}
		}
		catch (Exception)
		{
			return StorageSR.Execution_Mode_Not_Available;
		}
	}

	public string GetCollationInfo()
	{
		if (AMOServer == null)
		{
			return string.Empty;
		}
		if (AMOServer.Databases == null || ((ModelComponentCollection)AMOServer.Databases).Count == 0)
		{
			return string.Empty;
		}
		if (!((NamedComponentCollection)AMOServer.Databases).ContainsName(CatalogName))
		{
			return string.Empty;
		}
		Database byName = AMOServer.Databases.GetByName(CatalogName);
		if (!string.IsNullOrEmpty(((Database)byName).Collation))
		{
			return ((Database)byName).Collation;
		}
		if (((ModelComponentCollection)byName.Cubes).Count > 0 && !string.IsNullOrEmpty(byName.Cubes[0].Collation))
		{
			return byName.Cubes[0].Collation;
		}
		return string.Empty;
	}

	public int GetServerLocale()
	{
		if (AMOServer == null)
		{
			return 1033;
		}
		if (AMOServer.Databases == null || ((ModelComponentCollection)AMOServer.Databases).Count == 0)
		{
			return 1033;
		}
		if (!((NamedComponentCollection)AMOServer.Databases).ContainsName(CatalogName))
		{
			return 1033;
		}
		return ((Database)AMOServer.Databases.GetByName(CatalogName)).Language;
	}

	public void ReconnectToAlternate(string newConnectionString)
	{
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(ConnectionString);
		ConstructConnectionString(connectionStringBuilder, StorageSR.Culture);
		adomdConnectionManager = new AdomdConnectionManager(this);
		ReconnectLight();
		if (this.ReconnectComplete != null)
		{
			this.ReconnectComplete(this, EventArgs.Empty);
		}
	}

	public void Reconnect()
	{
		ReconnectLight();
		if (this.ReconnectComplete != null)
		{
			this.ReconnectComplete(this, EventArgs.Empty);
		}
	}

	public void ReconnectForTabularUpgrade()
	{
		CloseAMOConnection(force: true);
		if (amoServer != null)
		{
			((Component)(object)amoServer).Dispose();
			amoServer = null;
		}
		ReconnectLight();
	}

	public void ReconnectLight()
	{
		CloseAMOConnection();
		OpenAMOConnection();
		ReconnectADOMDConnection();
		if (enableTracing && !isTraceEnabled)
		{
			EnableGlobalTracing();
		}
	}

	private void ConstructConnectionString(ConnectionStringBuilder connectionStringBuilder, CultureInfo currentUICulture)
	{
		connectionStringBuilder["SQLQueryMode"] = "DataKeys";
		if (!connectionStringBuilder.ContainsParameter("Locale Identifier"))
		{
			connectionStringBuilder.AddParameter("Locale Identifier", currentUICulture.LCID.ToString());
		}
		if (connectionStringBuilder.ContainsParameter("Application Name"))
		{
			hostAppName = connectionStringBuilder["Application Name"];
		}
		else
		{
			connectionStringBuilder.AddParameter("Application Name", hostAppName);
		}
		connectionString = connectionStringBuilder.ToString();
	}

	internal void OnConnectionDropped(object sender, ExtendedCancelEventArgs cancelArgs)
	{
		if (this.ConnectionDropped != null)
		{
			this.ConnectionDropped(this, cancelArgs);
		}
	}

	public void SoftReconnect(string connectionString)
	{
		((Component)(object)adomdConnection).Dispose();
		adomdConnection = null;
		((Component)(object)valueCacheConnection).Dispose();
		valueCacheConnection = null;
		((Server)amoServer).Disconnect(false);
		this.connectionString = connectionString;
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(connectionString);
		WorkbookFullName = connectionStringBuilder["Location"];
		((Server)amoServer).Connect(Corrections.ConditionallyCorrectConnectionString(this.connectionString));
		DataModelingSandboxManager.UpdateSandbox(WorkbookFullName, sandbox);
		Open();
	}

	internal IAddinInterface GetAddInInterface()
	{
		if (Sandbox == null)
		{
			return null;
		}
		return Sandbox.AddinInterface;
	}

	internal void HandshakeControllers()
	{
		IAddinInterface addInInterface = GetAddInInterface();
		if (addInInterface != null)
		{
			TransactionGate instance = TransactionGate.GetInstance();
			instance.ExternalTransactionControl = addInInterface.Facade.PowerPivotExchangeModelOperationControllers(instance);
		}
	}

	internal static void HookRefreshHandler()
	{
		if (failureTables == null)
		{
			failureTables = new HashSet<string>();
		}
		if (successTables == null)
		{
			successTables = new HashSet<string>();
		}
	}

	internal static void UnHookRefreshHandler(out HashSet<string> succeeded, out HashSet<string> failed)
	{
		succeeded = successTables;
		failed = failureTables;
	}

	public static void ExcelRefreshCallback(bool succeeded, string[] filteredTables)
	{
		if (failureTables == null)
		{
			failureTables = new HashSet<string>();
		}
		if (successTables == null)
		{
			successTables = new HashSet<string>();
		}
		HashSet<string> hashSet = (succeeded ? successTables : failureTables);
		if (filteredTables != null)
		{
			foreach (string item in filteredTables)
			{
				hashSet.Add(item);
			}
		}
	}

	private void OpenAMOConnection()
	{
		if (isUpgrading || amoServer == null)
		{
			OpenAMOConnectionInternal();
		}
	}

	private void OpenAMOConnectionInternal()
	{
		//IL_009e: Expected O, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		if (!isAMOServerExternal)
		{
			amoServer = new Server();
		}
		OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(connectionString);
		if (oleDbConnectionStringBuilder.ContainsKey("Initial Catalog"))
		{
			oleDbConnectionStringBuilder.Remove("Initial Catalog");
		}
		try
		{
			if (!isAMOServerExternal)
			{
				((Server)amoServer).Connect(Corrections.ConditionallyCorrectConnectionString(oleDbConnectionStringBuilder.ToString()));
			}
			Database val = AMOServer.Databases.FindByName(CatalogName);
			if (val != null)
			{
				DatabaseMetadata = (((int)((Database)val).StorageEngineUsed != 3) ? MetadataType.UDM : MetadataType.TM);
			}
			if (val != null)
			{
				((MajorObject)val).Refresh(true);
			}
			else
			{
				((MajorObject)AMOServer).Refresh(true);
			}
		}
		catch (ConnectionException ex)
		{
			ConnectionException ex2 = ex;
			throw new StorageException(StorageSRProxy.FailToConnectToServerExceptionMessage_Advanced(((Exception)(object)ex2).Message), (Exception)(object)ex2);
		}
	}

	private void OpenADOMDConnection(bool useServerSessionId = false)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_008e: Expected O, but got Unknown
		//IL_00a1: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		try
		{
			connectionString += string.Format(CultureInfo.InvariantCulture, ";Application Name={0}", "PowerPivot Modeler");
			adomdConnection = new AdomdConnection(Corrections.ConditionallyCorrectConnectionString(ConnectionString));
			if (useServerSessionId)
			{
				adomdConnection.SessionID = ((Server)amoServer).SessionID;
			}
			adomdConnection.Open();
			valueCacheConnection = new AdomdConnection(Corrections.ConditionallyCorrectConnectionString(ConnectionString));
			valueCacheConnection.Open();
		}
		catch (AdomdConnectionException ex)
		{
			AdomdConnectionException ex2 = ex;
			throw new StorageException(StorageSRProxy.FailToConnectToServerExceptionMessage_Advanced(((Exception)(object)ex2).Message), (Exception)(object)ex2);
		}
		catch (AdomdException ex3)
		{
			AdomdException ex4 = ex3;
			throw new StorageException(StorageSR.FailedToCreateADOMDConnection(((Exception)(object)ex4).Message), (Exception)(object)ex4);
		}
	}

	public void PowerPivotFacade_ModelClosing(string ClosingWorkbookName)
	{
		if (string.CompareOrdinal(ClosingWorkbookName, WorkbookName) == 0)
		{
			if (adomdConnection != null && adomdConnection.State == ConnectionState.Open)
			{
				adomdConnection.Close();
			}
			if (valueCacheConnection != null && valueCacheConnection.State == ConnectionState.Open)
			{
				valueCacheConnection.Close();
			}
		}
	}

	private void ReconnectADOMDConnection()
	{
		//IL_0040: Expected O, but got Unknown
		//IL_0056: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		AdomdConnection val = adomdConnection;
		AdomdConnection val2 = valueCacheConnection;
		AdomdConnection val3;
		AdomdConnection val4;
		try
		{
			val3 = new AdomdConnection(Corrections.ConditionallyCorrectConnectionString(ConnectionString));
			val4 = new AdomdConnection(Corrections.ConditionallyCorrectConnectionString(ConnectionString));
			val3.Open();
			val4.Open();
		}
		catch (AdomdConnectionException ex)
		{
			AdomdConnectionException ex2 = ex;
			throw new StorageException(StorageSRProxy.FailToConnectToServerExceptionMessage_Advanced(((Exception)(object)ex2).Message), (Exception)(object)ex2);
		}
		catch (AdomdException ex3)
		{
			AdomdException ex4 = ex3;
			throw new StorageException(StorageSR.FailedToCreateADOMDConnection(((Exception)(object)ex4).Message), (Exception)(object)ex4);
		}
		try
		{
			((Component)(object)val).Dispose();
			((Component)(object)val2).Dispose();
		}
		catch
		{
		}
		adomdConnection = val3;
		valueCacheConnection = val4;
	}

	private void GetSchemaInformation(AdomdConnection connection, string requestType)
	{
		try
		{
			using (new GeminiAdomdCommand())
			{
				connection.GetSchemaDataSet(requestType, (AdomdRestrictionCollection)null);
			}
		}
		catch (Exception)
		{
		}
	}

	private DataSet GetSchemaDataSetInfo(string requestType, AdomdRestrictionCollection restrictions)
	{
		try
		{
			using (new GeminiAdomdCommand())
			{
				return ADOMDConnectionManager.GetSchemaDataSet(requestType, restrictions);
			}
		}
		catch (Exception)
		{
			return null;
		}
	}

	private DateTime GetMaxLastProcessed()
	{
		DateTime dateTime = GetDbLastModified();
		try
		{
			dateTime = GetCubeLastModified(dateTime);
			return GetDimensionLastModified(dateTime);
		}
		catch (Exception)
		{
			return dateTime;
		}
	}

	private DateTime GetDbLastModified()
	{
		DataSet schemaDataSetInfo = GetSchemaDataSetInfo("DBSCHEMA_CATALOGS", null);
		if (schemaDataSetInfo == null || schemaDataSetInfo.Tables.Count != 1)
		{
			return DateTime.Now;
		}
		DataTable dataTable = schemaDataSetInfo.Tables[0];
		foreach (DataRow row in dataTable.Rows)
		{
			if (row["DATE_MODIFIED"] is DateTime)
			{
				return (DateTime)row["DATE_MODIFIED"];
			}
		}
		return DateTime.Now;
	}

	private DateTime GetCubeLastModified(DateTime currentMax)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AdomdRestrictionCollection val = new AdomdRestrictionCollection();
		val.Add("CUBE_SOURCE", (object)"1");
		DataSet schemaDataSetInfo = GetSchemaDataSetInfo("MDSCHEMA_CUBES", val);
		if (schemaDataSetInfo == null || schemaDataSetInfo.Tables.Count != 1)
		{
			return currentMax;
		}
		DataTable dataTable = schemaDataSetInfo.Tables[0];
		if (dataTable.Rows.Count == 0)
		{
			return currentMax;
		}
		foreach (DataRow row in dataTable.Rows)
		{
			if (row["BASE_CUBE_NAME"] is DBNull)
			{
				currentMax = GetMaxDateTime(currentMax, (DateTime)row["LAST_DATA_UPDATE"]);
				currentMax = GetMaxDateTime(currentMax, (DateTime)row["LAST_SCHEMA_UPDATE"]);
			}
		}
		return currentMax;
	}

	private DateTime GetDimensionLastModified(DateTime currentMax)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AdomdRestrictionCollection val = new AdomdRestrictionCollection();
		val.Add("CUBE_SOURCE", (object)"2");
		DataSet schemaDataSetInfo = GetSchemaDataSetInfo("MDSCHEMA_CUBES", val);
		if (schemaDataSetInfo == null || schemaDataSetInfo.Tables.Count != 1)
		{
			return currentMax;
		}
		DataTable dataTable = schemaDataSetInfo.Tables[0];
		foreach (DataRow row in dataTable.Rows)
		{
			string text = row["CUBE_NAME"] as string;
			if (text.StartsWith("$", StringComparison.Ordinal))
			{
				text = text.Substring(1);
				if (row["LAST_DATA_UPDATE"] is DateTime)
				{
					DateTime newValue = (DateTime)row["LAST_DATA_UPDATE"];
					DateTime newValue2 = (DateTime)row["LAST_SCHEMA_UPDATE"];
					currentMax = GetMaxDateTime(currentMax, newValue);
					currentMax = GetMaxDateTime(currentMax, newValue2);
				}
			}
		}
		return currentMax;
	}

	private DateTime GetMaxDateTime(DateTime currentMax, DateTime newValue)
	{
		if (DateTime.Compare(newValue, currentMax) <= 0)
		{
			return currentMax;
		}
		return newValue;
	}

	private void CloseConnection()
	{
		CloseAMOConnection();
		try
		{
			if (adomdConnection != null)
			{
				((Component)(object)adomdConnection).Dispose();
			}
			if (valueCacheConnection != null)
			{
				((Component)(object)valueCacheConnection).Dispose();
			}
		}
		catch
		{
		}
	}

	private void CloseAMOConnection(bool force = false)
	{
		try
		{
			if (TabularServer != null)
			{
				((Component)(object)TabularServer).Dispose();
				TabularServer = null;
			}
			if (AMOServer != null)
			{
				StopGlobalTracing();
				if (!isAMOServerExternal && (isUpgrading || force))
				{
					((Server)AMOServer).Disconnect();
				}
				((Component)(object)AMOServer).Dispose();
			}
		}
		catch
		{
		}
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
				CloseConnection();
				if (amoServer != null)
				{
					((Component)(object)amoServer).Dispose();
				}
			}
			disposed = true;
		}
		catch (Exception)
		{
		}
	}
}
