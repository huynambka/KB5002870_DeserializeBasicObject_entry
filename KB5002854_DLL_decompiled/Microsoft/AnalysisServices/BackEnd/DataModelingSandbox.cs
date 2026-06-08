using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Windows;
using System.Xml;
using System.Xml.XPath;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.BackEnd.Telemetry;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Common.Diagnostics;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.RemoteAccessModule;
using Microsoft.SqlServer.Common;
using Microsoft.Win32;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingSandbox : IDisposable
{
	public enum OperationType
	{
		Commit,
		Delete,
		ProcessRecalc,
		Rename,
		Rollback,
		Update,
		UpdateFormula,
		Paste
	}

	public enum ActiveModelingState
	{
		None,
		ExternalModeling,
		PowerPivot,
		Both
	}

	public enum OperationCancellability
	{
		Cancellable,
		OnlyBefore,
		AlwaysExecute
	}

	private class BackgroundExecuteCaptureLogParameters
	{
		internal volatile string xmla;

		internal volatile XmlaResultCollection xmlaResults;

		internal volatile Exception exception;
	}

	[DataContract]
	[KnownType(typeof(KpiError))]
	internal class SerializedSandboxErrorCache
	{
		[DataMember]
		public DateTime LastProcessedTime { get; set; }

		[DataMember]
		public Dictionary<string, SandboxError> ErrorCacheDictionary { get; set; }
	}

	public class RelationshipDetectionStatus
	{
		public RelationshipAutoDetectBackgroundWorker.TaskStatus TaskStatus { get; set; }

		public int DetectedRelationshipsCount { get; set; }

		public List<Relationship> DetectedRelationships { get; set; }

		public RelationshipDetectionStatus()
		{
			TaskStatus = RelationshipAutoDetectBackgroundWorker.TaskStatus.DetectionInProgress;
			DetectedRelationshipsCount = 0;
			DetectedRelationships = new List<Relationship>();
		}
	}

	private const string versionLocationString = "130";

	private const string managedServerFile = "Microsoft Analysis Services\\AS OLEDB\\130\\msmgdsrv.dll";

	internal const string CLIENT_COMPAT_LEVEL = "ClientCompatibilityLevel";

	public const int Client_Compatibility_Level_O15 = 300;

	private const string BATCH_START = "<Batch xmlns='http://schemas.microsoft.com/analysisservices/2003/engine' Transaction='false'>";

	private const string BATCH_END = "</Batch>";

	private const string DISCOVER_OBJECT_MEMORY_USAGE = "DISCOVER_OBJECT_MEMORY_USAGE";

	private const string COLUMN_OBJECT_PATH = "OBJECT_PARENT_PATH";

	private const string COLUMN_OBJECT_MEMORY_SHRINKABLE = "OBJECT_MEMORY_SHRINKABLE";

	private const string COLUMN_OBJECT_MEMORY_NONSHRINKABLE = "OBJECT_MEMORY_NONSHRINKABLE";

	private const int INDEX_OBJECT_PATH = 0;

	private const int INDEX_OBJECT_MEMORY_SHRINKABLE = 2;

	private const int INDEX_OBJECT_MEMORY_NONSHRINKABLE = 3;

	private const string PowerPivotSettingsKey = "Software\\Microsoft\\Office\\16.0\\PowerPivot\\Settings";

	private const string PPCreateNewTabularModelForTestValue = "CreateNewTabularModelForTestValue";

	private const string PPForwardCompatibilityLevelValue = "ForwardCompatibilityLevel";

	public const long MAXIMUM_ALLOWED_MEMORY_USAGE = 4294967296L;

	public const int Compatibility_Level_Denali = 1100;

	public const int Compatibility_Level_O15 = 1103;

	public const int Compatibility_Level_O16 = 1200;

	public const string DefaultModelName = "Model";

	public const string KJ_CUBE_NAME = "Sandbox";

	public const string XPATH_ANNOTATIONS = "/engine:Alter/engine:ObjectDefinition/engine:Database/engine:Annotations";

	public const string XML_LOOKUP_ANNOTATION = "Annotation";

	public const string XML_LOOKUP_NAME = "Name";

	public const string XML_LOOKUP_VALUE = "Value";

	public const string XPATH_COMPATIBILITY = "/engine:Alter/engine:ObjectDefinition/engine:Database/ddl200:CompatibilityLevel";

	private const string ENGINE_200 = "ddl200";

	private const string ENGINE = "engine";

	private const string ENGINE_XMLNS = "http://schemas.microsoft.com/analysisservices/2003/engine";

	private const string ENGINE_200_XMLNS = "http://schemas.microsoft.com/analysisservices/2010/engine/200";

	private DataModelingSandboxImpl impl;

	private string name;

	private IDataModelingCompatibilityFilter filter;

	private IDataModelingTableCollection tableCollection;

	private Dictionary<string, DataModelingTable> tableCollectionCache;

	private DataModelingRoleCollection roleCollection;

	private RelationshipGraph relationshipGraph;

	private DataModelingDataSourceCollection dataSourceCollection;

	private CacheManager cacheManager;

	private DataModelingSandboxConnection sandboxConnection;

	private bool disposed;

	private string catalogName;

	private int forwardCompatibilityLevel = 1103;

	private SandboxErrorCache sandboxErrorCache;

	private SandboxValueCache sandboxValueCache;

	private int clientCompatLevel;

	private bool clientCompatLevelRequiresSaving;

	private int upgradeClientCompatLevel;

	private bool disableOutOfLineBinding;

	private object transactionSyncObject;

	private SandboxTransaction currentTransaction;

	private TransactionCancellability currentTransactionCancellable;

	private bool currentOperationCancellable;

	private bool engineOperationInProgress;

	private bool transactionImpactSuspended;

	public FixUpExpressions fixupExpressions;

	private static BackgroundEngineThread backgroundEngineThread;

	private EngineGate engineGate;

	private Dictionary<string, SqlSecureString> secureConnectionStringCollection;

	private Dictionary<string, SqlSecureString> secureImpersonationPasswords;

	private Dictionary<string, ExtendedAuthInfo> extendedAuthInfos;

	private string extendedProperties;

	private IDataModelingMeasureCollection measures;

	private DataModelingPerspectiveCollection perspectives;

	private SandboxNameValidators nameValidators;

	private DAXServices daxServices;

	private DataModelingCultureCollection cultures;

	private bool manualMode;

	private volatile bool dirty;

	private readonly bool xlServer;

	private SandboxTransactionImpact externalSandboxImpact;

	private HashSet<string> forceGenerateSecureConnectionString;

	private volatile SafeControlPlaceHolder safeControlPlaceHolder;

	private volatile RelationshipAutoDetectBackgroundWorker relationshipDetectionWorker;

	private bool ignoreExternalImpact;

	private static int nextGenCompatRequested;

	internal string currentXmla;

	internal SandboxTransactionImpact currentImpact;

	private object amoServerLock = new object();

	private ActiveModelingState currentModelActiveModelingState;

	internal static readonly char[] invalidChars;

	internal static readonly string invalidCharsForDataSource_UserFriendly;

	private static string[] PASSWORD_PARAMS;

	public bool IsAnythingInDataModelFiltered
	{
		get
		{
			if (filter != null)
			{
				return filter.IsAnythingInDataModelFiltered;
			}
			return false;
		}
	}

	public static int MajorBackendVersion => 1200;

	public static int MinorBackendVersion => 0;

	public int DatabaseMinorCompatibilityLevel => 0;

	public int DefaultXlDbCompatLevelAtStartup { get; private set; }

	public static bool IsCalledFromExcel { get; set; }

	public static string ApplicationVersion { get; set; }

	public bool IsDisposed => disposed;

	internal bool CurrentOperationCancellable
	{
		get
		{
			return currentOperationCancellable;
		}
		set
		{
			currentOperationCancellable = value;
		}
	}

	internal bool EngineOperationInProgress
	{
		get
		{
			return engineOperationInProgress;
		}
		set
		{
			engineOperationInProgress = value;
		}
	}

	public static string NextGenCompatRequestPath { get; set; }

	public static bool NextGenCompatRequested
	{
		get
		{
			if (nextGenCompatRequested == -1)
			{
				string nextGenCompatRequestPath = NextGenCompatRequestPath;
				string text = "NextGenClient";
				int num = 0;
				try
				{
					RegistryKey registryKey = null;
					if (!string.IsNullOrEmpty(nextGenCompatRequestPath))
					{
						registryKey = Registry.LocalMachine.OpenSubKey(nextGenCompatRequestPath);
						if (registryKey != null)
						{
							num = Convert.ToInt32(registryKey.GetValue(text), CultureInfo.InvariantCulture);
						}
					}
				}
				catch (Exception)
				{
				}
				nextGenCompatRequested = num;
			}
			return nextGenCompatRequested > 0;
		}
	}

	public static bool IsTabularMetadataEnabled => false;

	public static bool IsCreateNewTabularModelForTest
	{
		get
		{
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Office\\16.0\\PowerPivot\\Settings");
				if (registryKey != null)
				{
					int num = (int)registryKey.GetValue("CreateNewTabularModelForTestValue", 0);
					return num == 1;
				}
			}
			catch (Exception)
			{
			}
			return false;
		}
	}

	public int ForwardCompatibilityLevel
	{
		get
		{
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Office\\16.0\\PowerPivot\\Settings");
				if (registryKey != null)
				{
					return (int)registryKey.GetValue("ForwardCompatibilityLevel", forwardCompatibilityLevel);
				}
			}
			catch (Exception)
			{
			}
			return forwardCompatibilityLevel;
		}
		set
		{
			forwardCompatibilityLevel = value;
		}
	}

	public int MinorForwardCompatibilityLevel { get; set; }

	public bool Expose1200Features { get; set; }

	public string SandboxConnectionIdentifier => sandboxConnection.ConnectionIdentifier;

	public IExcelBackendOperations ExcelOperations { get; set; }

	public DataModelingSandboxImpl Impl => impl;

	public string Name => name;

	public DataModelingDataSourceCollection DataSources => dataSourceCollection;

	public IDataModelingCompatibilityFilter Filter => filter;

	public IDataModelingTableCollection Tables => tableCollection;

	public Dictionary<string, DataModelingTable> TablesCache => tableCollectionCache;

	public RelationshipGraph Relationships => relationshipGraph;

	public IDataModelingMeasureCollection Measures => measures;

	public DataModelingPerspectiveCollection Perspectives => perspectives;

	public SandboxNameValidators NameValidators => nameValidators;

	public DAXServices DAX => daxServices;

	public string ModelName => impl.ModelName;

	public bool IsEmpty => impl.IsEmpty;

	public DataModelingRoleCollection Roles => roleCollection;

	public AdomdConnection AdomdConnection => sandboxConnection.ADOMDConnection;

	public DataModelingSandboxConnection.AdomdConnectionManager AdomdConnectionManager => sandboxConnection.ADOMDConnectionManager;

	public string SessionID => ((Server)AMOServer).SessionID;

	public Server AMOServer => sandboxConnection.AMOServer;

	public DataModelingSandboxConnection SandboxConnection => sandboxConnection;

	public DataModelingCultureCollection Cultures => cultures;

	internal bool IsForTestConnection => sandboxConnection.IsForTestConnection;

	public string ConnectionString => sandboxConnection.ConnectionString;

	public string ServerName => ((NamedComponent)AMOServer).Name;

	public string DatabaseID => GetDatabaseID();

	public string DatabaseName => CatalogName;

	public string CatalogName
	{
		get
		{
			return catalogName;
		}
		private set
		{
			catalogName = value;
			sandboxConnection.CatalogName = value;
		}
	}

	internal CacheManager CacheManager => cacheManager;

	internal DateTime LastUpdatedTime => sandboxConnection.LastUpdatedTime;

	public SandboxErrorCache ErrorCache => sandboxErrorCache;

	public SandboxValueCache ValueCache => sandboxValueCache;

	public bool AllowExternalConnections => !xlServer;

	public bool IsXlServer => xlServer;

	public int DatabaseCompatibilityLevel => impl.DatabaseCompatibilityLevel;

	public bool ManualMode
	{
		get
		{
			return manualMode;
		}
		set
		{
			manualMode = value;
			sandboxValueCache.EvaluationsEnabled = !value;
		}
	}

	public bool DisableOutOfLineBinding
	{
		get
		{
			return disableOutOfLineBinding;
		}
		set
		{
			disableOutOfLineBinding = value;
		}
	}

	public static string CartridgePath { get; set; }

	public static bool IsCartridgePathLM { get; set; }

	public bool RealTimeMode
	{
		get
		{
			return impl.RealTimeMode;
		}
		set
		{
			impl.RealTimeMode = value;
		}
	}

	public bool IgnoreExternalImpact
	{
		get
		{
			return ignoreExternalImpact;
		}
		set
		{
			ignoreExternalImpact = value;
		}
	}

	public ServerMode ServerMode => ((Server)AMOServer).ServerMode;

	public IEnumerable<string> RefreshedTables
	{
		get
		{
			if (currentTransaction != null)
			{
				return currentTransaction.TablesRefreshedByExcel;
			}
			return null;
		}
		set
		{
			if (currentTransaction != null)
			{
				currentTransaction.TablesRefreshedByExcel = value;
			}
		}
	}

	public string RefreshedDataSource
	{
		get
		{
			if (currentTransaction == null)
			{
				return null;
			}
			return currentTransaction.DataSourceRefreshedByExcel;
		}
		set
		{
			if (currentTransaction != null)
			{
				currentTransaction.DataSourceRefreshedByExcel = value;
			}
		}
	}

	public bool IsTabularMetadata => impl.IsTabularMetadata;

	public int ClientCompatLevel
	{
		get
		{
			if (clientCompatLevel == 0)
			{
				clientCompatLevel = impl.GetClientCompatLevelFromDatabase(out clientCompatLevelRequiresSaving);
			}
			return clientCompatLevel;
		}
		set
		{
			impl.ApplyClientCompatLevel(value);
			clientCompatLevel = value;
		}
	}

	public DirectQueryMode DirectQueryMode => impl.DirectQueryMode;

	public SandboxTransaction CurrentTransaction => currentTransaction;

	internal ICancellable CurrentCancellable
	{
		set
		{
			if (currentTransaction != null)
			{
				currentTransaction.CurrentCancellable = value;
			}
		}
	}

	public XlTransactionImpact TransactionImpact => currentTransaction.Impact;

	public bool IsTransactionInProgress => currentTransaction != null;

	public DeferredUpdateSink DeferredUpdates => currentTransaction.DeferredUpdates;

	public object TransactionSyncObject => transactionSyncObject;

	internal bool SupportsNewRename => impl.SupportsNewRename;

	public bool FixupExpressions
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)fixupExpressions == 1;
		}
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			fixupExpressions = (FixUpExpressions)(value ? 1 : 2);
		}
	}

	public IAddinInterface AddinInterface { get; private set; }

	public event EventHandler<MetadataChangeEventArgs> MetadataRefreshed;

	public event EventHandler SandboxClosed;

	public event EventHandler SandboxOpened;

	public event EventHandler<OperationEventArgs> OperationStart;

	public event EventHandler<OperationEventArgs> OperationComplete;

	public event EventHandler<TransactionStartEventArgs> TransactionStart;

	public event EventHandler<TransactionCompleteEventArgs> TransactionComplete;

	public event EventHandler<TransactionFinishEventArgs> TransactionFinish;

	public event EventHandler Blocked
	{
		add
		{
			EngineGate obj = engineGate;
			obj.Blocked = (EventHandler)Delegate.Combine(obj.Blocked, value);
		}
		remove
		{
			EngineGate obj = engineGate;
			obj.Blocked = (EventHandler)Delegate.Remove(obj.Blocked, value);
		}
	}

	public event EventHandler Unblocked
	{
		add
		{
			EngineGate obj = engineGate;
			obj.Unblocked = (EventHandler)Delegate.Combine(obj.Unblocked, value);
		}
		remove
		{
			EngineGate obj = engineGate;
			obj.Unblocked = (EventHandler)Delegate.Remove(obj.Unblocked, value);
		}
	}

	public event EventHandler ReconnectComplete;

	static DataModelingSandbox()
	{
		backgroundEngineThread = BackgroundEngineThread.Instance;
		nextGenCompatRequested = -1;
		invalidChars = new char[15]
		{
			'/', '\\', ':', '*', '|', '?', '"', '(', ')', '[',
			']', '{', '}', '<', '>'
		};
		invalidCharsForDataSource_UserFriendly = string.Join(" ", invalidChars.Select((char c) => c.ToString()).ToArray());
		PASSWORD_PARAMS = new string[3] { "Password", "Jet OLEDB:Database Password", "Pwd" };
		AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;
		RemoteAccessModuleLoader.TryLoad();
	}

	private DataModelingSandbox(string name, DataModelingSandboxConnection sandboxConnectionInput)
	{
		((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).TraceAssert(!string.IsNullOrEmpty(name), "Sandbox name cannot be blank", new object[0]);
		((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).TraceAssert(sandboxConnectionInput != null, "You need to create sandbox connection object before loading sandbox", new object[0]);
		((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).Trace(TraceLevel.Info, "Initializing DataModelingSandbox: Name = [{0}]", new object[1] { name });
		this.name = name;
		sandboxConnection = sandboxConnectionInput;
		cacheManager = new CacheManager();
		sandboxErrorCache = new SandboxErrorCache(this);
		sandboxValueCache = new SandboxValueCache(this);
		transactionSyncObject = new object();
		engineGate = new EngineGate();
		secureConnectionStringCollection = new Dictionary<string, SqlSecureString>(StringComparer.OrdinalIgnoreCase);
		secureImpersonationPasswords = new Dictionary<string, SqlSecureString>(StringComparer.OrdinalIgnoreCase);
		daxServices = new DAXServices(this);
		disableOutOfLineBinding = false;
		sandboxConnection.ReconnectComplete += sandboxConnection_ReconnectCompleted;
		catalogName = sandboxConnection.CatalogName;
		externalSandboxImpact = new SandboxTransactionImpact(isExternal: true);
		extendedAuthInfos = new Dictionary<string, ExtendedAuthInfo>();
		forceGenerateSecureConnectionString = new HashSet<string>();
		safeControlPlaceHolder = new SafeControlPlaceHolder();
	}

	private IDataModelingCompatibilityFilter CreateCompatibilityFilter()
	{
		IDataModelingCompatibilityFilter result = null;
		int num = ForwardCompatibilityLevel;
		if (num > 0)
		{
			result = new DataModelingCompatibilityFilter(num);
		}
		return result;
	}

	public static DataModelingSandbox CreateInstance(string name, DataModelingSandboxConnection sandboxConnectionInput)
	{
		((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).Trace(TraceLevel.Info, "Creating DataModelingSandbox instance {0}", new object[1] { name });
		return new DataModelingSandbox(name, sandboxConnectionInput);
	}

	public static DataModelingSandbox CreateInstance(string name, DataModelingSandboxConnection sandboxConnectionInput, string catalogName)
	{
		DataModelingSandbox dataModelingSandbox = CreateInstance(name, sandboxConnectionInput);
		dataModelingSandbox.CatalogName = catalogName;
		return dataModelingSandbox;
	}

	internal DataModelingSandbox(string name, DataModelingSandboxConnection sandboxConnectionInput, bool xlServer, IAddinInterface addinInterface)
		: this(name, sandboxConnectionInput)
	{
		this.xlServer = xlServer;
		AddinInterface = addinInterface;
		upgradeClientCompatLevel = 300;
		DefaultXlDbCompatLevelAtStartup = 1103;
		sandboxConnectionInput.Sandbox = this;
		DataModelingSandboxManager.RegisterSandbox(sandboxConnectionInput.WorkbookFullName, this);
	}

	public static DataModelingSandbox CreateInstance(string name, DataModelingSandboxConnection sandboxConnectionInput, bool xlServer, IAddinInterface addinInterface)
	{
		return new DataModelingSandbox(name, sandboxConnectionInput, xlServer, addinInterface);
	}

	~DataModelingSandbox()
	{
		Dispose(disposing: false);
	}

	public bool IsExcelRefreshRunning()
	{
		if (currentTransaction != null)
		{
			if (currentTransaction.TablesRefreshedByExcel != null && currentTransaction.TablesRefreshedByExcel.Any())
			{
				return true;
			}
			if (currentTransaction.DataSourceRefreshedByExcel != null && currentTransaction.DataSourceRefreshedByExcel.Any())
			{
				return true;
			}
		}
		return false;
	}

	private static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
	{
		if (string.CompareOrdinal(args.Name, "msmgdsrv, Version=9.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91") == 0)
		{
			string assemblyFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft Analysis Services\\AS OLEDB\\130\\msmgdsrv.dll");
			try
			{
				return Assembly.LoadFrom(assemblyFile);
			}
			catch
			{
			}
		}
		return null;
	}

	public void Open()
	{
		Open(null, lightweight: false);
	}

	public void Open(string precachedErrors = null, bool lightweight = false)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using ITelemetryScope scope = TelemetryFacade.CreateTelemetryScope(getSandbox, "OpenDataModelingSandbox");
		TelemetryFacade.AddContextToTelemetryScope(() => this, "Lightweight", () => lightweight, scope, sensitive: false);
		((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).TraceAssert(sandboxConnection != null, "You first have to create the sandbox connection before opening sandbox", new object[0]);
		filter = CreateCompatibilityFilter();
		CreateSandboxImpl();
		impl.PrepareDatabase(xlServer);
		tableCollection = impl.InstantiateTableCollection();
		tableCollectionCache = new Dictionary<string, DataModelingTable>();
		foreach (DataModelingTable item in tableCollection)
		{
			tableCollectionCache.Add(item.Name, item);
		}
		roleCollection = DataModelingRoleCollection.CreateInstance(this);
		CreateRelationshipGraph();
		measures = impl.InstantiateMeasureCollection();
		dataSourceCollection = new DataModelingDataSourceCollection(this);
		foreach (DataModelingMeasure measure in Measures)
		{
			if (measure is DataModelingKpi { GoalType: KpiGoalType.Measure } dataModelingKpi && string.IsNullOrEmpty(dataModelingKpi.GoalMeasure.TableName))
			{
				dataModelingKpi.GoalMeasure.SetTableName(Measures[dataModelingKpi.GoalMeasure.MeasureName].Table);
			}
		}
		perspectives = DataModelingPerspectiveCollection.CreatePerspectiveCollection(this);
		nameValidators = new SandboxNameValidators(this);
		cultures = DataModelingCultureCollection.CreateInstance(this);
		if (!lightweight)
		{
			Dictionary<string, SandboxError> dictionary = null;
			if (!string.IsNullOrEmpty(precachedErrors))
			{
				dictionary = impl.DeserializeErrors(precachedErrors);
			}
			if (dictionary != null)
			{
				ErrorCache.SetWarningDictionary(dictionary);
			}
			else
			{
				using ITelemetryScope scope2 = TelemetryFacade.CreateTelemetryScope(() => this, "OpenDataModelingSandboxQueryWarnings");
				impl.QueryWarnings();
				TelemetryFacade.AddContextToTelemetryScope(() => this, "WarningsCount", () => ErrorCache.GetWarningDictionary().Count, scope2, sensitive: false);
			}
		}
		ForwardCompatibility.ItemsHaveBeenHidden = filter != null && filter.IsAnythingInDataModelFiltered;
		impl.OnOpen();
		if (this.SandboxOpened != null)
		{
			this.SandboxOpened(this, EventArgs.Empty);
		}
	}

	public void DetectRelationships(string[] dimensionTablesNames, string[] measureGroupTablesNames, Action<RelationshipDetectionStatus> onProgressChanged, bool createRelationships)
	{
		_ = safeControlPlaceHolder.Handle;
		if (relationshipDetectionWorker != null)
		{
			throw new InvalidOperationException("Cannot start Automatic Relationship Detection; Detection is already in progress.");
		}
		relationshipDetectionWorker = new RelationshipAutoDetectBackgroundWorker(dimensionTablesNames, measureGroupTablesNames, this, createRelationships);
		relationshipDetectionWorker.ProgressChanged += delegate(object _, ProgressChangedEventArgs e)
		{
			safeControlPlaceHolder.InvokeIfRequired(delegate
			{
				RelationshipAutoDetectBackgroundWorker.TaskStatus taskStatus = (RelationshipAutoDetectBackgroundWorker.TaskStatus)e.UserState;
				RelationshipDetectionStatus relationshipDetectionStatus = new RelationshipDetectionStatus
				{
					TaskStatus = taskStatus
				};
				switch (taskStatus)
				{
				case RelationshipAutoDetectBackgroundWorker.TaskStatus.DetectionCompleted:
				{
					RelationshipDetectionCompletedEventArgs e3 = (RelationshipDetectionCompletedEventArgs)e;
					relationshipDetectionStatus.DetectedRelationshipsCount = e3.DetectedRelationships.Count;
					relationshipDetectionStatus.DetectedRelationships = e3.DetectedRelationships;
					break;
				}
				case RelationshipAutoDetectBackgroundWorker.TaskStatus.CreationCompleted:
				{
					RelationshipCreationCompletedEventArgs e2 = (RelationshipCreationCompletedEventArgs)e;
					relationshipDetectionStatus.DetectedRelationshipsCount = e2.CreatedRelationships.Count;
					relationshipDetectionStatus.DetectedRelationships = e2.CreatedRelationships;
					break;
				}
				}
				onProgressChanged(relationshipDetectionStatus);
			});
		};
		relationshipDetectionWorker.RunWorkerCompleted += delegate
		{
			relationshipDetectionWorker.Dispose();
			relationshipDetectionWorker = null;
		};
		relationshipDetectionWorker.RunWorkerAsync();
	}

	public void DetectRelationships(string[] dimensionTablesNames, string[] measureGroupTablesNames, int millisecondsTimeout = -1)
	{
		AutoResetEvent resetEvent = new AutoResetEvent(initialState: false);
		relationshipDetectionWorker = new RelationshipAutoDetectBackgroundWorker(dimensionTablesNames, measureGroupTablesNames, this);
		relationshipDetectionWorker.RunWorkerCompleted += delegate
		{
			relationshipDetectionWorker.Dispose();
			relationshipDetectionWorker = null;
			resetEvent.Set();
		};
		relationshipDetectionWorker.RunWorkerAsync();
		resetEvent.WaitOne(millisecondsTimeout);
	}

	public void CancelRelationshipDetection()
	{
		if (relationshipDetectionWorker != null)
		{
			relationshipDetectionWorker.RelationshipDetectionArgs.Cancel();
		}
	}

	public SandboxVersion GetVersion()
	{
		string sandboxVersionAnnotation = impl.GetSandboxVersionAnnotation();
		if (sandboxVersionAnnotation == null)
		{
			return SandboxVersion.SQL10_Kilimanjaro;
		}
		try
		{
			return (SandboxVersion)Enum.Parse(typeof(SandboxVersion), sandboxVersionAnnotation);
		}
		catch (ArgumentException)
		{
			return SandboxVersion.Unsupported;
		}
	}

	public int GetUpgradeClientCompatLevel()
	{
		if (upgradeClientCompatLevel == 0)
		{
			return ClientCompatLevel;
		}
		return upgradeClientCompatLevel;
	}

	public static int GetClientCompatLevelForDbCompatLevel(int dbCompatLevel)
	{
		((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).Trace(TraceLevel.Info, "GetClientCompatLevelForDbCompatLevel: DbCompatibilityLevel {0}", new object[1] { dbCompatLevel.ToString(CultureInfo.InvariantCulture) });
		switch (dbCompatLevel)
		{
		case 1200:
			return 400;
		case 1103:
			return 300;
		case 1100:
			return 200;
		case 1050:
			return 100;
		default:
			((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).TraceAssert(false, "DbCompatibilityLevel is unrecognized: " + dbCompatLevel.ToString(CultureInfo.InvariantCulture), new object[0]);
			return -1;
		}
	}

	public static int GetDbCompatLevelForClientCompatLevel(int clientCompatLevel)
	{
		((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).Trace(TraceLevel.Info, "GetDbCompatLevelForClientCompatLevel: clientCompatLevel {0}", new object[1] { clientCompatLevel.ToString(CultureInfo.InvariantCulture) });
		switch (clientCompatLevel)
		{
		case 400:
			return 1200;
		case 300:
			return 1103;
		case 200:
			return 1100;
		case 100:
			return 1050;
		default:
			((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).TraceAssert(false, "DbCompatibilityLevel is unrecognized: " + clientCompatLevel.ToString(CultureInfo.InvariantCulture), new object[0]);
			return -1;
		}
	}

	internal static int GetClientCompatLevelFromDatabase(Database database)
	{
		bool requiresSaving;
		return GetClientCompatLevelFromDatabase(database, out requiresSaving);
	}

	internal static int GetClientCompatLevelFromDatabase(Database database, out bool requiresSaving)
	{
		requiresSaving = false;
		int compatibilityLevel = ((Database)database).CompatibilityLevel;
		string compatLevelStr = null;
		string versionSandbox = null;
		if (((ModelComponent)database).Annotations.Contains("SandboxVersion"))
		{
			versionSandbox = ((ModelComponent)database).Annotations.GetText("SandboxVersion");
		}
		if (((ModelComponent)database).Annotations.Contains("ClientCompatibilityLevel"))
		{
			compatLevelStr = ((ModelComponent)database).Annotations.GetText("ClientCompatibilityLevel");
		}
		return ComputeClientCompatibility(compatLevelStr, versionSandbox, compatibilityLevel, out requiresSaving);
	}

	internal static int GetClientCompatLevelFromBimFile(string xmlFilePath)
	{
		string compatLevelStr = null;
		string databaseCompatibility = null;
		string version = null;
		int num = -1;
		GetInputsToClientCompatibility(xmlFilePath, out compatLevelStr, out version, out databaseCompatibility);
		num = int.Parse(databaseCompatibility, CultureInfo.InvariantCulture);
		bool requiresSaving = false;
		return ComputeClientCompatibility(compatLevelStr, version, num, out requiresSaving);
	}

	private static void GetInputsToClientCompatibility(string xmlFilePath, out string compatLevelStr, out string version, out string databaseCompatibility)
	{
		compatLevelStr = null;
		version = null;
		databaseCompatibility = null;
		XPathDocument xPathDocument = new XPathDocument(xmlFilePath);
		XPathNavigator xPathNavigator = xPathDocument.CreateNavigator();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xPathNavigator.NameTable);
		xmlNamespaceManager.AddNamespace("ddl200", "http://schemas.microsoft.com/analysisservices/2010/engine/200");
		xmlNamespaceManager.AddNamespace("engine", "http://schemas.microsoft.com/analysisservices/2003/engine");
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("/engine:Alter/engine:ObjectDefinition/engine:Database/ddl200:CompatibilityLevel", xmlNamespaceManager);
		XPathNavigator databaseAnnotations = xPathNavigator.SelectSingleNode("/engine:Alter/engine:ObjectDefinition/engine:Database/engine:Annotations", xmlNamespaceManager);
		if (xPathNavigator2 != null)
		{
			databaseCompatibility = xPathNavigator2.InnerXml;
		}
		else
		{
			databaseCompatibility = 1050.ToString(CultureInfo.InvariantCulture);
		}
		TryGetDBVersionFromAnnotations(databaseAnnotations, out version, out compatLevelStr);
	}

	internal static int ComputeClientCompatibility(string compatLevelStr, string versionSandbox, int databaseCompatibilityLevel, out bool requiresSaving)
	{
		requiresSaving = false;
		int result = -1;
		if (compatLevelStr != null && !int.TryParse(compatLevelStr, out result))
		{
			return -1;
		}
		if (compatLevelStr == null)
		{
			if (versionSandbox == null)
			{
				return databaseCompatibilityLevel switch
				{
					1050 => 100, 
					1100 => 200, 
					1103 => 300, 
					1200 => 400, 
					_ => -1, 
				};
			}
			SandboxVersion sandboxVersion = SandboxVersion.None;
			try
			{
				switch ((SandboxVersion)Enum.Parse(typeof(SandboxVersion), versionSandbox))
				{
				case SandboxVersion.SQL11_O15:
					return 300;
				case SandboxVersion.SQL11_Denali:
					switch (databaseCompatibilityLevel)
					{
					case 1100:
						return 200;
					case 1103:
						requiresSaving = true;
						return 300;
					case 1200:
						requiresSaving = true;
						return 400;
					default:
						return -1;
					}
				case SandboxVersion.SQL10_Kilimanjaro:
					return 100;
				case SandboxVersion.SQL15:
					return 400;
				default:
					return -1;
				}
			}
			catch (ArgumentException)
			{
				return -1;
			}
		}
		return result;
	}

	internal static void SetClientCompatLevelToDatabase(Database database, int newCompatLevel)
	{
		if (newCompatLevel <= 0)
		{
			return;
		}
		switch (newCompatLevel)
		{
		case 100:
			return;
		case 200:
			((Database)database).CompatibilityLevel = 1100;
			if (((ModelComponent)database).Annotations.Contains("ClientCompatibilityLevel"))
			{
				((ModelComponent)database).Annotations.Remove("ClientCompatibilityLevel");
			}
			if (((ModelComponent)database).Annotations.Contains("SandboxVersion"))
			{
				((ModelComponent)database).Annotations.Remove("SandboxVersion");
			}
			((ModelComponent)database).Annotations.Add("SandboxVersion", SandboxVersion.SQL11_Denali.ToString());
			break;
		}
		if (newCompatLevel < 300)
		{
			return;
		}
		if (newCompatLevel == 300)
		{
			if (((Database)database).CompatibilityLevel < 1103)
			{
				((Database)database).CompatibilityLevel = 1103;
			}
		}
		else if (newCompatLevel == 400)
		{
			if (((Database)database).CompatibilityLevel < 1200)
			{
				((Database)database).CompatibilityLevel = 1200;
			}
		}
		else if (newCompatLevel >= 400 && ((Database)database).CompatibilityLevel < 1200)
		{
			((Database)database).CompatibilityLevel = 1200;
		}
		if (((ModelComponent)database).Annotations.Contains("ClientCompatibilityLevel"))
		{
			((ModelComponent)database).Annotations.Remove("ClientCompatibilityLevel");
		}
		if (newCompatLevel < 400)
		{
			((ModelComponent)database).Annotations.Add("ClientCompatibilityLevel", newCompatLevel.ToString(CultureInfo.InvariantCulture));
		}
		if (((ModelComponent)database).Annotations.Contains("SandboxVersion"))
		{
			((ModelComponent)database).Annotations.Remove("SandboxVersion");
		}
	}

	public void SaveCompatLevelIfNeeded()
	{
		if (clientCompatLevelRequiresSaving)
		{
			ClientCompatLevel = clientCompatLevel;
		}
	}

	public void Close()
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "CloseDataModelingSandbox"))
		{
			if (this.SandboxClosed != null)
			{
				this.SandboxClosed(this, EventArgs.Empty);
			}
			if (impl != null)
			{
				impl.OnClose();
			}
			relationshipGraph = null;
			tableCollection = null;
			tableCollectionCache = null;
			if (dataSourceCollection != null)
			{
				dataSourceCollection.Dispose();
				dataSourceCollection = null;
			}
		}
	}

	public void Reconnect()
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "ReconnectDataModelingSandbox"))
		{
			using (GetEngineLock())
			{
				Close();
				Open();
			}
		}
	}

	public void Create()
	{
		int num = 300;
		if (NextGenCompatRequested)
		{
			num = 400;
		}
		Create(num);
	}

	public void Create(int clientCompatLevel)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "CreateDataModelingSandbox"))
		{
			filter = null;
			CreateDatabase(clientCompatLevel);
			tableCollection = impl.InstantiateTableCollection();
			CreateRelationshipGraph();
			measures = impl.InstantiateMeasureCollection();
			dataSourceCollection = new DataModelingDataSourceCollection(this);
			perspectives = DataModelingPerspectiveCollection.CreatePerspectiveCollection(this);
			nameValidators = new SandboxNameValidators(this);
		}
	}

	public bool IsCatalogExists()
	{
		return ((NamedComponentCollection)AMOServer.Databases).ContainsName(CatalogName);
	}

	public IDatabaseModel GetDataModelingCube()
	{
		return impl.GetDataModelingCube();
	}

	internal void ScheduleCubeUpdate()
	{
		impl.ScheduleCubeUpdate();
	}

	internal void ScheduleDatabaseUpdate()
	{
		impl.ScheduleDatabaseUpdate();
	}

	public void FullRefresh()
	{
		RefreshDatabase();
		Refresh();
	}

	public void Refresh(bool refreshMeasures)
	{
		tableCollection.Refresh();
		dataSourceCollection.Refresh();
		CreateRelationshipGraph();
		RefreshCultures();
		if (refreshMeasures)
		{
			RefreshMeasures();
		}
		perspectives = DataModelingPerspectiveCollection.CreatePerspectiveCollection(this);
		nameValidators = new SandboxNameValidators(this);
	}

	public void Refresh()
	{
		Refresh(refreshMeasures: true);
	}

	public void RefreshTable()
	{
		tableCollection.Refresh();
	}

	public void RefreshCultures()
	{
		if (Cultures != null)
		{
			Cultures.Refresh();
		}
	}

	public void RefreshRoles()
	{
		if (Roles != null)
		{
			Roles.Refresh();
		}
	}

	internal void BeginImpactToTablesAnalyser()
	{
		impl.BeginImpactToTablesAnalyser();
	}

	internal IEnumerable<string> EndImpactToTablesAnalyser(bool refreshAffectedDimensions)
	{
		return impl.EndImpactToTablesAnalyser(refreshAffectedDimensions);
	}

	public void CancelSession()
	{
		try
		{
			((Server)AMOServer).CancelCommand();
		}
		catch (ArgumentException)
		{
		}
		catch (Exception)
		{
		}
	}

	public IDataStorage GetStorageObject(DataSourceType dataSourceType)
	{
		return new RelationalDataStorage(dataSourceType);
	}

	public static IDataStorage GetStorageObject(DataSourceType dataSourceType, DataModelingSandbox sandbox)
	{
		return new RelationalDataStorage(dataSourceType, sandbox);
	}

	public bool IsValidConnectionName(string connectionName)
	{
		return impl.IsValidConnectionName(connectionName);
	}

	public bool IsConnectionNameExists(string connectionName)
	{
		return impl.IsConnectionNameExists(connectionName);
	}

	public string GetValidTableName(string tableName)
	{
		return impl.GetValidTableName(tableName);
	}

	public bool IsTableNameExists(string tableName)
	{
		return impl.IsTableNameExists(tableName);
	}

	public DataModelingDataSource PrepareForImport(IDataStorage dataStorage)
	{
		try
		{
			DataModelingDataSource dataModelingDataSource = dataSourceCollection[dataStorage.DataSourceConnection.ConnectionName];
			if (dataModelingDataSource == null)
			{
				dataModelingDataSource = CreateDataSource(dataStorage.DataSourceConnection);
			}
			else
			{
				dataModelingDataSource.UpdateDataSourceInformation(dataStorage.DataSourceConnection);
			}
			return dataModelingDataSource;
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	public void GetImportObject(DataModelingDataSource ds, out IDatabaseModel model)
	{
		impl.GetImportObject(ds, out model);
	}

	public void GetImportObject(string dataSourceId, out IDatabaseModel model, out DataModelingDataSource ds)
	{
		ds = DataSources.GetDataSourceByID(dataSourceId);
		GetImportObject(ds, out model);
	}

	public DataModelingTable ImportOneTable(IDatabaseModel model, DataModelingDataSource dataSource, IDataTable relationalDataTable, bool createODataAnnotations = false)
	{
		string text = model.ImportTable(dataSource, relationalDataTable, createODataAnnotations);
		Refresh();
		return Tables[text];
	}

	public string CreateCalculatedTable(string tableName, string description, string query)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "CreateCalculatedTable"))
		{
			try
			{
				using CalculatedTableUtil calculatedTableUtil = CalculatedTableUtil.CreateInstance(this);
				string text = calculatedTableUtil.CreateTable(tableName, description, query);
				RegisterImpactCreate(new ObjectPath(new string[2] { "Tables", text }));
				return text;
			}
			catch (Exception ex)
			{
				throw new StorageException(ex.Message, ex);
			}
		}
	}

	public void UpdateCalculatedTableQuery(string tableName, string query)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "UpdateCalculatedTableQuery"))
		{
			try
			{
				using CalculatedTableUtil calculatedTableUtil = CalculatedTableUtil.CreateInstance(this);
				calculatedTableUtil.UpdateCalcTableQuery(tableName, query);
				RegisterImpactUpdate(new ObjectPath(new string[3] { "Tables", tableName, "Formula" }));
			}
			catch (Exception ex)
			{
				throw new StorageException(ex.Message, ex);
			}
		}
	}

	internal void ProcessOneTable(IDatabaseModel model, IDataTable relationalDataTable, string databaseID, string dataSourceID)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "ProcessOneTable"))
		{
			try
			{
				OutOfLineBindingData outOfLineBindingData = GetOutOfLineBindingData(dataSourceID, isForTestConnection: false);
				model.ProcessTable(relationalDataTable, dataSourceID, outOfLineBindingData);
			}
			catch (Exception ex)
			{
				throw new StorageException(ex.Message, ex);
			}
		}
	}

	public void ProcessOneTable(IDatabaseModel model, DataModelingDataSource dataSource, IDataTable relationalDataTable)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "ProcessOneTable"))
		{
			try
			{
				OutOfLineBindingData outOfLineBindingData = GetOutOfLineBindingData(dataSource.ID, isForTestConnection: false);
				model.ProcessTable(relationalDataTable, dataSource.ID, outOfLineBindingData);
			}
			catch (Exception ex)
			{
				throw new StorageException(ex.Message, ex);
			}
		}
	}

	public DataModelingColumn CreateCalculatedColumn(string tableName, string columnName, string expression, bool isHidden, string sortByColumnName)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using ITelemetryScope scope = TelemetryFacade.CreateTelemetryScope(getSandbox, "CreateCalculatedColumn");
		TelemetryFacade.AddContextToTelemetryScope(() => this, "IsHidden", () => isHidden, scope, sensitive: false);
		DataModelingTable dataModelingTable;
		if (string.IsNullOrEmpty(tableName) || (dataModelingTable = Tables[tableName]) == null)
		{
			throw new ArgumentException("tableName argument is invalid (either null or table not found)");
		}
		if (string.IsNullOrEmpty(columnName))
		{
			throw new ArgumentException("columnName argument is invalid (either null empty)");
		}
		if (string.IsNullOrEmpty(expression))
		{
			throw new ArgumentException("expression argument is invalid (either null empty)");
		}
		DataModelingColumn dataModelingColumn = null;
		if (!string.IsNullOrEmpty(sortByColumnName))
		{
			dataModelingColumn = dataModelingTable.Columns[sortByColumnName];
			if (dataModelingColumn == null)
			{
				throw new ArgumentException("sortByColumnName argument is invalid - column was not found)");
			}
		}
		List<int> list = new List<int>(1);
		list.Add(-1);
		List<string> list2 = new List<string>(1);
		list2.Add(columnName);
		List<string> list3 = new List<string>(1);
		list3.Add(expression);
		IList<string> list4 = dataModelingTable.TableDataView.ChangeFormulas(list, list2, list3, suspendImpact: true);
		DataModelingColumn dataModelingColumn2;
		if (list4.Count != 1 || (dataModelingColumn2 = dataModelingTable.Columns[list4[0]]) == null)
		{
			throw new Exception("Unexpected: failed to create column");
		}
		try
		{
			SuspendImpact();
			dataModelingColumn2.IsPrivate = isHidden;
			if (dataModelingColumn != null)
			{
				dataModelingColumn2.SetOrderByColumn(dataModelingColumn, SandboxUpdateOptions.Default);
			}
		}
		finally
		{
			ResumeImpact();
		}
		return dataModelingColumn2;
	}

	public void RollBackImport(IDatabaseModel model, List<string> rollbackList)
	{
		impl.RollBackImport(model, rollbackList);
	}

	public Trace AddTrace()
	{
		if (((ModelComponentCollection)AMOServer.Traces).Count != 0)
		{
			((ModelComponentCollection)AMOServer.Traces).Clear();
		}
		return AMOServer.Traces.Add();
	}

	private string BuildSortByColumnQuery(DataModelingColumn targetColumn, DataModelingColumn sourceColumn)
	{
		return string.Format(CultureInfo.InvariantCulture, "Evaluate row(\"ValidSortBy\", CountRows(Summarize('{0}', [{1}], [{2}])) = CountRows(Distinct('{0}'[{1}])))", targetColumn.Table.Name, targetColumn.Name, sourceColumn.Name);
	}

	internal bool IsSortByAllowed(DataModelingColumn targetColumn, DataModelingColumn sourceColumn)
	{
		using (new GeminiAdomdCommand())
		{
			try
			{
				AdomdDataReader val = AdomdConnectionManager.ExecuteReader(BuildSortByColumnQuery(targetColumn, sourceColumn));
				try
				{
					val.Read();
					return val.GetBoolean(0);
				}
				catch (AdomdErrorResponseException)
				{
					return false;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (AdomdConnectionException)
			{
				return false;
			}
		}
	}

	public long GetRowCount(string tableName)
	{
		//IL_0048: Expected O, but got Unknown
		string commandText = string.Format(CultureInfo.InvariantCulture, "EVALUATE ROW( \"Result\", COUNTROWS('{0}'))", tableName);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		using (new GeminiAdomdCommand())
		{
			try
			{
				AdomdConnectionManager.Fill(commandText, dataTable);
			}
			catch (AdomdException ex)
			{
				AdomdException ex2 = ex;
				throw new StorageException(((Exception)(object)ex2).Message, (Exception)(object)ex2);
			}
		}
		object obj = dataTable.Rows[0][0];
		if (obj == null || obj.GetType() == typeof(DBNull))
		{
			return 0L;
		}
		return Convert.ToInt64(obj, CultureInfo.InvariantCulture);
	}

	public string GetAnnotation(string name)
	{
		return impl.GetAnnotation(name);
	}

	public XmlElement GetAnnotationAsXmlElement(string name)
	{
		return impl.GetAnnotationAsXmlElement(name);
	}

	public ReadOnlyCollection<DataModelingTable> GetTablesAssociatedWithDataSource(string dataSourceID)
	{
		return impl.GetTablesAssociatedWithDataSource(dataSourceID);
	}

	public string GetDatabaseID()
	{
		return impl.GetDatabaseID();
	}

	public DataModelingDataSource GetDataSource(DataModelingTable table)
	{
		string dataSourceID = GetDataSourceID(table);
		if (!string.IsNullOrEmpty(dataSourceID))
		{
			return dataSourceCollection.GetDataSourceByID(dataSourceID);
		}
		return null;
	}

	internal string GetDataSourceID(DataModelingTable table)
	{
		return impl.GetDataSourceID(table);
	}

	public bool DeleteDataSource(string dataSourceID)
	{
		return impl.DeleteDataSource(dataSourceID);
	}

	public bool DeleteDataSource(string dataSourceID, SandboxUpdateOptions updateOptions)
	{
		return DeleteDataSource(dataSourceID);
	}

	internal string GetConnectionString(string dataSourceID)
	{
		DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceID);
		return GetConnectionString(dataSourceByID);
	}

	internal bool GetSecureConnectionString(string dataSourceID, out SqlSecureString secureConnString)
	{
		return secureConnectionStringCollection.TryGetValue(dataSourceID, out secureConnString);
	}

	public string GetConnectionString(DataModelingDataSource ds)
	{
		if (secureConnectionStringCollection.TryGetValue(ds.ID, out var value))
		{
			return Convert.ToString(value, CultureInfo.InvariantCulture);
		}
		return ds.ConnectionString;
	}

	public ImpersonationInfo GetImpersonationInfo(string dataSourceID)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		ImpersonationInfo val = new ImpersonationInfo((ImpersonationMode)3);
		impl.GetImpersonationInfo(dataSourceID, val);
		if ((int)val.ImpersonationMode == 4 && secureImpersonationPasswords.ContainsKey(dataSourceID))
		{
			val.Password = ((object)secureImpersonationPasswords[dataSourceID]).ToString();
		}
		return val;
	}

	public string GetDataSourceName(string dataSourceID)
	{
		DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceID);
		return dataSourceByID.Name;
	}

	public string GetDataSourceType(string dataSourceID)
	{
		DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceID);
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(dataSourceByID.ConnectionString);
		if (connectionStringBuilder.ContainsParameter("Provider"))
		{
			string text = connectionStringBuilder["Provider"];
			if (text.StartsWith("MSOLAP", StringComparison.OrdinalIgnoreCase))
			{
				return "OlapDataSource";
			}
		}
		return "RelationalDataSource";
	}

	internal string GetDataSourceID(string tableID)
	{
		DataModelingTable tableByID = Tables.GetTableByID(tableID);
		return GetDataSourceID(tableByID);
	}

	internal void AddTableDataSourceModifiedAnnotation(string tableId)
	{
		string dataSourceID = GetDataSourceID(tableId);
		if (!string.IsNullOrEmpty(dataSourceID))
		{
			AddDataSourceModifiedAnnotation(dataSourceID);
		}
	}

	internal void AddDataSourceModifiedAnnotation(DataModelingDataSource dataSource)
	{
		dataSource.SetIsModifiedInPP();
	}

	internal void AddDataSourceModifiedAnnotation(string dataSourceId)
	{
		DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceId);
		AddDataSourceModifiedAnnotation(dataSourceByID);
	}

	public void UpdateConnectionString(SqlSecureString connectionString, DataModelingDataSource dataSource, SandboxUpdateOptions updateOptions)
	{
		Util.Verify(updateOptions == SandboxUpdateOptions.DeferredUpdate, "Calling this method with SandboxUpdateOptions.Default is not supported");
		impl.UpdateConnectionStringForExcel(dataSource, connectionString);
	}

	public void UpdateConnectionString(SqlSecureString connectionString, string dataSourceID, string oldSourceName, string newSourceName, string annotationValue, string customParamsValue, string providerName)
	{
		impl.UpdateConnectionString(connectionString, dataSourceID, oldSourceName, newSourceName, annotationValue, customParamsValue, providerName);
	}

	public void UpdateConnectionString(SqlSecureString connectionString, string dataSourceID, string oldSourceName, string newSourceName, string providerName)
	{
		UpdateConnectionString(connectionString, dataSourceID, oldSourceName, newSourceName, string.Empty, string.Empty, providerName);
	}

	public void UpdateConnectionImpersonation(string dataSourceID, ImpersonationInfo impersonationInfo, bool updateDataSource)
	{
		DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceID);
		try
		{
			dataSourceByID.SetImpersonationInfo(impersonationInfo);
			secureImpersonationPasswords[dataSourceID] = SqlSecureString.op_Implicit(impersonationInfo.Password);
			if (updateDataSource)
			{
				dataSourceByID.Update();
			}
			AddDataSourceModifiedAnnotation(dataSourceID);
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	public void UpdateConnectionString(SqlSecureString connectionString, string dataSourceID)
	{
		string managedProviderName = GetManagedProviderName(dataSourceID);
		UpdateConnectionString(connectionString, dataSourceID, managedProviderName);
	}

	public void UpdateConnectionString(SqlSecureString connectionString, string dataSourceID, string providerName)
	{
		DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceID);
		if (dataSourceByID == null)
		{
			throw new StorageException("Data Source is not found");
		}
		try
		{
			connectionString = StripPassword(dataSourceID, connectionString);
			dataSourceByID.ConnectionString = Convert.ToString(connectionString, CultureInfo.InvariantCulture);
			if (string.IsNullOrEmpty(providerName))
			{
				providerName = null;
			}
			dataSourceByID.ManagedProvider = providerName;
			dataSourceByID.Update();
			AddDataSourceModifiedAnnotation(dataSourceID);
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	public string GetManagedProviderName(string dataSourceID)
	{
		DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceID);
		return dataSourceByID.ManagedProvider;
	}

	public string GetAnnotationFromDataSource(string dataSourceID)
	{
		DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceID);
		if (dataSourceByID == null)
		{
			return string.Empty;
		}
		return GetAnnotationFromDataSource(dataSourceByID);
	}

	public static string GetAnnotationFromDataSource(DataModelingDataSource dataSource)
	{
		string annotation = dataSource.GetAnnotation("ConnectionEditUISource");
		if (annotation != null)
		{
			return annotation;
		}
		return string.Empty;
	}

	public static string GetAnnotationFromDataSource(DataSource ds)
	{
		if (((ModelComponent)ds).Annotations.Contains("ConnectionEditUISource"))
		{
			return ((ModelComponent)ds).Annotations.GetText("ConnectionEditUISource");
		}
		return string.Empty;
	}

	public string GetCustomParametersFromDataSource(string dataSourceID)
	{
		DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceID);
		string text = null;
		if (dataSourceByID != null)
		{
			text = dataSourceByID.GetAnnotation("CustomParameters");
		}
		if (text == null)
		{
			return string.Empty;
		}
		return text;
	}

	public string GetSourceTableName(string tableID)
	{
		Util.DebugVerify(!string.IsNullOrEmpty(tableID), "Table ID cannot be null");
		Util.DebugVerify(Tables.ContainsID(tableID), "Table is not found in sandbox.");
		DataModelingTable tableByID = Tables.GetTableByID(tableID);
		return tableByID.SourceTableName;
	}

	public string GetSourceQueryDefinition(string tableID)
	{
		return impl.GetSourceQueryDefinition(tableID);
	}

	public string GetLastProcessedTime(string tableID, bool skipRefresh)
	{
		return impl.GetLastProcessedTime(tableID, skipRefresh);
	}

	public string GetTableIDFromName(string tableName)
	{
		return impl.GetTableIDFromName(tableName);
	}

	public string GetTableNamefromID(string tableID)
	{
		return impl.GetTableNamefromID(tableID);
	}

	public bool IsTablePartitioned(string tableId)
	{
		DataModelingTable tableByID = Tables.GetTableByID(tableId);
		if (tableByID.Partitions.Count > 1)
		{
			return true;
		}
		return false;
	}

	public void Recalculate()
	{
		using (SandboxTransaction sandboxTransaction = CreateTransaction(new SandboxTransactionProperties
		{
			RecalcBehavior = TransactionRecalcBehavior.AlwaysRecalc
		}))
		{
			sandboxTransaction.Commit();
		}
		sandboxValueCache.ForceEvaluations();
	}

	public EngineLock GetEngineLock()
	{
		return engineGate.GetEngineLock(this);
	}

	public EngineLock TryGetEngineLock()
	{
		return engineGate.TryGetEngineLock(this);
	}

	public bool IsDataSourcePasswordProvided(string dataSourceID)
	{
		return secureConnectionStringCollection.ContainsKey(dataSourceID);
	}

	public SqlSecureString GetSecureConnectionString(string dataSourceID)
	{
		if (secureConnectionStringCollection.ContainsKey(dataSourceID))
		{
			return secureConnectionStringCollection[dataSourceID];
		}
		return SqlSecureString.Empty;
	}

	private void RemoveSecureConnectionString(string dataSourceID)
	{
		secureConnectionStringCollection.Remove(dataSourceID);
	}

	public void RemoveSecureConnectionString(DataModelingDataSource ds)
	{
		RemoveSecureConnectionString(ds.ID);
	}

	public long GetMemoryUsage()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		DataSet schemaDataSet;
		using (new GeminiAdomdCommand())
		{
			schemaDataSet = AdomdConnectionManager.GetSchemaDataSet("DISCOVER_OBJECT_MEMORY_USAGE", new AdomdRestrictionCollection());
		}
		try
		{
			if (schemaDataSet != null && schemaDataSet.Tables.Count != 1)
			{
				throw new StorageException();
			}
			DataTable dataTable = schemaDataSet.Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(((NamedComponent)AMOServer).ID);
			stringBuilder.Append(".Databases.");
			stringBuilder.Append(GetDatabaseID());
			string value = stringBuilder.ToString();
			long num = 0L;
			foreach (DataRow row in dataTable.Rows)
			{
				string text = row.Field<string>(0);
				if (!string.IsNullOrEmpty(text) && text.StartsWith(value, StringComparison.Ordinal))
				{
					num += row.Field<long>(2) + row.Field<long>(3);
				}
			}
			return num;
		}
		finally
		{
			schemaDataSet.Dispose();
		}
	}

	public bool IsDataSourceWithServiceImpFound()
	{
		return impl.IsDataSourceWithServiceImpFound();
	}

	internal IList<string> GetPossiblePKColumns(string tableName)
	{
		SortedList<string, string> sortedList = new SortedList<string, string>();
		foreach (DataModelingColumn column in Tables[tableName].Columns)
		{
			if (!column.IsRowNumber && column.DataType != OleDbType.Binary)
			{
				sortedList.Add(column.Name, column.Name);
			}
		}
		return new List<string>(sortedList.Values);
	}

	public LinkedTableInfo GetLinkedTableInfo(string excelTableName, string modelTableName)
	{
		LinkedTableInfo linkedTableInfo = new LinkedTableInfo();
		linkedTableInfo.ExcelTableName = excelTableName;
		DataModelingTable dataModelingTable = Tables[modelTableName];
		if (dataModelingTable != null)
		{
			linkedTableInfo.GeminiTableId = dataModelingTable.Id;
		}
		return linkedTableInfo;
	}

	public bool IsExternalDataSource(string tableID)
	{
		if (string.IsNullOrEmpty(tableID))
		{
			return false;
		}
		DataModelingTable tableByID = Tables.GetTableByID(tableID);
		return tableByID.IsExternalDataSource;
	}

	public bool IsInternalDataSource(string tableID)
	{
		if (string.IsNullOrEmpty(tableID))
		{
			return false;
		}
		DataModelingTable tableByID = Tables.GetTableByID(tableID);
		return tableByID.IsInternalDataSource;
	}

	internal IList<string> GetPossiblePKTables(string FKTableName)
	{
		IList<string> tableList = GetTableList();
		DataModelingTable dataModelingTable = Tables[FKTableName];
		if (dataModelingTable == null)
		{
			return tableList;
		}
		IList<string> list = new List<string>();
		foreach (string item in tableList)
		{
			if (item != FKTableName)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public IList<string> GetTableList()
	{
		IList<string> list = new List<string>();
		foreach (DataModelingTable table in Tables)
		{
			list.Add(table.Name);
		}
		return list;
	}

	internal IList<string> GetPossibleFKColumns(string tableName)
	{
		IList<string> list = new List<string>();
		DataModelingTable dataModelingTable = Tables[tableName];
		foreach (DataModelingColumn column in dataModelingTable.Columns)
		{
			if (!column.IsRowNumber && column.DataType != OleDbType.Binary && GetRelatedPrimaryKey(dataModelingTable.Id, column.Id) == null)
			{
				list.Add(column.Name);
			}
		}
		return list;
	}

	internal DataModelingColumn GetRelatedPrimaryKey(string tableId, string columnId)
	{
		foreach (Relationship item in Relationships.RelationshipCollection)
		{
			if (string.CompareOrdinal(item.FromColumn.Table.Id, tableId) == 0 && string.CompareOrdinal(item.FromColumn.Id, columnId) == 0)
			{
				return item.ToColumn;
			}
		}
		return null;
	}

	public void AdjustDirectQueryMode()
	{
		impl.AdjustDirectQueryMode();
	}

	public bool IsValidSQLServerSource(string dataSourceID)
	{
		EditMappingUtility editMappingUtility = new EditMappingUtility(this);
		IDataStorage dataSourceConnection = editMappingUtility.GetDataSourceConnection(dataSourceID, this);
		dataSourceConnection.DataSourceConnection.Open();
		try
		{
			Version version = new Version(dataSourceConnection.DataSourceConnection.ServerVersion);
			if (version.Major < 9)
			{
				return false;
			}
		}
		catch (ArgumentException)
		{
		}
		catch (FormatException)
		{
		}
		catch (OverflowException)
		{
		}
		return true;
	}

	internal void ExecuteUnderAMOServerLock(Action code)
	{
		lock (amoServerLock)
		{
			code();
		}
	}

	public void UpdateActiveModelingState(bool modifiedExternaly = false)
	{
		if (currentModelActiveModelingState == ActiveModelingState.None)
		{
			if (modifiedExternaly)
			{
				currentModelActiveModelingState = ActiveModelingState.ExternalModeling;
			}
			else
			{
				currentModelActiveModelingState = ActiveModelingState.PowerPivot;
			}
		}
		else if ((currentModelActiveModelingState == ActiveModelingState.ExternalModeling && !modifiedExternaly) || (currentModelActiveModelingState == ActiveModelingState.PowerPivot && modifiedExternaly))
		{
			currentModelActiveModelingState = ActiveModelingState.Both;
		}
	}

	public SandboxTransaction CreateTransactionXl(SandboxTransactionProperties properties)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "CreateTransactionXl"))
		{
			return CreateTransaction(properties);
		}
	}

	internal void UpgradeUDMToTOM(bool cleanupAnnotations = false)
	{
		SandboxTransaction.StartSyncTransaction();
		try
		{
			UdmToTabularUpgradeHelper.UpgradeToTabular(ConnectionString, DatabaseName, cleanupAnnotations);
			sandboxConnection.ReconnectForTabularUpgrade();
			Reconnect();
			Util.Verify(DatabaseCompatibilityLevel >= 1200);
		}
		finally
		{
			SandboxTransaction.EndSyncTransaction();
		}
		using SandboxTransaction sandboxTransaction = CreateTransaction(new SandboxTransactionProperties
		{
			Cancellability = TransactionCancellability.Never,
			UIRefreshBehavior = TransactionUIRefreshBehavior.Never,
			MaskOperations = TransactionMaskedOperations.All,
			Description = StorageSR.TransactionDescription_Upgrading,
			RecalcBehavior = TransactionRecalcBehavior.Default
		});
		RegisterImpactUnknown();
		sandboxTransaction.Commit();
	}

	public void EnsureTabularMetadata()
	{
		if (DatabaseCompatibilityLevel >= 1200)
		{
			return;
		}
		using (TelemetryFacade.CreateTelemetryScope(() => this, "EnsureTabularMetadata"))
		{
			Util.DebugVerify(CurrentTransaction == null);
			UpgradeUDMToTOM();
			OnMetadataRefreshed(new MetadataChangeEventArgs(this));
		}
	}

	public SandboxTransaction CreateTransaction(SandboxTransactionProperties properties)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "CreateTransaction"))
		{
			if (string.IsNullOrEmpty(properties.Description) && (properties.Cancellability == TransactionCancellability.Always || properties.MaskOperations != TransactionMaskedOperations.None))
			{
				properties.Cancellability = TransactionCancellability.OperationDependent;
				properties.MaskOperations = TransactionMaskedOperations.None;
			}
			SandboxTransaction sandboxTransaction;
			try
			{
				sandboxTransaction = SandboxTransaction.CreateInstance(this, properties);
			}
			catch (TransactionCreationFailureException)
			{
				throw;
			}
			catch (Exception innerException)
			{
				throw new TransactionCreationFailureException(StorageSRProxy.Critical_CannotBeginTransaction_Advanced, innerException);
			}
			transactionImpactSuspended = false;
			lock (transactionSyncObject)
			{
				if (currentTransaction != null)
				{
					throw new CriticalTransactionException(StorageSR.NestedTransactionsAreNotSupported);
				}
				currentTransaction = sandboxTransaction;
				currentTransaction.Committing += currentTransaction_Committing;
				currentTransaction.Committed += currentTransaction_Committed;
				currentTransaction.Rolledback += currentTransaction_Rolledback;
			}
			currentTransactionCancellable = properties.Cancellability;
			if (properties.RaiseEvents)
			{
				OnTransactionStart(properties.Description, properties.Cancellability, properties.MaskOperations, CurrentGeminiThread.Type);
			}
			return currentTransaction;
		}
	}

	public SandboxTransaction CreateTransaction()
	{
		return CreateTransaction(new SandboxTransactionProperties());
	}

	public bool CancelTransaction()
	{
		lock (transactionSyncObject)
		{
			if (currentTransaction == null || (currentTransactionCancellable != TransactionCancellability.Always && (currentTransactionCancellable != TransactionCancellability.OperationDependent || !engineOperationInProgress || !currentOperationCancellable)))
			{
				return false;
			}
			bool sendCancelToEngine = engineOperationInProgress && currentOperationCancellable;
			currentTransaction.Cancel(sendCancelToEngine);
		}
		return true;
	}

	public void UpdateDatabase()
	{
		impl.UpdateDatabase();
	}

	public void RequireProcessRecalc()
	{
		lock (transactionSyncObject)
		{
			if (currentTransaction != null)
			{
				currentTransaction.RequireProcessRecalc();
			}
		}
	}

	public void RequireMetadataDirty()
	{
		lock (transactionSyncObject)
		{
			if (currentTransaction != null)
			{
				currentTransaction.RequireMetadataDirty();
			}
		}
	}

	public void RegisterImpactExternal(ObjectPathImpactItem impactItem)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using ITelemetryScope scope = TelemetryFacade.CreateTelemetryScope(getSandbox, "RegisterImpactExternal");
		if (ignoreExternalImpact)
		{
			TelemetryFacade.AddContextToTelemetryScope(() => this, "IgnoreExternalImpact", () => true, scope, sensitive: false);
		}
		else
		{
			if (impactItem == null)
			{
				return;
			}
			lock (externalSandboxImpact)
			{
				foreach (ObjectPathImpactItem item in GetAllImpactItemsToRegister(impactItem))
				{
					externalSandboxImpact.Add(item);
				}
				return;
			}
		}
	}

	private static bool IsSensitivePath(string value)
	{
		FieldInfo[] fields = typeof(ObjectPath).GetFields(BindingFlags.Static | BindingFlags.Public);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.IsLiteral && !fieldInfo.IsInitOnly && fieldInfo.FieldType == typeof(string) && (string)fieldInfo.GetValue(null) == value)
			{
				return false;
			}
		}
		return true;
	}

	private string GetImpactForTelemetryScope(ObjectPathImpactItem impact)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (impact == null)
			{
				return null;
			}
			string text = ((object)impact.Type).ToString() + ": ";
			if (impact.Path != (ObjectPath)null && (impact.PreviousPath == (ObjectPath)null || !impact.PreviousPath.ObjectPathArray.SequenceEqual(impact.Path.ObjectPathArray)) && impact.PreviousPath != (ObjectPath)null)
			{
				text += " -> ";
			}
			return text;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private string GetImpactForTelemetryScope(SandboxTransactionImpact impacts)
	{
		try
		{
			if (impacts == null)
			{
				return null;
			}
			string text = string.Empty;
			foreach (ObjectPathImpactItem impact in impacts)
			{
				string impactForTelemetryScope = GetImpactForTelemetryScope(impact);
				if (impactForTelemetryScope != null)
				{
					text = text + impactForTelemetryScope + ";";
				}
			}
			return text;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private string GetImpactForTelemetryScope(ImpactEntry impact)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (impact == null)
			{
				return null;
			}
			string text = ((object)impact.Type).ToString() + ": ";
			if (impact.NewObject != null && (impact.OldObject == null || !impact.OldObject.SequenceEqual(impact.NewObject)) && impact.OldObject != null)
			{
				text += " -> ";
			}
			return text;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private string GetImpactForTelemetryScope(ExcelImpact impacts)
	{
		try
		{
			if (impacts == null)
			{
				return null;
			}
			string text = string.Empty;
			foreach (ImpactEntry impactEntry in impacts.ImpactEntries)
			{
				string impactForTelemetryScope = GetImpactForTelemetryScope(impactEntry);
				if (impactForTelemetryScope != null)
				{
					text = text + impactForTelemetryScope + ";";
				}
			}
			return text;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public void RefreshImpactExternal()
	{
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected O, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected O, but got Unknown
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected O, but got Unknown
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "RefreshImpactExternal"))
		{
			SandboxTransactionImpact sandboxTransactionImpact = new SandboxTransactionImpact();
			lock (externalSandboxImpact)
			{
				foreach (ObjectPathImpactItem item in externalSandboxImpact)
				{
					sandboxTransactionImpact.Add(item);
				}
				externalSandboxImpact.Clear();
			}
			if (sandboxTransactionImpact.IsEmpty)
			{
				return;
			}
			List<string> list = new List<string>();
			using (SandboxTransaction sandboxTransaction = CreateTransaction(new SandboxTransactionProperties
			{
				Cancellability = TransactionCancellability.Never,
				ExternalImpact = true,
				SuppressUIMessages = true,
				SkipNestedSynchronization = true
			}))
			{
				List<Tuple<string, string>> list2 = new List<Tuple<string, string>>();
				foreach (DataModelingMeasure measure in measures)
				{
					list2.Add(new Tuple<string, string>(measure.Name, measure.Table));
				}
				foreach (DataModelingPerspective perspective in perspectives)
				{
					list.Add(perspective.Name);
				}
				Refresh();
				HashSet<string> hashSet = new HashSet<string>(measures.Select((DataModelingMeasure measure) => measure.Name), StringComparer.Ordinal);
				lock (externalSandboxImpact)
				{
					if (!sandboxTransactionImpact.IsEmpty)
					{
						foreach (ObjectPathImpactItem item2 in sandboxTransactionImpact)
						{
							RegisterImpact(item2, isExtra: false);
						}
						foreach (Tuple<string, string> item3 in list2)
						{
							if (!hashSet.Contains(item3.Item1))
							{
								RegisterImpactDelete(new ObjectPath(new string[4] { "Tables", item3.Item2, "Measures", item3.Item1 }), isExtra: true);
							}
						}
						ValueCache.Clear();
						RegisterImpactUpdate(new ObjectPath(new string[1] { "CalculatedData" }), isExtra: true);
					}
				}
				sandboxTransaction.Commit();
			}
			if (Tables.Count != 0 || list.Count == 0)
			{
				return;
			}
			using SandboxTransaction sandboxTransaction2 = CreateTransaction(new SandboxTransactionProperties
			{
				Cancellability = TransactionCancellability.Never,
				ExternalImpact = true
			});
			if (perspectives.Count() == 0)
			{
				lock (externalSandboxImpact)
				{
					if (!sandboxTransactionImpact.IsEmpty)
					{
						foreach (string item4 in list)
						{
							RegisterImpactDelete(new ObjectPath(new string[2] { "Perspectives", item4 }), isExtra: true);
						}
					}
				}
			}
			sandboxTransaction2.Commit();
		}
	}

	internal void RequireMetadataDirtyOnTypeChange(DataModelingColumn columnToCheck)
	{
		lock (transactionSyncObject)
		{
			if (currentTransaction != null)
			{
				currentTransaction.RequireMetadataDirtyOnTypeChange(columnToCheck);
			}
		}
	}

	internal void RequireSandboxRefresh(bool measuresRefreshRequired = false)
	{
		lock (transactionSyncObject)
		{
			if (currentTransaction != null)
			{
				currentTransaction.RequireSandboxRefresh(measuresRefreshRequired);
			}
		}
	}

	private void RegisterImpact(ObjectPathImpactItem impactItem, bool isExtra)
	{
		if (currentTransaction == null || transactionImpactSuspended)
		{
			return;
		}
		foreach (ObjectPathImpactItem item in GetAllImpactItemsToRegister(impactItem))
		{
			currentTransaction.AddImpact(item, isExtra);
		}
	}

	internal void RegisterImpactCreate(ObjectPath path, bool isExtra = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		RegisterImpact(new ObjectPathImpactItem((ImpactType)0, path, (ObjectPath)null), isExtra);
	}

	internal void RegisterImpactDelete(ObjectPath previousPath, bool isExtra = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		RegisterImpact(new ObjectPathImpactItem((ImpactType)2, (ObjectPath)null, previousPath), isExtra);
	}

	internal void RegisterImpactUpdate(ObjectPath path, bool isExtra = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		RegisterImpact(new ObjectPathImpactItem((ImpactType)3, path, path), isExtra);
	}

	internal void RegisterImpactMove(ObjectPath previousPath, ObjectPath newPath, bool isExtra = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		RegisterImpact(new ObjectPathImpactItem((ImpactType)1, newPath, previousPath), isExtra);
	}

	internal void RegisterImpactUnknown()
	{
		if (currentTransaction != null && !transactionImpactSuspended)
		{
			currentTransaction.AddImpactUnknown();
		}
	}

	internal void SuspendImpact()
	{
		transactionImpactSuspended = true;
	}

	internal void ResumeImpact()
	{
		transactionImpactSuspended = false;
	}

	public void ExecuteEngineCode(OperationType type, OperationCancellability cancellable, AMOCode code, bool raiseEvents = true)
	{
		if (currentTransaction == null)
		{
			code();
			return;
		}
		if (cancellable != OperationCancellability.AlwaysExecute)
		{
			CheckForPendingCancel();
		}
		impl.DoExecuteEngineCode(type, cancellable, code, raiseEvents);
	}

	internal void ExecuteCustomBuiltXmla(OperationType type, OperationCancellability cancellable, XmlWriterCode code, bool raiseEvents = true)
	{
		if (cancellable != OperationCancellability.AlwaysExecute)
		{
			CheckForPendingCancel();
		}
		XmlWriter writer;
		ExecuteUnderAMOServerLock(delegate
		{
			((Server)AMOServer).CaptureXml = true;
			((Server)AMOServer).CaptureLog.Clear();
			try
			{
				writer = ((Server)AMOServer).StartXmlaRequest((XmlaRequestType)2);
				try
				{
					code(writer);
				}
				catch
				{
					((Server)AMOServer).EndXmlaRequest();
					((Server)AMOServer).CaptureLog.Clear();
					throw;
				}
				((Server)AMOServer).EndXmlaRequest();
			}
			finally
			{
				((Server)AMOServer).CaptureXml = false;
			}
		});
		ExecuteCaptureLogAndProcessResults(type, cancellable == OperationCancellability.Cancellable, raw: true, raiseEvents);
	}

	public DataModelingMeasure CreateMeasure(string name, string formula, string tableName)
	{
		DataModelingUserMeasure dataModelingUserMeasure = new DataModelingUserMeasure();
		dataModelingUserMeasure.Name = name;
		dataModelingUserMeasure.Formula = formula;
		dataModelingUserMeasure.Table = tableName;
		dataModelingUserMeasure.FormatInformation = new FormatInformation(Format.General, 0, thousandSeparator: false);
		Measures.Add(dataModelingUserMeasure);
		return dataModelingUserMeasure;
	}

	public void EditMeasure(DataModelingUserMeasure measure, string newName, string newFormula)
	{
		impl.EditMeasure(measure, newName, newFormula);
	}

	public void RenameMeasure(DataModelingMeasure measure, string newName)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "RenameMeasure"))
		{
			impl.RenameMeasure(measure, newName);
		}
	}

	internal void CommitUpdates()
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "CommitUpdates"))
		{
			if (CurrentTransaction == null)
			{
				throw new InvalidOperationException(StorageSR.ModifyServerObjectOutsideTransaction);
			}
			CurrentTransaction.CommitUpdates();
		}
	}

	internal void ExecuteCaptureLogAndProcessResults(OperationType type, bool cancellable, bool raw, bool raiseEvents)
	{
		XmlaResultCollection results = null;
		currentOperationCancellable = cancellable;
		engineOperationInProgress = true;
		try
		{
			if (!raw)
			{
				results = ExecuteCaptureLogInBackground(type, cancellable, raiseEvents);
			}
			else
			{
				ExecuteRawCaptureLogInBackground(type, cancellable, raiseEvents);
			}
		}
		catch
		{
			if (currentTransaction.CancelRequested)
			{
				throw new StorageOperationCancelledException();
			}
			throw;
		}
		finally
		{
			currentOperationCancellable = false;
			engineOperationInProgress = false;
		}
		if (!raw)
		{
			ProcessResults(results);
		}
	}

	internal void ProcessResults(XmlaResultCollection results)
	{
		Exception exception;
		IEnumerable<XmlaWarning> xmlaWarningCollection = ParseXmlaResultCollection(results, out exception);
		if (exception != null)
		{
			if (currentTransaction.CancelRequested)
			{
				throw new StorageOperationCancelledException();
			}
			throw exception;
		}
		ErrorCache.UpdateWarnings(xmlaWarningCollection);
	}

	private static bool TryGetDBVersionFromAnnotations(XPathNavigator databaseAnnotations, out string version, out string compatLevelStr)
	{
		compatLevelStr = null;
		version = null;
		string text = null;
		string text2 = null;
		bool flag = false;
		bool result = false;
		if (databaseAnnotations == null)
		{
			version = SandboxVersion.SQL10_Kilimanjaro.ToString();
			return false;
		}
		using XmlReader xmlReader = databaseAnnotations.ReadSubtree();
		while (xmlReader.Read())
		{
			switch (xmlReader.NodeType)
			{
			case XmlNodeType.Element:
				if (string.CompareOrdinal(xmlReader.Name, "Annotation") == 0)
				{
					flag = true;
				}
				if (string.CompareOrdinal(xmlReader.Name, "Name") == 0 && flag)
				{
					text = xmlReader.ReadInnerXml();
				}
				if (string.CompareOrdinal(xmlReader.Name, "Value") == 0 && flag && !string.IsNullOrEmpty(text))
				{
					xmlReader.Read();
					if (xmlReader.NodeType == XmlNodeType.Text)
					{
						text2 = xmlReader.ReadInnerXml();
					}
					else
					{
						xmlReader.Skip();
					}
				}
				break;
			case XmlNodeType.EndElement:
				if (string.CompareOrdinal(xmlReader.Name, "Annotation") == 0)
				{
					flag = false;
				}
				break;
			}
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				if (string.CompareOrdinal(text, "SandboxVersion") == 0)
				{
					version = text2;
					result = true;
				}
				if (string.CompareOrdinal(text, "ClientCompatibilityLevel") == 0)
				{
					compatLevelStr = text2;
					result = true;
				}
				text = null;
				text2 = null;
			}
		}
		return result;
	}

	private XmlaResultCollection ExecuteCaptureLogInBackground(OperationType type, bool cancellable, bool raiseEvents)
	{
		if (raiseEvents)
		{
			OnOperationStart(type, cancellable);
		}
		BackgroundExecuteCaptureLogParameters backgroundExecuteCaptureLogParameters = new BackgroundExecuteCaptureLogParameters();
		if (((Server)AMOServer).CaptureLog.Count != 1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<Batch xmlns='http://schemas.microsoft.com/analysisservices/2003/engine' Transaction='false'>");
			StringEnumerator enumerator = ((Server)AMOServer).CaptureLog.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					stringBuilder.AppendLine(current);
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			stringBuilder.AppendLine("</Batch>");
			backgroundExecuteCaptureLogParameters.xmla = stringBuilder.ToString();
		}
		else
		{
			backgroundExecuteCaptureLogParameters.xmla = ((Server)AMOServer).CaptureLog[0];
		}
		if (backgroundExecuteCaptureLogParameters.xmla.IndexOf("<Alter", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			currentXmla = backgroundExecuteCaptureLogParameters.xmla;
		}
		((Server)AMOServer).CaptureLog.Clear();
		backgroundEngineThread.DoWork(delegate(object par)
		{
			if (!(par is BackgroundExecuteCaptureLogParameters backgroundExecuteCaptureLogParameters2))
			{
				return;
			}
			try
			{
				backgroundExecuteCaptureLogParameters2.xmlaResults = ((Server)AMOServer).Execute(backgroundExecuteCaptureLogParameters2.xmla);
			}
			catch (Exception exception)
			{
				backgroundExecuteCaptureLogParameters2.exception = exception;
			}
		}, backgroundExecuteCaptureLogParameters);
		if (raiseEvents)
		{
			OnOperationComplete(type);
		}
		if (backgroundExecuteCaptureLogParameters.exception != null)
		{
			throw backgroundExecuteCaptureLogParameters.exception;
		}
		return backgroundExecuteCaptureLogParameters.xmlaResults;
	}

	private void ExecuteRawCaptureLogInBackground(OperationType type, bool cancellable, bool raiseEvents)
	{
		if (raiseEvents)
		{
			OnOperationStart(type, cancellable);
		}
		Exception ex = null;
		engineOperationInProgress = true;
		currentOperationCancellable = cancellable;
		StringEnumerator enumerator = ((Server)AMOServer).CaptureLog.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				BackgroundExecuteCaptureLogParameters backgroundExecuteCaptureLogParameters = new BackgroundExecuteCaptureLogParameters();
				backgroundExecuteCaptureLogParameters.xmla = current;
				if (backgroundExecuteCaptureLogParameters.xmla.IndexOf("<Alter", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					currentXmla = backgroundExecuteCaptureLogParameters.xmla;
				}
				backgroundEngineThread.DoWork(delegate(object par)
				{
					if (!(par is BackgroundExecuteCaptureLogParameters backgroundExecuteCaptureLogParameters2))
					{
						return;
					}
					try
					{
						StringReader stringReader = new StringReader(backgroundExecuteCaptureLogParameters2.xmla);
						using XmlReader xmlReader = ((Server)AMOServer).SendXmlaRequest((XmlaRequestType)2, (TextReader)stringReader);
						if (ServerResponseContainsError(xmlReader, out var exception))
						{
							backgroundExecuteCaptureLogParameters2.exception = exception;
						}
					}
					catch (Exception exception2)
					{
						backgroundExecuteCaptureLogParameters2.exception = exception2;
					}
				}, backgroundExecuteCaptureLogParameters);
				if (backgroundExecuteCaptureLogParameters.exception != null)
				{
					ex = backgroundExecuteCaptureLogParameters.exception;
					break;
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		engineOperationInProgress = false;
		currentOperationCancellable = false;
		((Server)AMOServer).CaptureLog.Clear();
		if (raiseEvents)
		{
			OnOperationComplete(type);
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	internal void RefreshCube()
	{
		impl.RefreshCube();
	}

	internal void RefreshDatabase()
	{
		impl.RefreshDatabase();
	}

	private void currentTransaction_Committing(object sender, EventArgs e)
	{
		if (currentTransaction.SandboxRefreshOnCommitRequired)
		{
			using (TelemetryFacade.CreateTelemetryScope(() => this, "CommitingCurrentTransaction"))
			{
				RefreshDatabase();
				Refresh(currentTransaction.MeasuresRefreshRequired);
			}
		}
	}

	public bool IsHostAllowedByEDP(string dataSource)
	{
		return sandboxConnection.IsHostAllowedByEDP(dataSource);
	}

	public bool IsPasteAllowedByEDP()
	{
		return sandboxConnection.IsPasteAllowedByEDP();
	}

	public bool SetClipboard(DataObject obj)
	{
		return sandboxConnection.SetClipboard(obj);
	}

	public void NotifyModelingCompleted()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0030: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ObjectPathImpactItem val = new ObjectPathImpactItem((ImpactType)3, new ObjectPath(new string[1] { "ModelingCompleted" }), new ObjectPath(new string[1] { "ModelingCompleted" }));
		RegisterExcelImpact(new ExcelImpact((IEnumerable<ObjectPathImpactItem>)(object)new ObjectPathImpactItem[1] { val }), switchWindow: true);
	}

	private void RegisterExcelImpact(ExcelImpact excelImpact, bool switchWindow = false)
	{
		using (switchWindow ? null : TelemetryFacade.CreateTelemetryScope(() => this, "RegisterExcelImpact"))
		{
			IAddinInterface addInInterface = AddinInterface;
			if (!excelImpact.IsImpactAvailable)
			{
				return;
			}
			Action obj = delegate
			{
				try
				{
					addInInterface.NotifyModelChange(excelImpact.ImpactEntries);
				}
				catch (Exception)
				{
				}
			};
			if (sandboxConnection.InvokeAction != null)
			{
				sandboxConnection.InvokeAction(obj);
			}
		}
	}

	private void currentTransaction_Committed(object sender, SandboxTransactionCommittedEventArgs e)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "CommittedCurrentTransaction"))
		{
			SandboxTransaction transaction = CurrentTransaction;
			ClearCurrentTransaction();
			if (!e.Impact.IsExternal)
			{
				ExcelImpact excelImpact = new ExcelImpact(e.Impact);
				RegisterExcelImpact(excelImpact);
			}
			if ((sender as SandboxTransaction).RaiseEvents)
			{
				OnTransactionComplete(transaction, e.Impact);
				OnTransactionFinish();
			}
		}
	}

	private void currentTransaction_Rolledback(object sender, EventArgs e)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00a6: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "RolledBackCurrentTransaction"))
		{
			SandboxTransaction sandboxTransaction = CurrentTransaction;
			if (sandboxTransaction != null)
			{
				foreach (PushedDataInfo pushedDataResult in sandboxTransaction.PushedDataResults)
				{
					pushedDataResult.IsCanceled = true;
				}
			}
			ClearCurrentTransaction();
			SandboxTransactionImpact sandboxTransactionImpact = new SandboxTransactionImpact();
			sandboxTransactionImpact.Add(new ObjectPathImpactItem((ImpactType)3, new ObjectPath(new string[1] { "ExcelIgnorable" }), new ObjectPath(new string[1] { "ExcelIgnorable" })));
			ExcelImpact excelImpact = new ExcelImpact(sandboxTransactionImpact);
			RegisterExcelImpact(excelImpact);
			if ((sender as SandboxTransaction).RaiseEvents)
			{
				OnTransactionComplete(sandboxTransaction, new SandboxTransactionImpact());
				OnTransactionFinish();
			}
		}
	}

	private void ClearCurrentTransaction()
	{
		currentTransactionCancellable = TransactionCancellability.Never;
		lock (transactionSyncObject)
		{
			currentTransaction.Committed -= currentTransaction_Committed;
			currentTransaction.Rolledback -= currentTransaction_Rolledback;
			currentTransaction = null;
		}
	}

	private void CheckForPendingCancel()
	{
		if (currentTransaction.CancelRequested)
		{
			throw new StorageOperationCancelledException();
		}
	}

	private static bool IsOperationCancelled(XmlaResultCollection results)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		foreach (XmlaResult item in (IEnumerable)results)
		{
			XmlaResult val = item;
			foreach (XmlaMessage item2 in (IEnumerable)val.Messages)
			{
				XmlaMessage val2 = item2;
				XmlaError val3 = (XmlaError)(object)((val2 is XmlaError) ? val2 : null);
				if (val3 != null && EngineErrorCode.IsCancelled(val3.ErrorCode))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static IEnumerable<XmlaWarning> ParseXmlaResultCollection(XmlaResultCollection collection, out Exception exception)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		List<XmlaWarning> list = new List<XmlaWarning>();
		foreach (XmlaResult item in (IEnumerable)collection)
		{
			XmlaResult val = item;
			foreach (XmlaMessage item2 in (IEnumerable)val.Messages)
			{
				XmlaMessage val2 = item2;
				if (val2 is XmlaError)
				{
					if (IsOperationCancelled(collection))
					{
						exception = new StorageOperationCancelledException();
					}
					else
					{
						exception = (Exception)new OperationException(collection);
					}
					return null;
				}
				XmlaWarning val3 = (XmlaWarning)(object)((val2 is XmlaWarning) ? val2 : null);
				if (val3 != null)
				{
					list.Add(val3);
				}
			}
		}
		exception = null;
		return list;
	}

	private static bool ServerResponseContainsError(XmlReader xmlReader, out StorageException exception)
	{
		exception = null;
		string errorCode = null;
		string errorDescription = null;
		bool nextErrorFromServerResponse = GetNextErrorFromServerResponse(xmlReader, out errorCode, out errorDescription);
		if (nextErrorFromServerResponse)
		{
			exception = new StorageException(errorDescription);
			while (GetNextErrorFromServerResponse(xmlReader, out errorCode, out errorDescription))
			{
				exception = new StorageException(errorDescription, exception);
			}
		}
		return nextErrorFromServerResponse;
	}

	private static bool GetNextErrorFromServerResponse(XmlReader xmlReader, out string errorCode, out string errorDescription)
	{
		errorCode = null;
		errorDescription = null;
		if (xmlReader.ReadToFollowing("Error"))
		{
			if (xmlReader.MoveToAttribute("ErrorCode"))
			{
				errorCode = xmlReader.Value;
				xmlReader.MoveToAttribute("Description");
				errorDescription = xmlReader.Value;
			}
			else
			{
				xmlReader.ReadToFollowing("ErrorCode");
				errorCode = xmlReader.Value;
				xmlReader.ReadToFollowing("Description");
				errorDescription = xmlReader.Value;
			}
			return true;
		}
		return false;
	}

	public DataModelingTable CreateLinkedTable(string tableName, string[] headers, OleDbType[] columnTypes)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "CreateLinkedTable"))
		{
			PushedDataTable pushedDataTable = new PushedDataTable(this);
			PushedDataInfo pushedDataInfo = pushedDataTable.CreateLinkedTable(tableName, headers, columnTypes);
			if (!IsCalledFromExcel)
			{
				lock (transactionSyncObject)
				{
					if (currentTransaction != null)
					{
						currentTransaction.AddPushedDataInfo(pushedDataInfo);
					}
				}
			}
			Refresh();
			return Tables[pushedDataInfo.TableName];
		}
	}

	public void PasteAppendTable(DataModelingTable table, string htmlContent, bool useExcelFormat, bool firstRowAsHeaders, Dictionary<DataModelingColumn, int> columnOrderMap)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using ITelemetryScope scope = TelemetryFacade.CreateTelemetryScope(getSandbox, "PasteAppendTable");
		TelemetryFacade.AddContextToTelemetryScope(() => this, "UseExcelFormat", () => useExcelFormat, scope, sensitive: false);
		TelemetryFacade.AddContextToTelemetryScope(() => this, "FirstRowAsHeaders", () => firstRowAsHeaders, scope, sensitive: false);
		PushedDataTable pushedDataTable = new PushedDataTable(this);
		PushedDataInfo pushedDataInfo = pushedDataTable.PasteAppendTable(table, htmlContent, useExcelFormat, firstRowAsHeaders, columnOrderMap);
		lock (transactionSyncObject)
		{
			if (currentTransaction != null)
			{
				currentTransaction.AddPushedDataInfo(pushedDataInfo);
			}
		}
	}

	public void PasteReplaceTable(DataModelingTable table, string htmlContent, bool useExcelFormat, bool firstRowAsHeaders, Dictionary<DataModelingColumn, int> columnOrderMap)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using (TelemetryFacade.CreateTelemetryScope(getSandbox, "PasteReplaceTable"))
		{
			PushedDataTable pushedDataTable = new PushedDataTable(this);
			PushedDataInfo pushedDataInfo = pushedDataTable.PasteReplaceTable(table, htmlContent, useExcelFormat, firstRowAsHeaders, columnOrderMap);
			lock (transactionSyncObject)
			{
				if (currentTransaction != null)
				{
					currentTransaction.AddPushedDataInfo(pushedDataInfo);
				}
			}
		}
	}

	public bool GetDirty()
	{
		return dirty;
	}

	public void ClearDirty()
	{
		dirty = false;
	}

	internal void SetDirty()
	{
		dirty = true;
	}

	public void OnMetadataChanged(MetadataChangeEventArgs args)
	{
		foreach (DataModelingTable table in Tables)
		{
			table.OnMetadataChanged(args);
		}
	}

	public void OnMetadataRefreshed(MetadataChangeEventArgs args)
	{
		if (this.MetadataRefreshed != null)
		{
			this.MetadataRefreshed(this, args);
		}
	}

	internal void OnOperationStart(OperationType type, bool cancellable)
	{
		if (this.OperationStart != null)
		{
			this.OperationStart(this, new OperationEventArgs(type, cancellable));
		}
	}

	internal void OnOperationComplete(OperationType type)
	{
		if (this.OperationComplete != null)
		{
			this.OperationComplete(this, new OperationEventArgs(type, cancellable: false));
		}
	}

	private void OnTransactionStart(string description, TransactionCancellability cancellable, TransactionMaskedOperations maskOperations, GeminiThreadType sourceThreadType)
	{
		if (this.TransactionStart != null)
		{
			this.TransactionStart(this, new TransactionStartEventArgs(description, cancellable, maskOperations, sourceThreadType));
		}
	}

	private void OnTransactionComplete(SandboxTransaction transaction, SandboxTransactionImpact impact)
	{
		transactionImpactSuspended = false;
		if (transaction.HasHadSuccesfulCommits)
		{
			SetDirty();
		}
		if (this.TransactionComplete != null)
		{
			try
			{
				bool uiRefresh = transaction.UIRefreshBehavior switch
				{
					TransactionUIRefreshBehavior.Never => false, 
					TransactionUIRefreshBehavior.Always => true, 
					TransactionUIRefreshBehavior.OnlyIfSandboxModified => transaction.HasHadSuccesfulCommits, 
					_ => true, 
				};
				this.TransactionComplete(this, new TransactionCompleteEventArgs(transaction.HasHadSuccesfulCommits, uiRefresh, transaction.MetadataDirtyRequired, transaction.PushedDataResults, CurrentGeminiThread.Type, impact));
			}
			catch
			{
			}
		}
	}

	private void OnTransactionFinish()
	{
		if (this.TransactionFinish != null)
		{
			try
			{
				this.TransactionFinish(this, new TransactionFinishEventArgs(CurrentGeminiThread.Type));
			}
			catch
			{
			}
		}
	}

	private void sandboxConnection_ReconnectCompleted(object sender, EventArgs e)
	{
		Reconnect();
		if (this.ReconnectComplete != null)
		{
			this.ReconnectComplete(sender, e);
		}
	}

	private void CreateSandboxImpl()
	{
		impl = null;
		((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).Trace(TraceLevel.Info, "CreateSandboxImpl", new object[0]);
		if (sandboxConnection.DatabaseMetadata == DataModelingSandboxConnection.MetadataType.None)
		{
			sandboxConnection.DatabaseMetadata = ((!IsCreateNewTabularModelForTest) ? DataModelingSandboxConnection.MetadataType.UDM : DataModelingSandboxConnection.MetadataType.TM);
		}
		if (sandboxConnection.DatabaseMetadata == DataModelingSandboxConnection.MetadataType.UDM)
		{
			impl = new DataModelingSandboxAmo(this);
			((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).Trace(TraceLevel.Info, "DataModelingSandboxAmo created, MetaDataType = UDM", new object[0]);
		}
		else
		{
			impl = new DataModelingSandboxTabular(this);
			((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).Trace(TraceLevel.Info, "DataModelingSandboxTabular created, MetaDataType = TM", new object[0]);
		}
	}

	private IEnumerable<ObjectPathImpactItem> GetAllImpactItemsToRegister(ObjectPathImpactItem originalImpactItem)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		List<ObjectPathImpactItem> list = new List<ObjectPathImpactItem>();
		if ((int)originalImpactItem.Type != 2)
		{
			list.Add(originalImpactItem);
		}
		ObjectPath val = originalImpactItem.PreviousPath;
		if ((int)originalImpactItem.Type == 0)
		{
			val = originalImpactItem.Path;
		}
		string[] array = null;
		if (!val.MatchStart(new string[2] { "Perspectives", null }, ref array))
		{
			foreach (DataModelingPerspective perspective in perspectives)
			{
				ObjectPathImpactItem additionalRelevantImpact = perspective.GetAdditionalRelevantImpact(originalImpactItem);
				if (additionalRelevantImpact != null)
				{
					list.Add(additionalRelevantImpact);
				}
			}
		}
		if ((int)originalImpactItem.Type == 2)
		{
			list.Add(originalImpactItem);
		}
		return list;
	}

	private void CreateDatabase(int clientCompatLevel)
	{
		if (((NamedComponentCollection)AMOServer.Databases).ContainsName(CatalogName))
		{
			((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).TraceException(TraceLevel.Error, StorageSR.Error_Msg_CatalogAlreadyExists, new object[0]);
			throw new ArgumentException(StorageSR.Error_Msg_CatalogAlreadyExists);
		}
		try
		{
			CreateSandboxImpl();
			if (IsTabularMetadata && clientCompatLevel < 400)
			{
				clientCompatLevel = 400;
			}
			Database val = AMOServer.Databases.Add(CatalogName, Guid.NewGuid().ToString());
			((Database)val).ModelType = (ModelType)1;
			((Database)val).StorageEngineUsed = (StorageEngineUsed)((!IsTabularMetadata) ? 1 : 3);
			((Database)val).Language = Thread.CurrentThread.CurrentCulture.LCID;
			((Database)val).CompatibilityLevel = GetDbCompatLevelForClientCompatLevel(clientCompatLevel);
			((ModelComponent)val).Annotations.Add("ClientCompatibilityLevel", clientCompatLevel.ToString(CultureInfo.InvariantCulture));
			SetClientCompatLevelToDatabase(val, clientCompatLevel);
			try
			{
				((MajorObject)val).Update();
			}
			catch (Exception ex)
			{
				if (!LanguageHelper.IsUnsupportedLanguageException(ex))
				{
					throw;
				}
				int language = ((Database)val).Language;
				int fallbackLocale = LanguageHelper.GetFallbackLocale(language);
				if (language == fallbackLocale)
				{
					throw;
				}
				((Database)val).Language = fallbackLocale;
				((MajorObject)val).Update();
			}
			impl.PrepareCreatedDatabase(xlServer, val);
		}
		catch (Exception ex2)
		{
			throw new StorageException(StorageSR.UnableToCreateSandbox(ex2.Message), ex2);
		}
	}

	private bool TryGetDataSource(IDataSourceConnection dataSourceConnection, out DataModelingDataSource dataSource)
	{
		dataSource = dataSourceCollection[dataSourceConnection.ConnectionName];
		return dataSource != null;
	}

	private DataModelingDataSource CreateDataSource(IDataSourceConnection dataSourceConnection)
	{
		string connectionName = dataSourceConnection.ConnectionName;
		IsValidConnectionName(dataSourceConnection.ConnectionName);
		((IPowerPivotComponentTrace)POWER_PIVOT_TRACE.BackEnd).Trace(TraceLevel.Info, "CreateDataSource: Name = [{0}]", new object[1] { connectionName });
		bool removedPassword = false;
		SqlSecureString connectionString = dataSourceConnection.ConnectionString;
		string strippedConnectionString = Convert.ToString(connectionString, CultureInfo.InvariantCulture);
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(Convert.ToString(dataSourceConnection.ConnectionString, CultureInfo.InvariantCulture));
		if (!connectionStringBuilder.ContainsParameter("Persist Security Info") || !string.Equals(connectionStringBuilder["Persist Security Info"], "true", StringComparison.OrdinalIgnoreCase))
		{
			StripPassword(connectionString, out strippedConnectionString, out removedPassword);
		}
		dataSourceConnection.ConnectionString = SqlSecureString.op_Implicit(strippedConnectionString);
		string managedProvider = null;
		if (dataSourceConnection.IsProviderManaged)
		{
			if (dataSourceConnection.IsDataFeedConnection)
			{
				strippedConnectionString = StorageUtility.RebuildConnectionString(SqlSecureString.op_Implicit(strippedConnectionString));
			}
			managedProvider = dataSourceConnection.DataProvider;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		dictionary["ConnectionEditUISource"] = dataSourceConnection.ConnectionUISource;
		if (!string.IsNullOrEmpty(dataSourceConnection.CustomParameters))
		{
			dictionary["CustomParameters"] = dataSourceConnection.CustomParameters;
		}
		DataModelingDataSource dataModelingDataSource = impl.CreateDataSource(dataSourceConnection, connectionName, strippedConnectionString, managedProvider, removedPassword, dictionary);
		if (removedPassword)
		{
			secureConnectionStringCollection[dataModelingDataSource.ID] = SqlSecureString.op_Implicit(Convert.ToString(connectionString, CultureInfo.InvariantCulture));
		}
		secureImpersonationPasswords[dataModelingDataSource.ID] = SqlSecureString.op_Implicit(dataSourceConnection.ImpersonationInfo.Password);
		return dataModelingDataSource;
	}

	public void SetConnectionStringInternal(DataModelingDataSource ds, SqlSecureString connectionString)
	{
		connectionString = StripPassword(ds.ID, connectionString, out var removedPassword);
		ds.SetConnectionString(connectionString, removedPassword);
	}

	internal SqlSecureString StripPassword(string dsID, SqlSecureString connectionstring)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(Convert.ToString(connectionstring, CultureInfo.InvariantCulture));
		if (connectionStringBuilder.ContainsParameter("Persist Security Info"))
		{
			bool flag = false;
			string[] pASSWORD_PARAMS = PASSWORD_PARAMS;
			foreach (string text in pASSWORD_PARAMS)
			{
				if (connectionStringBuilder.ContainsParameter(text))
				{
					if (!flag)
					{
						secureConnectionStringCollection[dsID] = SqlSecureString.op_Implicit(Convert.ToString(connectionStringBuilder, CultureInfo.InvariantCulture));
						flag = true;
					}
					if (string.Equals(connectionStringBuilder["Persist Security Info"], "false", StringComparison.OrdinalIgnoreCase))
					{
						connectionStringBuilder.RemoveParameter(text);
					}
				}
			}
			if (flag)
			{
				return new SqlSecureString(Convert.ToString(connectionStringBuilder, CultureInfo.InvariantCulture));
			}
		}
		return connectionstring;
	}

	internal SqlSecureString StripPassword(string dsID, SqlSecureString connectionstring, out bool removedPassword)
	{
		RemoveSecureConnectionString(dsID);
		string text = Convert.ToString(connectionstring, CultureInfo.InvariantCulture);
		string text2 = StripPassword(text, out removedPassword);
		if (removedPassword)
		{
			secureConnectionStringCollection[dsID] = SqlSecureString.op_Implicit(text);
		}
		return SqlSecureString.op_Implicit(text2);
	}

	public static string StripPassword(string secureConnectionString, out bool removedPassword)
	{
		removedPassword = false;
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(secureConnectionString);
		string[] pASSWORD_PARAMS = PASSWORD_PARAMS;
		foreach (string text in pASSWORD_PARAMS)
		{
			if (connectionStringBuilder.ContainsParameter(text) && string.Equals(connectionStringBuilder["Persist Security Info"], "false", StringComparison.OrdinalIgnoreCase))
			{
				connectionStringBuilder.RemoveParameter(text);
				removedPassword = true;
			}
		}
		return connectionStringBuilder.ToString();
	}

	internal static void StripPassword(SqlSecureString connectionString, out string strippedConnectionString, out bool removedPassword)
	{
		string secureConnectionString = Convert.ToString(connectionString, CultureInfo.InvariantCulture);
		strippedConnectionString = StripPassword(secureConnectionString, out removedPassword);
	}

	internal OutOfLineBindingData GetOutOfLineBindingData(DataModelingDataSource dataSource)
	{
		return GetOutOfLineBindingData(dataSource.ID, isForTestConnection: false);
	}

	internal OutOfLineBindingData GetOutOfLineBindingData(string dataSourceID, bool isForTestConnection)
	{
		ExtendedAuthInfo extendedAuthInfo = null;
		SqlSecureString value = null;
		bool flag = false;
		if (extendedAuthInfos.ContainsKey(dataSourceID))
		{
			extendedAuthInfo = extendedAuthInfos[dataSourceID];
		}
		flag = forceGenerateSecureConnectionString.Contains(dataSourceID);
		if (secureConnectionStringCollection.TryGetValue(dataSourceID, out value))
		{
			if (extendedAuthInfo != null && extendedAuthInfo.Type != ExtendedAuthInfoType.Cookie)
			{
				value = GenerateSecureConnectionString(Convert.ToString(value, CultureInfo.InvariantCulture), extendedAuthInfo);
			}
		}
		else if (extendedAuthInfo != null)
		{
			value = GenerateSecureConnectionString(GetConnectionString(dataSourceID), extendedAuthInfo);
		}
		if (value == (SqlSecureString)null || value.Length == 0)
		{
			if (!isForTestConnection && string.IsNullOrEmpty(GetExtendedProperties()) && !flag)
			{
				return null;
			}
			value = GenerateSecureConnectionString(dataSourceID);
		}
		OutOfLineBindingData outOfLineBindingData = new OutOfLineBindingData();
		outOfLineBindingData.ExtAuthInfo = extendedAuthInfo;
		outOfLineBindingData.SecureConnectionString = value;
		return outOfLineBindingData;
	}

	public SqlSecureString GenerateSecureConnectionString(DataModelingDataSource dataSource)
	{
		return GenerateSecureConnectionString(dataSource.ID);
	}

	private SqlSecureString GenerateSecureConnectionString(string dataSourceID)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		SqlSecureString result = SqlSecureString.Empty;
		ExtendedAuthInfo value = null;
		string connectionString = GetConnectionString(dataSourceID);
		if (!string.IsNullOrEmpty(connectionString))
		{
			result = (SqlSecureString)((!extendedAuthInfos.TryGetValue(dataSourceID, out value)) ? ((object)new SqlSecureString(connectionString)) : ((object)GenerateSecureConnectionString(connectionString, value)));
		}
		return result;
	}

	internal bool IsOutOfLineBindingNeeded(string dataSourceID)
	{
		if (!secureConnectionStringCollection.ContainsKey(dataSourceID))
		{
			return false;
		}
		string connectionString = GetConnectionString(dataSourceID);
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(connectionString);
		if (connectionStringBuilder.ContainsParameter("Persist Security Info") && string.Equals(connectionStringBuilder["Persist Security Info"], "false", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public void AddExternalAuthInfo(DataModelingDataSource dataSource, ExtendedAuthInfo extAuthInfo)
	{
		extendedAuthInfos[dataSource.ID] = extAuthInfo;
	}

	public ExtendedAuthInfo GetExternalAuthInfo(DataModelingDataSource dataSource)
	{
		return extendedAuthInfos[dataSource.ID];
	}

	public void AddExtendedProperties(string extendedProperties)
	{
		this.extendedProperties = extendedProperties;
	}

	public string GetExtendedProperties()
	{
		return extendedProperties;
	}

	public void SetForceGenerateSecureConnectionString(DataModelingDataSource dataSource)
	{
		forceGenerateSecureConnectionString.Add(dataSource.ID);
	}

	internal void CreateRelationshipGraph()
	{
		relationshipGraph = new RelationshipGraph(this);
		if (!IsTabularMetadata)
		{
			relationshipGraph.Reader = RelationshipReaderWriterFactory.GetRelationshipCollectionReader(DatabaseCompatibilityLevel, (CompatibilityType)1);
			relationshipGraph.Writer = RelationshipReaderWriterFactory.GetRelationshipCollectionWriter(DatabaseCompatibilityLevel, GetUpgradeClientCompatLevel(), (CompatibilityType)1);
		}
		else
		{
			relationshipGraph.Reader = RelationshipReaderWriterFactory.GetRelationshipCollectionReader(1200, (CompatibilityType)1, RelationshipReaderWriterFactory.APIFlavor.TOM);
			relationshipGraph.Writer = RelationshipReaderWriterFactory.GetRelationshipCollectionWriter(1200, 400, (CompatibilityType)1, RelationshipReaderWriterFactory.APIFlavor.TOM);
		}
		relationshipGraph.RefreshRelationshipGraph();
	}

	internal string DiscoverCSDLSchema()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		DataSet dataSet = null;
		AdomdRestrictionCollection val = new AdomdRestrictionCollection();
		val.Add("CATALOG_NAME", (object)CatalogName);
		try
		{
			using (new GeminiAdomdCommand())
			{
				dataSet = AdomdConnectionManager.GetSchemaDataSet("DISCOVER_CSDL_METADATA", val);
			}
			if (dataSet == null || dataSet.Tables.Count != 1)
			{
				return null;
			}
			DataTable dataTable = dataSet.Tables[0];
			if (dataTable.Rows == null || dataTable.Rows.Count != 1)
			{
				return null;
			}
			if (dataTable.Rows[0].ItemArray == null || dataTable.Rows[0].ItemArray.Length != 1)
			{
				return null;
			}
			return dataTable.Rows[0].ItemArray[0] as string;
		}
		catch (Exception)
		{
			throw;
		}
	}

	private static SqlSecureString GenerateSecureConnectionString(string connectionString, ExtendedAuthInfo extAuthInfo)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(connectionString);
		if (extAuthInfo.Type == ExtendedAuthInfoType.DBUserPwd)
		{
			if (extAuthInfo.AddDBUserPwd)
			{
				connectionStringBuilder["User ID"] = ((object)extAuthInfo.AccountId).ToString();
				connectionStringBuilder["Password"] = ((object)extAuthInfo.Password).ToString();
			}
			if (connectionStringBuilder.ContainsParameter("Integrated Security"))
			{
				connectionStringBuilder.RemoveParameter("Integrated Security");
			}
		}
		else
		{
			if (extAuthInfo.SetSSPI)
			{
				connectionStringBuilder["Integrated Security"] = "SSPI";
			}
			if (extAuthInfo.Type == ExtendedAuthInfoType.Cookie && extAuthInfo.Cookies.Length > 0)
			{
				connectionStringBuilder["Cookie"] = ((object)extAuthInfo.Cookies).ToString();
			}
		}
		connectionStringBuilder["Persist Security Info"] = "false";
		return new SqlSecureString(connectionStringBuilder.ToString());
	}

	public void RefreshMeasures()
	{
		measures = impl.InstantiateMeasureCollection();
		ErrorCache.RefreshKpiWarnings();
	}

	public void HandleProcessRecalc()
	{
		HandleProcessRecalc(skipImpactToTablesAnalyser: false);
	}

	public XmlaWarningCollection HandleProcessRecalc(bool skipImpactToTablesAnalyser)
	{
		if (!skipImpactToTablesAnalyser)
		{
			BeginImpactToTablesAnalyser();
		}
		try
		{
			return impl.DoProcessRecalc();
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message);
		}
		finally
		{
			if (!skipImpactToTablesAnalyser)
			{
				EndImpactToTablesAnalyser(refreshAffectedDimensions: true);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		Func<DataModelingSandbox> getSandbox = () => this;
		using ITelemetryScope scope = TelemetryFacade.CreateTelemetryScope(getSandbox, "DisposeDataModelingSandbox");
		TelemetryFacade.AddContextToTelemetryScope(() => this, "Disposed", () => disposed, scope, sensitive: false);
		if (disposed)
		{
			return;
		}
		if (disposing)
		{
			try
			{
				Close();
				if (roleCollection != null)
				{
					roleCollection.Dispose();
				}
				if (cacheManager != null)
				{
					cacheManager.Dispose();
					cacheManager = null;
				}
				if (sandboxErrorCache != null)
				{
					sandboxErrorCache.Dispose();
				}
				if (secureConnectionStringCollection != null)
				{
					foreach (SqlSecureString value in secureConnectionStringCollection.Values)
					{
						if (value != (SqlSecureString)null)
						{
							value.Dispose();
						}
					}
					secureConnectionStringCollection.Clear();
				}
				if (secureImpersonationPasswords != null)
				{
					foreach (SqlSecureString value2 in secureImpersonationPasswords.Values)
					{
						if (value2 != (SqlSecureString)null)
						{
							value2.Dispose();
						}
					}
					secureImpersonationPasswords.Clear();
				}
				if (safeControlPlaceHolder != null)
				{
					safeControlPlaceHolder.Dispose();
				}
				if (relationshipDetectionWorker != null)
				{
					relationshipDetectionWorker.Dispose();
				}
			}
			catch (Exception)
			{
			}
		}
		disposed = true;
	}

	public void HandleRegionalSettingsChange()
	{
		if (Tables.Count == 0)
		{
			return;
		}
		SandboxTransactionProperties sandboxTransactionProperties = new SandboxTransactionProperties();
		sandboxTransactionProperties.Cancellability = TransactionCancellability.Never;
		sandboxTransactionProperties.UIRefreshBehavior = TransactionUIRefreshBehavior.Never;
		foreach (DataModelingTable item in Tables.ToList())
		{
			Dictionary<string, FormatInformation> dictionary = new Dictionary<string, FormatInformation>();
			foreach (DataModelingColumn column in item.Columns)
			{
				if (column.IsRowNumber)
				{
					continue;
				}
				FormatInformation formatInformation = column.FormatInformation;
				if (formatInformation != null)
				{
					FormatInformation newFormatInformation = null;
					if (FormatInformation.ChangeFormatInformationLocale(formatInformation, CultureInfo.CurrentCulture, out newFormatInformation))
					{
						dictionary.Add(column.Name, newFormatInformation);
					}
				}
			}
			if (dictionary.Count > 0)
			{
				using SandboxTransaction sandboxTransaction = CreateTransaction(sandboxTransactionProperties);
				item.ApplyColumnsFormatting(dictionary);
				sandboxTransaction.Commit();
			}
		}
		SandboxTransaction sandboxTransaction2 = null;
		try
		{
			foreach (DataModelingMeasure measure in measures)
			{
				if (!(measure is DataModelingUserMeasure))
				{
					continue;
				}
				FormatInformation formatInformation2 = measure.FormatInformation;
				FormatInformation newFormatInformation2 = null;
				if (FormatInformation.ChangeFormatInformationLocale(formatInformation2, CultureInfo.CurrentCulture, out newFormatInformation2))
				{
					if (sandboxTransaction2 == null)
					{
						sandboxTransaction2 = CreateTransaction(sandboxTransactionProperties);
						measures.SuspendUpdate();
					}
					((DataModelingUserMeasure)measure).FormatInformation = newFormatInformation2;
				}
			}
			if (sandboxTransaction2 != null)
			{
				measures.ResumeUpdate();
				sandboxTransaction2.Commit();
			}
		}
		finally
		{
			sandboxTransaction2?.Dispose();
		}
	}

	public string SerializeErrors()
	{
		SerializedSandboxErrorCache serializedSandboxErrorCache = new SerializedSandboxErrorCache();
		serializedSandboxErrorCache.ErrorCacheDictionary = sandboxErrorCache.GetWarningDictionary();
		serializedSandboxErrorCache.LastProcessedTime = DateTime.Now;
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(SerializedSandboxErrorCache));
		using MemoryStream memoryStream = new MemoryStream();
		XmlDictionaryWriter xmlDictionaryWriter = XmlDictionaryWriter.CreateTextWriter(memoryStream);
		dataContractSerializer.WriteObject(xmlDictionaryWriter, serializedSandboxErrorCache);
		xmlDictionaryWriter.Flush();
		memoryStream.Position = 0L;
		return new StreamReader(memoryStream, Encoding.UTF8).ReadToEnd();
	}

	public string PasteNewTable(string baseTableName, object[] headers, string htmlContent, bool useExcelFormat, bool firstRowAsHeaders, CopyPasteActionType copyPasteType)
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		Func<DataModelingSandbox> getSandbox = () => this;
		using ITelemetryScope scope = TelemetryFacade.CreateTelemetryScope(getSandbox, "PasteNewTable");
		TelemetryFacade.AddContextToTelemetryScope(() => this, "UseExcelFormat", () => useExcelFormat, scope, sensitive: false);
		TelemetryFacade.AddContextToTelemetryScope(() => this, "FirstRowAsHeaders", () => firstRowAsHeaders, scope, sensitive: false);
		TelemetryFacade.AddContextToTelemetryScope(() => this, "CopyPasteType", () => copyPasteType, scope, sensitive: false);
		PushedDataTable pushedDataTable = new PushedDataTable(this);
		string validTableName = GetValidTableName(baseTableName);
		PushedDataInfo pushedDataInfo = pushedDataTable.CreateTable(validTableName, headers, htmlContent, useExcelFormat, firstRowAsHeaders, copyPasteType);
		RegisterImpactCreate(new ObjectPath(new string[2] { "Tables", validTableName }));
		lock (transactionSyncObject)
		{
			if (currentTransaction != null)
			{
				currentTransaction.AddPushedDataInfo(pushedDataInfo);
			}
		}
		return validTableName;
	}

	public string PasteNewTable(string baseTableName, string htmlContent, bool useExcelFormat, List<DataModelingColumnInfo> columnsInfoList, CopyPasteActionType copyPasteType)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		Func<DataModelingSandbox> getSandbox = () => this;
		using ITelemetryScope scope = TelemetryFacade.CreateTelemetryScope(getSandbox, "PasteNewTable");
		TelemetryFacade.AddContextToTelemetryScope(() => this, "UseExcelFormat", () => useExcelFormat, scope, sensitive: false);
		TelemetryFacade.AddContextToTelemetryScope(() => this, "CopyPasteType", () => copyPasteType, scope, sensitive: false);
		PushedDataTable pushedDataTable = new PushedDataTable(this);
		string validTableName = GetValidTableName(baseTableName);
		PushedDataInfo pushedDataInfo = pushedDataTable.CreateTable(validTableName, htmlContent, useExcelFormat, columnsInfoList, copyPasteType);
		RegisterImpactCreate(new ObjectPath(new string[2] { "Tables", validTableName }));
		lock (transactionSyncObject)
		{
			if (currentTransaction != null)
			{
				currentTransaction.AddPushedDataInfo(pushedDataInfo);
			}
		}
		return validTableName;
	}

	internal void SetDataSourceImpersonationMode(DataSource dataSource, ImpersonationMode impersonationMode)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		SandboxTransactionProperties sandboxTransactionProperties = new SandboxTransactionProperties();
		sandboxTransactionProperties.Cancellability = TransactionCancellability.Never;
		sandboxTransactionProperties.UIRefreshBehavior = TransactionUIRefreshBehavior.Always;
		using SandboxTransaction sandboxTransaction = CreateTransaction(sandboxTransactionProperties);
		UpdateConnectionImpersonation(((NamedComponent)dataSource).ID, new ImpersonationInfo(impersonationMode), updateDataSource: true);
		sandboxTransaction.Commit();
	}
}
