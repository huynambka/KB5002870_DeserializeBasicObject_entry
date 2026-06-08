using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Microsoft.AnalysisServices.Streaming.Callbacks;
using Microsoft.AnalysisServices.Streaming.Diagnostics;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

public class Database : IDatabase
{
	private struct InternalStatus
	{
		public int integerValue;

		public DatabaseStatus Value
		{
			get
			{
				return (DatabaseStatus)integerValue;
			}
			set
			{
				integerValue = (int)value;
			}
		}

		public DatabaseStatus CompareExchange(DatabaseStatus newValue, DatabaseStatus oldValue)
		{
			return (DatabaseStatus)Interlocked.CompareExchange(ref integerValue, (int)newValue, (int)oldValue);
		}

		public bool TrySet(DatabaseStatus newValue, DatabaseStatus oldValue)
		{
			return CompareExchange(newValue, oldValue) == oldValue;
		}
	}

	private sealed class Cloning : Database
	{
		private CloneDatabase cloneDatabase;

		private IConnection parentConn;

		internal Cloning(Guid imageId, Guid parentImageId, bool isReadOnly)
			: base(imageId, isReadOnly)
		{
			cloneDatabase = ServerPool.Interop.CloneDatabase;
			base.parentImageId = parentImageId;
		}

		internal override IConnection EstablishConnection()
		{
			return ServerPool.CreateConnection(base.ImageId, Create);
		}

		private void Clone()
		{
			try
			{
				if (parentConn == null)
				{
					throw new ArgumentNullException("this.parentConn");
				}
				Database database = parentConn.Database as Database;
				ServerPool.Diagnostics.LogMessage(Microsoft.AnalysisServices.Streaming.Diagnostics.TraceLevel.Medium, "Cloning database {0} ({1} on {2}) to {3} ({4} on {5}).", parentImageId, database.Name, database.Server.Name, base.ImageId, base.Name, base.Server.Name);
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				cloneDatabase(server.Name, database.Name, base.Name);
				stopwatch.Stop();
				object usageHandle = WorkbookModelUsageWrapper.Clone(database.UsageHandle, base.Server.Name, base.Name, base.LoadedBy, (int)base.MemoryUsage, 0, (int)(stopwatch.ElapsedMilliseconds / 1000));
				base.UsageHandle = usageHandle;
			}
			finally
			{
				if (parentConn != null)
				{
					parentConn.Dispose();
					parentConn = null;
				}
			}
		}

		private Allocation Create()
		{
			IConnection connection = null;
			connection = ServerPool.CreateConnection(parentImageId);
			Database database = connection.Database as Database;
			itemId = database.ItemId;
			memoryUsage = database.MemoryUsage;
			OperationRequirements operationRequirements = new OperationRequirements();
			operationRequirements.MinimumMemory = memoryUsage;
			OperationRequirements requirements = operationRequirements;
			LoadBalancedOperation loadBalancedOperation = LoadBalancer.GetLoadBalancedOperation(database.Server, requirements);
			AssociateWithServerAndName(loadBalancedOperation.Server, base.Location, ServerPool.ServiceId);
			Action onLoad = (Action)Delegate.Combine(new Action(Clone), new Action(loadBalancedOperation.EndKeepAlive));
			Action onDispose = loadBalancedOperation.Dispose;
			parentConn = connection;
			return new Allocation(this, onLoad, onDispose);
		}
	}

	private class DatabaseFactory : IDatabaseFactory
	{
		public IDatabase CreateCloningDatabase(Guid imageId, Guid parentImageId, bool isReadOnly, string tenantName, string parentDatabaseUri)
		{
			return new Cloning(imageId, parentImageId, isReadOnly);
		}

		public IDatabase CreateDatabase(Guid imageId, bool isReadOnly, string tenantName, string loadedDatabaseUri)
		{
			return new Database(imageId, isReadOnly);
		}

		public IDatabase CreateLoadingDatabase(Guid imageId, Guid itemId, Stream workbookStream, bool isReadOnly, string tenantName)
		{
			return new Loading(imageId, workbookStream.Length, itemId, isReadOnly);
		}
	}

	private sealed class Loading : Database
	{
		private LoadDatabase loadDatabase;

		internal Loading(Guid imageId, long streamLength, Guid itemId, bool isReadOnly)
			: base(imageId, isReadOnly)
		{
			if (streamLength <= 0)
			{
				throw new ArgumentOutOfRangeException("streamLength");
			}
			memoryUsage = EstimateMemoryUsageFromStreamLength(streamLength);
			base.itemId = itemId;
			loadDatabase = Microsoft.AnalysisServices.Streaming.ServerPool.Interop.LoadDatabase;
			parentImageId = Guid.Empty;
		}

		internal override IConnection EstablishConnection()
		{
			return Microsoft.AnalysisServices.Streaming.ServerPool.OnPremise.CreateConnection(base.ImageId, Create);
		}

		public void Load()
		{
			ServerPool.Diagnostics.LogMessage(Microsoft.AnalysisServices.Streaming.Diagnostics.TraceLevel.Medium, "Loading image {0} into database {1} on server {2}", base.ImageId, base.Name, base.Server.Name);
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			loadDatabase(base.Server.Name, base.Name, base.IsReadOnly);
			stopwatch.Stop();
			object usageHandle = WorkbookModelUsageWrapper.Load(base.Server.Name, base.Name, base.Location, base.ImageId.ToString(), base.Version, base.LoadedBy, (int)base.MemoryUsage, (int)base.MemoryUsage, 0, (int)(stopwatch.ElapsedMilliseconds / 1000));
			base.UsageHandle = usageHandle;
		}

