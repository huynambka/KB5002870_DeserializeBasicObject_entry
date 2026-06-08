using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Streaming.Diagnostics;
using Microsoft.AnalysisServices.Streaming.Internal;
using Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

public sealed class Server : IEquatable<Server>
{
	[Flags]
	private enum ServerStatus
	{
		Available = 0,
		Uninitialized = 1,
		NotFound = 2,
		ConfigurationError = 4,
		InsufficientPermission = 0x10000,
		WrongDeploymentMode = 0x20000,
		WrongVersion = 0x40000
	}

	private const ServerStatus SpecificConfigurationErrorFlags = ServerStatus.InsufficientPermission | ServerStatus.WrongDeploymentMode | ServerStatus.WrongVersion;

	private static string DEFAULT_INSTANCE_NAME = "MSSQLSERVER";

	private ConcurrentSet<Database> databases;

	private string name;

	private volatile ServerMemoryStatistics memoryStatistics;

	private Lock memoryStatisticsLock;

	private int statusValue;

	public static readonly TimeSpan AmoConnectionTimeout = TimeSpan.FromSeconds(20.0);

	private volatile BaseTask initializationTask;

	public IEnumerable<Database> Databases => databases.ToArray();

	public ServerMemoryStatistics Memory
	{
		get
		{
			if (memoryStatistics == null)
			{
				throw new InvalidOperationException("Memory statistics have not been gathered for this machine.");
			}
			return memoryStatistics;
		}
		internal set
		{
			using (memoryStatisticsLock.Acquire())
			{
				if (memoryStatistics.Timestamp < value.Timestamp)
				{
					memoryStatistics = value;
				}
			}
		}
	}

	public string Name => name;

	public string Host
	{
		get
		{
			string[] array = Name.Split('\\', ':');
			string text = array[0];
			if (text == ".")
			{
				text = Environment.MachineName;
			}
			return array[0];
		}
	}

	public string Instance
	{
		get
		{
			string[] array = Name.Split(new char[1] { '\\' }, 2);
			if (array.Length < 2)
			{
				return DEFAULT_INSTANCE_NAME;
			}
			return array[1];
		}
	}

	public bool IsAzure => false;

	public bool Available => statusValue == 0;

	public bool Initialized
	{
		get
		{
			return !CheckBits(ServerStatus.Uninitialized);
		}
		private set
		{
			SetBits(ServerStatus.Uninitialized, !value);
		}
	}

	public bool ConfigurationError => CheckBits(ServerStatus.ConfigurationError);

	public bool InsufficientPermission
	{
		get
		{
			return CheckBits(ServerStatus.InsufficientPermission);
		}
		private set
		{
			SetBits(ServerStatus.InsufficientPermission, value);
		}
	}

	public bool NotFound
	{
		get
		{
			return CheckBits(ServerStatus.NotFound);
		}
		internal set
		{
			SetBits(ServerStatus.NotFound, value);
		}
	}

	public string Status => ((ServerStatus)statusValue).ToString();

	public bool WrongDeploymentMode
	{
		get
		{
			return CheckBits(ServerStatus.WrongDeploymentMode);
		}
		private set
		{
			SetBits(ServerStatus.WrongDeploymentMode, value);
		}
	}

	public bool WrongVersion
	{
		get
		{
			return CheckBits(ServerStatus.WrongVersion);
		}
		private set
		{
			SetBits(ServerStatus.WrongVersion, value);
		}
	}

	internal bool IsInitializationRunning => initializationTask != null;

	internal WaitHandle InitializationWaitHandle => initializationTask?.StateWaitHandles[TaskState.Stopped];

	private string PerfCounterRoot
	{
		get
		{
			string instance = Instance;
			if (instance.Equals(DEFAULT_INSTANCE_NAME))
			{
				return "MSAS13";
			}
			return "MSOLAP$" + instance;
		}
	}

	internal Server(string name)
	{
		InitializeStatus();
		databases = new ConcurrentSet<Database>();
		memoryStatistics = new ServerMemoryStatistics();
		memoryStatisticsLock = Lock.CreateSpinLock();
		this.name = name;
	}

	internal void AddDatabase(Database database)
	{
		databases.TryAdd(database);
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		Server server = obj as Server;
		if (server == null)
		{
			return false;
		}
		return Equals(server);
	}

	public bool Equals(Server other)
	{
		if ((object)other == null)
		{
			return false;
		}
		return Name.Equals(other.Name);
	}

	public override int GetHashCode()
	{
		return Name.GetHashCode();
	}