		private Allocation Create()
		{
			OperationRequirements operationRequirements = new OperationRequirements();
			operationRequirements.MinimumMemory = memoryUsage;
			OperationRequirements requirements = operationRequirements;
			LoadBalancedOperation loadBalancedOperation = LoadBalancer.GetLoadBalancedOperation(requirements);
			AssociateWithServerAndName(loadBalancedOperation.Server, base.Location, ServerPool.ServiceId);
			Action onLoad = (Action)Delegate.Combine(new Action(Load), new Action(loadBalancedOperation.EndKeepAlive));
			Action onDispose = loadBalancedOperation.Dispose;
			return new Allocation(this, onLoad, onDispose);
		}

		private static long EstimateMemoryUsageFromStreamLength(long streamLength)
		{
			return streamLength * 3 / 2;
		}
	}

	private Guid imageId;

	private Guid itemId;

	private string location;

	private long memoryUsage;

	private string name;

	private Guid parentImageId;

	private Server server;

	private InternalStatus status;

	private int version;

	private object modelUsageHandle;

	private string loadedBy;

	private static readonly IDatabaseFactory factory = new DatabaseFactory();

	public string Location
	{
		get
		{
			return location;
		}
		set
		{
			location = value;
		}
	}

	public int Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
		}
	}

	public bool IsReadOnly { get; private set; }

	public string LoadedBy
	{
		get
		{
			return loadedBy;
		}
		set
		{
			loadedBy = value;
		}
	}

	public string LoadedByUserId { get; set; }

	public bool UnattendedRefresh { get; set; }

	public Guid ImageId => imageId;

	public Guid ItemId => itemId;

	public long MemoryUsage
	{
		get
		{
			return memoryUsage;
		}
		internal set
		{
			memoryUsage = value;
		}
	}

	public string Name => name;

	public Guid ParentImageId => parentImageId;

	public Server Server => server;

	string IDatabase.Server => server.Name;

	public object UsageHandle
	{
		get
		{
			return modelUsageHandle;
		}
		private set
		{
			modelUsageHandle = value;
		}
	}

	internal static IDatabaseFactory Factory => factory;

	private Database(Guid imageId, bool readOnly)
	{
		if (imageId == Guid.Empty)
		{
			throw new ArgumentException("ImageId cannot be empty GUID.");
		}
		this.imageId = imageId;
		status.Value = DatabaseStatus.Uninitialized;
		IsReadOnly = readOnly;
	}

	IConnection IDatabase.Connect(DatabaseConnectionProperties props)
	{
		if (props.Timeout.HasValue && props.Timeout <= TimeSpan.Zero)
		{
			throw new ArgumentOutOfRangeException("props.Timeout", "Parameter must be positive or null.");
		}
		if (props.Retries.HasValue && props.Retries < 0)
		{
			throw new ArgumentOutOfRangeException("props.Retries", "Parameter must be non-negative.");
		}
		if (!ServerPool.IsInitialized)
		{
			throw new InvalidOperationException("Cannot connect to an uninitialized server pool.");
		}
		using (Operation.Push())
		{
			Operation.Current.Retries = props.Retries;
			if (props.Timeout.HasValue)
			{
				Operation current = Operation.Current;
				DateTime utcNow = DateTime.UtcNow;
				TimeSpan? timeout = props.Timeout;
				current.UtcTimeout = utcNow + timeout;
			}
			return ConnectWithoutOperationSetup();
		}
	}

	private IConnection ConnectWithoutOperationSetup()
	{
		ServerPool.Diagnostics.LogMessage(Microsoft.AnalysisServices.Streaming.Diagnostics.TraceLevel.Medium, "Establishing connection to image {0} for {1} (version {2}). Item = {3}; Parent = {4}; MemoryUsage = {5}", ImageId, Location, Version, ItemId, ParentImageId, memoryUsage);
		status.TrySet(DatabaseStatus.Initializing, DatabaseStatus.Uninitialized);
		IConnection result = EstablishConnection();
		status.TrySet(DatabaseStatus.Online, DatabaseStatus.Initializing);
		return result;
	}

	internal virtual IConnection EstablishConnection()
	{
		return ServerPool.CreateConnection(imageId);
	}

	private void AssociateWithServerAndName(Server server, string path, Guid serviceId)
	{
		name = GenerateName(path, serviceId);
		this.server = server;
		this.server.AddDatabase(this);
	}

	private static string GenerateName(string path, Guid serviceId)
	{
		string filename = null;
		if (path != null && !TryParseUriAndGetFilename(path, out filename))
		{
			TryParseFilename(path, out filename);
		}
		if (filename == null)
		{
			filename = "Untitled";
		}
		DatabaseNameBuilder databaseNameBuilder = new DatabaseNameBuilder();
		databaseNameBuilder.FriendlyName = filename;
		databaseNameBuilder.ServiceId = serviceId;
		DatabaseNameBuilder databaseNameBuilder2 = databaseNameBuilder;
		return databaseNameBuilder2.ToString();
	}

	private static bool TryParseUriAndGetFilename(string value, out string filename)
	{
		if (TryParseUri(value, out var uri) && TryParseFilename(uri.AbsolutePath, out var filename2))
		{
			filename = filename2;
			return true;
		}
		filename = null;
		return false;
	}

	private static bool TryParseUri(string value, out Uri uri)
	{
		try
		{
			uri = new Uri(value);
			return true;
		}
		catch (UriFormatException)
		{
			uri = null;
			return false;
		}
	}

	private static bool TryParseFilename(string value, out string filename)
	{
		try
		{
			filename = Path.GetFileNameWithoutExtension(value);
			return true;
		}
		catch (ArgumentException)
		{
			filename = null;
			return false;
		}
	}
}