	public bool MeetsRequirements(OperationRequirements requirements)
	{
		ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Server {0}({1}) {2} requirements ({3}).", Name, Memory.AvailableHighLimit + Memory.Shrinkable, (Memory.AvailableHighLimit + Memory.Shrinkable >= requirements.MinimumMemory) ? "meets" : "does not meet", requirements.MinimumMemory);
		return Memory.AvailableHighLimit + Memory.Shrinkable >= requirements.MinimumMemory;
	}

	public override string ToString()
	{
		return Name;
	}

	public static bool operator ==(Server a, Server b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(Server a, Server b)
	{
		return !a.Equals(b);
	}

	private void InitializeStatus()
	{
		statusValue = 1;
	}

	private bool CheckBits(ServerStatus bits)
	{
		return ((uint)statusValue & (uint)bits) == (uint)bits;
	}

	private void SetBits(ServerStatus bits, bool value)
	{
		bits = SetInterrelatedBits(bits, value);
		ServerStatus serverStatus;
		ServerStatus serverStatus3;
		do
		{
			serverStatus = (ServerStatus)Thread.VolatileRead(ref statusValue);
			ServerStatus serverStatus2 = (value ? (serverStatus | bits) : (serverStatus & ~bits));
			int value2 = (int)serverStatus2;
			int comparand = (int)serverStatus;
			serverStatus3 = (ServerStatus)Interlocked.CompareExchange(ref statusValue, value2, comparand);
		}
		while (serverStatus != serverStatus3);
	}

	private static ServerStatus SetInterrelatedBits(ServerStatus bits, bool value)
	{
		if (!value && (bits & ServerStatus.ConfigurationError) == ServerStatus.ConfigurationError)
		{
			bits |= ServerStatus.InsufficientPermission | ServerStatus.WrongDeploymentMode | ServerStatus.WrongVersion;
		}
		else if (value && (bits & (ServerStatus.InsufficientPermission | ServerStatus.WrongDeploymentMode | ServerStatus.WrongVersion)) != ServerStatus.Available)
		{
			bits |= ServerStatus.ConfigurationError;
		}
		return bits;
	}

	internal void RegisterInitializationTask(BaseTask task)
	{
		task.StateChanged += OnInitializationTaskStateChange;
	}

	private void OnInitializationTaskStateChange(object sender, TaskStateChangedEventArgs args)
	{
		switch (args.NewState)
		{
		case TaskState.Running:
			initializationTask = (BaseTask)sender;
			break;
		case TaskState.Stopped:
			initializationTask = null;
			break;
		case TaskState.Pending:
			break;
		}
	}

	private bool CheckAdministratorAccess(Server amoServer)
	{
		Role val = null;
		try
		{
			val = amoServer.Roles["administrators"];
			ServerPool.Diagnostics.LogMessage(TraceLevel.Medium, "--> Check Administrator Access ({0}): Pass.", Name);
			InsufficientPermission = false;
			return true;
		}
		catch
		{
			ServerPool.Diagnostics.LogMessage(TraceLevel.Monitorable, "--> Check Administrator Access ({0}): Fail.", Name);
			InsufficientPermission = true;
			return false;
		}
		finally
		{
			if (val != null)
			{
				((Component)(object)val).Dispose();
				val = null;
			}
		}
	}

	private bool CheckServerDeploymentMode(Server amoServer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ServerMode serverMode = ((Server)amoServer).ServerMode;
		if ((int)serverMode == 1)
		{
			ServerPool.Diagnostics.LogMessage(TraceLevel.Medium, "--> Check Deployment Mode ({0}): Pass.", Name);
			WrongDeploymentMode = false;
			return true;
		}
		ServerPool.Diagnostics.LogMessage(TraceLevel.Monitorable, "--> Check Deployment Mode ({0}): Fail (Expected: {1}, Actual: {2}).", Name, (object)(ServerMode)1, serverMode);
		WrongDeploymentMode = true;
		return false;
	}

	private bool CheckServerVersion(Server amoServer)
	{
		Version minimumEngineVersion = ServerPool.MinimumEngineVersion;
		Version version = new Version(((Server)amoServer).Version);
		if (version >= minimumEngineVersion)
		{
			ServerPool.Diagnostics.LogMessage(TraceLevel.Medium, "--> Check Server Version ({0}): Pass ({1} >= {2}).", Name, version, minimumEngineVersion);
			WrongVersion = false;
			return true;
		}
		ServerPool.Diagnostics.LogMessage(TraceLevel.Monitorable, "--> Check Server Version ({0}): Fail (Expected: >={1}, Actual: {2}).", Name, minimumEngineVersion, version);
		WrongVersion = true;
		return false;
	}

	internal void AssertServerConfiguration(CancellationToken ctx)
	{
		Server val = Connect(ctx, schedulePingTaskOnFailure: false);
		try
		{
			AssertServerConfiguration(val, ctx);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void AssertServerConfiguration(Server amoServer, CancellationToken ctx)
	{
		ServerPool.Diagnostics.LogMessage(TraceLevel.Medium, "Checking Server Configuration ({0}) ...", Name);
		bool flag = CheckAdministratorAccess(amoServer);
		ctx.ThrowIfCancellationRequested();
		flag &= CheckServerVersion(amoServer);
		ctx.ThrowIfCancellationRequested();
		flag &= CheckServerDeploymentMode(amoServer);
		ctx.ThrowIfCancellationRequested();
		if (flag)
		{
			ServerPool.Diagnostics.LogMessage(TraceLevel.Medium, "Check Server Configuration ({0}): Pass.", Name);
			return;
		}
		ServerPool.Diagnostics.LogMessage(TraceLevel.Monitorable, "Check Server Configuration ({0}): Fail ({1}).", Name, Status);
		throw new ServerConfigurationException(this);
	}

	internal IDisposable KeepAlive()
	{
		return (IDisposable)Connect();
	}

	private Server Connect()
	{
		return Connect(null);
	}

	private Server Connect(CancellationToken? ctx)
	{
		return Connect(ctx, schedulePingTaskOnFailure: true);
	}

	private Server Connect(CancellationToken? ctx, bool schedulePingTaskOnFailure)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder();
		oleDbConnectionStringBuilder.DataSource = Name;
		oleDbConnectionStringBuilder.Add("Timeout", ((int)AmoConnectionTimeout.TotalSeconds).ToString());
		string applicationName = ServerPool.ApplicationName;
		if (!string.IsNullOrWhiteSpace(applicationName))
		{
			oleDbConnectionStringBuilder.Add("Application Name", applicationName);
		}
		Server val = null;
		try
		{
			val = new Server();
			((Server)val).Connect(oleDbConnectionStringBuilder.ConnectionString);
			NotFound = false;
			return val;
		}
		catch
		{
			((Component)(object)val)?.Dispose();
			NotFound = true;
			if (schedulePingTaskOnFailure && (!ctx.HasValue || !ctx.Value.IsCancellationRequested))
			{
				ServerPool.TaskScheduler.Schedule(new PingTask(this), ctx);
			}
			throw;
		}
	}

	internal void DropDatabase(string databaseName, CancellationToken ctx)
	{
		Server val = null;
		Database val2 = null;
		try
		{
			ctx.ThrowIfCancellationRequested();
			val = Connect(ctx);
			ctx.ThrowIfCancellationRequested();
			val2 = val.Databases[databaseName];
			ctx.ThrowIfCancellationRequested();
			((MajorObject)val2).Drop();
		}
		catch (AmoException)
		{
		}
		finally
		{
			if (val2 != null)
			{
				((Component)(object)val2).Dispose();
				val2 = null;
			}
			if (val != null)
			{
				((Component)(object)val).Dispose();
				val = null;
			}
		}
	}

	internal void DeleteDatabase(Database database, CancellationToken ctx)
	{
		databases.Remove(database);
	}

	private IDictionary<string, long> GetDatabaseMemoryConsumption(Server amoServer)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		if (IsAzure)
		{
			return dictionary;
		}
		AdomdConnection val = new AdomdConnection(((Server)amoServer).ConnectionString);
		try
		{
			val.Open();
			AdomdCommand val2 = new AdomdCommand("select OBJECT_PARENT_PATH,OBJECT_MEMORY_NONSHRINKABLE from $system.discover_object_memory_usage", val);
			try
			{
				AdomdDataReader val3 = val2.ExecuteReader();
				try
				{
					while (val3.Read())
					{
						if (val3.IsDBNull(0))
						{
							continue;
						}
						string text = val3.GetString(0);
						string text2 = ToString() + ".Databases.";
						if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
						{
							text = text.Remove(0, text2.Length);
							string key = text.Split(new char[1] { '.' }, 2)[0];
							if (!dictionary.TryGetValue(key, out var value))
							{
								value = 0L;
							}
							dictionary[key] = value + val3.GetInt64(1);
						}
					}
					return dictionary;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private IEnumerable<string> GetUnknownDatabases(Guid serviceId, Server amoServer)
	{
		try
		{
			Database[] array = ((IEnumerable)amoServer.Databases).Cast<Database>().ToArray();
			foreach (Database amoDatabase in array)
			{
				Database val = amoDatabase;
				try
				{
					if (DatabaseNameBuilder.TryParse(((NamedComponent)amoDatabase).Name, out var nameBuilder) && nameBuilder.ServiceId == serviceId && !Databases.Select((Database db) => db.Name.ToUpperInvariant()).Contains(((NamedComponent)amoDatabase).Name.ToUpperInvariant()))
					{
						yield return ((NamedComponent)amoDatabase).Name;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		finally
		{
		}
	}

	internal void UpdateMemory(CancellationToken ctx)
	{
		ctx.ThrowIfCancellationRequested();
		Server val = Connect(ctx);
		try
		{
			UpdateMemory(val, ctx);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void UpdateMemory(Server amoServer, CancellationToken ctx)
	{
		ctx.ThrowIfCancellationRequested();
		UpdateServerMemoryConsumption(amoServer);
		ctx.ThrowIfCancellationRequested();
		UpdateDatabaseMemoryConsumption(amoServer);
	}

	internal void Initialize(Guid serviceId, CancellationToken ctx)
	{
		ctx.ThrowIfCancellationRequested();
		Server val = Connect(ctx);
		try
		{
			ctx.ThrowIfCancellationRequested();
			AssertServerConfiguration(val, ctx);
			UpdateMemory(val, ctx);
			ctx.ThrowIfCancellationRequested();
			string[] array = GetUnknownDatabases(serviceId, val).ToArray();
			string[] array2 = array;
			foreach (string databaseName in array2)
			{
				ctx.ThrowIfCancellationRequested();
				BaseTask task = new DropDatabaseTask(databaseName, this);
				ServerPool.TaskScheduler.Schedule(task, ctx);
			}
			ctx.ThrowIfCancellationRequested();
			BaseTask task2 = MemoryTask.NextTask(this);
			ServerPool.TaskScheduler.Schedule(task2, ctx);
			Initialized = true;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void UpdateDatabaseMemoryConsumption(Server amoServer)
	{
		if (IsAzure)
		{
			return;
		}
		IDictionary<string, long> databaseMemoryConsumption = GetDatabaseMemoryConsumption(amoServer);
		foreach (Database database in Databases)
		{
			if (!databaseMemoryConsumption.TryGetValue(database.Name, out var value))
			{
				value = 0L;
			}
			database.MemoryUsage = value;
			ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "UpdateDatabaseMemoryConsumption {0}({1}): {2}", ((object)amoServer).ToString(), database.Name, database.MemoryUsage);
		}
	}

	private void UpdateServerMemoryConsumption(Server amoServer)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		if (IsAzure)
		{
			return;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "\r\nselect PERF_COUNTER_NAME, PERF_COUNTER_VALUE from\r\nsystemrestrictschema($system.discover_performance_counters,\r\n    PERF_COUNTER_NAME='\\{0}:Memory\\Memory Limit High KB', \r\n    PERF_COUNTER_NAME='\\{0}:Memory\\Memory Limit Low KB',\r\n    PERF_COUNTER_NAME='\\{0}:Memory\\Memory Usage KB',\r\n    PERF_COUNTER_NAME='\\{0}:Memory\\Cleaner Memory shrinkable KB')", new object[1] { PerfCounterRoot });
		long? num = null;
		long? num2 = null;
		long shrinkable = 0L;
		long? num3 = null;
		DateTime utcNow = DateTime.UtcNow;
		AdomdConnection val = new AdomdConnection(((Server)amoServer).ConnectionString);
		try
		{
			val.Open();
			AdomdCommand val2 = new AdomdCommand(text, val);
			try
			{
				AdomdDataReader val3 = val2.ExecuteReader();
				try
				{
					while (val3.Read())
					{
						string text2 = val3.GetString(0);
						switch (text2.Substring(text2.LastIndexOf('\\') + 1))
						{
						case "Memory Limit High KB":
							num = val3.GetInt64(1) * 1024;
							break;
						case "Memory Limit Low KB":
							num2 = val3.GetInt64(1) * 1024;
							break;
						case "Memory Usage KB":
							num3 = val3.GetInt64(1) * 1024;
							break;
						case "Cleaner Memory Shrinkable KB":
							shrinkable = val3.GetInt64(1) * 1024;
							break;
						}
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ServerMemoryStatistics serverMemoryStatistics = new ServerMemoryStatistics();
		serverMemoryStatistics.HighLimit = num.Value;
		serverMemoryStatistics.LowLimit = num2.Value;
		serverMemoryStatistics.Shrinkable = shrinkable;
		serverMemoryStatistics.Usage = num3.Value;
		serverMemoryStatistics.Timestamp = utcNow;
		ServerMemoryStatistics serverMemoryStatistics2 = (Memory = serverMemoryStatistics);
		ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "UpdateServerMemoryConsumption {0}: {1}", ((object)amoServer).ToString(), serverMemoryStatistics2.ToString());
	}
}
