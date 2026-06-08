using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.AnalysisServices.Streaming.Diagnostics;
using Microsoft.AnalysisServices.Streaming.Internal;
using Microsoft.AnalysisServices.Streaming.Interop;
using Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;
using Microsoft.Excel.Streaming;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

internal sealed class ServerPool : IServerPool, IBaseServerPool, IDisposable
{
	private static class Errors
	{
		public static InvalidOperationException NotInitialized => new InvalidOperationException(SR.ServerPoolErrors_NotInitialized);
	}

	private abstract class ConfigurationLockWrapper
	{
		private class Token : IDisposable
		{
			private ConfigurationLockWrapper wrapper;

			public Token(ConfigurationLockWrapper wrapper)
			{
				this.wrapper = wrapper;
			}

			public void Dispose()
			{
				wrapper.ExitLock();
			}
		}

		private ServerPool serverPool;

		private Token token;

		protected ServerPool ServerPool => serverPool;

		protected ConfigurationLockWrapper(ServerPool serverPool)
		{
			this.serverPool = serverPool;
			token = new Token(this);
		}

		protected abstract void EnterLock();

		protected abstract void ExitLock();

		public IDisposable Acquire()
		{
			serverPool.EnsureNotDisposed();
			EnterLock();
			try
			{
				serverPool.EnsureNotDisposed();
				return token;
			}
			catch
			{
				ExitLock();
				throw;
			}
		}
	}

	private class ConfigurationReaderLockWrapper : ConfigurationLockWrapper
	{
		private ReaderWriterLockSlim rwlock;

		public ConfigurationReaderLockWrapper(ServerPool serverPool, ReaderWriterLockSlim rwlock)
			: base(serverPool)
		{
			this.rwlock = rwlock;
		}

		protected override void EnterLock()
		{
			rwlock.EnterReadLock();
		}

		protected override void ExitLock()
		{
			rwlock.ExitReadLock();
		}
	}

	private class ConfigurationUpgradeableReaderLockWrapper : ConfigurationLockWrapper
	{
		private ReaderWriterLockSlim rwlock;

		public ConfigurationUpgradeableReaderLockWrapper(ServerPool serverPool, ReaderWriterLockSlim rwlock)
			: base(serverPool)
		{
			this.rwlock = rwlock;
		}

		protected override void EnterLock()
		{
			rwlock.EnterUpgradeableReadLock();
		}

		protected override void ExitLock()
		{
			rwlock.ExitUpgradeableReadLock();
		}
	}

	private class ConfigurationWriterLockWrapper : ConfigurationLockWrapper
	{
		private ReaderWriterLockSlim rwlock;

		public ConfigurationWriterLockWrapper(ServerPool serverPool, ReaderWriterLockSlim rwlock)
			: base(serverPool)
		{
			this.rwlock = rwlock;
		}

		protected override void EnterLock()
		{
			rwlock.EnterReadLock();
		}

		protected override void ExitLock()
		{
			rwlock.ExitReadLock();
		}
	}

	private class ConfigurationDisposerLockWrapper : ConfigurationLockWrapper
	{
		private ReaderWriterLockSlim rwlock;

		public ConfigurationDisposerLockWrapper(ServerPool serverPool)
			: base(serverPool)
		{
			rwlock = null;
		}

		protected override void EnterLock()
		{
			rwlock = Interlocked.Exchange(ref base.ServerPool.configurationLock, null);
			if (rwlock != null)
			{
				rwlock.EnterWriteLock();
			}
		}

		protected override void ExitLock()
		{
			if (rwlock == null)
			{
				return;
			}
			bool flag = true;
			while (flag)
			{
				rwlock.ExitWriteLock();
				try
				{
					rwlock.Dispose();
					flag = false;
				}
				catch (SynchronizationLockException)
				{
					rwlock.EnterWriteLock();
				}
			}
			rwlock = null;
		}
	}

	private sealed class ServerCollection : ICollection<string>, IEnumerable<string>, IEnumerable
	{
		private Dictionary<string, Server> dictionary;

		private ServerPool serverPool;

		private Guid? serviceId;

		public ICollection<Server> ServerValues => dictionary.Values;

		private bool IsInitialized => serviceId.HasValue;

		public int Count
		{
			get
			{
				using (serverPool.ConfigurationReaderLock.Acquire())
				{
					return dictionary.Count;
				}
			}
		}

		public bool IsReadOnly
		{
			get
			{
				using (serverPool.ConfigurationReaderLock.Acquire())
				{
					return ((ICollection<KeyValuePair<string, Server>>)dictionary).IsReadOnly;
				}
			}
		}

		public ServerCollection(ServerPool serverPool)
		{
			dictionary = new Dictionary<string, Server>();
			this.serverPool = serverPool;
			serviceId = null;
		}

		public void Initialize(Guid serviceId)
		{
			this.serviceId = serviceId;
		}

		public void ReplaceValues(IEnumerable<string> newValues)
		{
			using (serverPool.ConfigurationUpgradeableReaderLock.Acquire())
			{
				if (!IsInitialized)
				{
					throw Errors.NotInitialized;
				}
				newValues = newValues.Distinct();
				IEnumerable<string> enumerable = dictionary.Keys.ToArray();
				string[] array = newValues.Except(enumerable).ToArray();
				string[] array2 = enumerable.Except(newValues).ToArray();
				if (array.Length <= 0 && array2.Length <= 0)
				{
					return;
				}
				using (serverPool.ConfigurationWriterLock.Acquire())
				{
					string[] array3 = array2;
					foreach (string value in array3)
					{
						RemoveWithoutChecks(value);
					}
					string[] array4 = array;
					foreach (string value2 in array4)
					{
						AddWithoutChecks(value2);
					}
				}
			}
		}

		public void Uninitialize()
		{
			using (serverPool.ConfigurationWriterLock.Acquire())
			{
				Clear();
				serviceId = null;
			}
		}

		private void AddWithoutChecks(string value)
		{
			Diagnostics.LogVerbose("Adding server {0} to on-premise server pool.", value);
			Server server = new Server(value);
			dictionary.Add(value, server);
			BaseTask task = new InitializationTask(server, serviceId.Value);
			server.RegisterInitializationTask(task);
			serverPool.taskScheduler.Schedule(task);
		}

		private void RemoveWithoutChecks(string value)
		{
			Diagnostics.LogVerbose("Attempting removal of server {0} from on-premise server pool.", value);
			if (!dictionary.TryGetValue(value, out var server))
			{
				return;
			}
			Diagnostics.LogVerbose("... server {0} found. Removing.", value);
			dictionary.Remove(value);
			if (serverPool.taskScheduler == null)
			{
				return;
			}
			serverPool.taskScheduler.UnscheduleTasksWhere((BaseTask t) => t.Server == server);
			foreach (Database database in server.Databases)
			{
				BaseTask task = new DropDatabaseTask(database);
				serverPool.taskScheduler.Schedule(task);
			}
		}

		public void Add(string item)
		{
			using (serverPool.ConfigurationWriterLock.Acquire())
			{
				if (!IsInitialized)
				{
					throw Errors.NotInitialized;
				}
				AddWithoutChecks(item);
			}
		}

		public void Clear()
		{
			using (serverPool.ConfigurationWriterLock.Acquire())
			{
				string[] array = dictionary.Keys.ToArray();
				foreach (string value in array)
				{
					RemoveWithoutChecks(value);
				}
			}
		}

		public bool Contains(string item)
		{
			using (serverPool.ConfigurationReaderLock.Acquire())
			{
				return dictionary.ContainsKey(item);
			}
		}

		public void CopyTo(string[] array, int arrayIndex)
		{
			using (serverPool.ConfigurationReaderLock.Acquire())
			{
				dictionary.Keys.CopyTo(array, arrayIndex);
			}
		}

		public bool Remove(string item)
		{
			using (serverPool.ConfigurationWriterLock.Acquire())
			{
				return dictionary.Remove(item);
			}
		}

		public IEnumerator<string> GetEnumerator()
		{
			string[] array;
			using (serverPool.ConfigurationReaderLock.Acquire())
			{
				array = dictionary.Keys.ToArray();
			}
			return (IEnumerator<string>)array.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private string clientCertificateThumbprint;

	private volatile bool isDisposed;

	private volatile bool isDisposing;

	private ServerCollection servers;

	private Scheduler taskScheduler;

	private KeyedReferenceCountedEnumeration<Guid, Allocation> allocations;

	private ReaderWriterLockSlim configurationLock;

	private ConfigurationReaderLockWrapper readLock;

	private ConfigurationUpgradeableReaderLockWrapper upgradeableReadLock;

	private ConfigurationWriterLockWrapper writeLock;

	IDatabaseFactory IBaseServerPool.DatabaseFactory => Database.Factory;

	ICollection<string> IBaseServerPool.Servers
	{
		get
		{
			return servers;
		}
		set
		{
			servers.ReplaceValues(value);
		}
	}

	Scheduler IServerPool.TaskScheduler => taskScheduler;

	string IBaseServerPool.ClientCertificateThumbprint
	{
		get
		{
			return clientCertificateThumbprint;
		}
		set
		{
			clientCertificateThumbprint = value;
		}
	}

	internal static string ApplicationName => Microsoft.AnalysisServices.Streaming.ServerPool.ApplicationName;

	public static DiagnosticsModule Diagnostics => Microsoft.AnalysisServices.Streaming.ServerPool.Diagnostics;

	public static ICallbacks Interop => Microsoft.AnalysisServices.Streaming.ServerPool.Interop;

	public static bool IsInitialized => Microsoft.AnalysisServices.Streaming.ServerPool.IsInitialized;

	public static LoadBalancer LoadBalancer => Microsoft.AnalysisServices.Streaming.ServerPool.LoadBalancer;

	public static Version MinimumEngineVersion => Microsoft.AnalysisServices.Streaming.ServerPool.MinimumEngineVersion;

	public static Guid ServiceId => Microsoft.AnalysisServices.Streaming.ServerPool.ServiceId;

	internal static Scheduler TaskScheduler => Microsoft.AnalysisServices.Streaming.ServerPool.OnPremise.TaskScheduler;

	private ConfigurationReaderLockWrapper ConfigurationReaderLock => readLock;

	private ConfigurationWriterLockWrapper ConfigurationWriterLock => writeLock;

	private ConfigurationUpgradeableReaderLockWrapper ConfigurationUpgradeableReaderLock => upgradeableReadLock;

	public ServerPool()
	{
		Diagnostics.LogInformationWithoutPII("Streaming::ServerPool Ctor");
		clientCertificateThumbprint = string.Empty;
		isDisposed = false;
		isDisposing = false;
		servers = new ServerCollection(this);
		taskScheduler = new Scheduler();
		InitializeAllocations();
		InitializeConfigurationLock();
	}

	IEnumerable<Server> IServerPool.GetAvailableServers()
	{
		int num = 1;
		WaitHandle[] array3;
		while (true)
		{
			if (num % 5 == 0)
			{
				Diagnostics.LogMessage(TraceLevel.High, "Possible infinite loop in GetAvailableServers(); loop count = {0}", num);
			}
			num++;
			Server[] source;
			using (ConfigurationReaderLock.Acquire())
			{
				source = servers.ServerValues.ToArray();
			}
			Server[] array = source.Where((Server s) => s.IsInitializationRunning).ToArray();
			Server[] array2 = source.Where((Server s) => s.Available).ToArray();
			if (array2.Length != 0)
			{
				return array2;
			}
			if (array.Length == 0)
			{
				throw new ServerNotFoundException("There are no servers available or actively being initialized.");
			}
			array3 = (from s in array
				select s.InitializationWaitHandle into handle
				where handle != null
				select handle).ToArray();
			if (array3.Length != array.Length)
			{
				continue;
			}
			if (!Operation.Current.UtcTimeout.HasValue)
			{
				WaitHandle.WaitAny(array3);
				continue;
			}
			DateTime utcNow = DateTime.UtcNow;
			if (utcNow >= Operation.Current.UtcTimeout.Value || WaitHandle.WaitAny(array3, Operation.Current.UtcTimeout.Value - utcNow) == 258)
			{
				break;
			}
		}
		string message = string.Format(CultureInfo.InvariantCulture, "No servers became available in the allotted time, although {0} initialization task{1} still being processed.", new object[2]
		{
			array3.Length,
			(array3.Length == 1) ? " is" : "s are"
		});
		throw new TimeoutException(message);
	}

	void IDisposable.Dispose()
	{
		using (LockConfigurationAndThenDispose())
		{
			if (!isDisposed && !isDisposing)
			{
				isDisposing = true;
				if (taskScheduler != null)
				{
					taskScheduler.Dispose();
				}
				servers.Uninitialize();
				isDisposed = true;
				DisposeAllocations();
			}
		}
	}

	private void EnsureNotDisposed()
	{
		if (isDisposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}

	void IBaseServerPool.Initialize(Guid serviceId)
	{
		using (ConfigurationWriterLock.Acquire())
		{
			servers = new ServerCollection(this);
			servers.Initialize(serviceId);
			taskScheduler.Start();
		}
	}

	internal static IConnection CreateConnection(Guid imageId)
	{
		return Microsoft.AnalysisServices.Streaming.ServerPool.OnPremise.CreateConnection(imageId);
	}

	internal static IConnection CreateConnection(Guid imageId, Func<Allocation> allocationFactory)
	{
		return Microsoft.AnalysisServices.Streaming.ServerPool.OnPremise.CreateConnection(imageId, allocationFactory);
	}

	public static IEnumerable<Server> GetAvailableServers()
	{
		return Microsoft.AnalysisServices.Streaming.ServerPool.OnPremise.GetAvailableServers();
	}

	private void InitializeAllocations()
	{
		allocations = new KeyedReferenceCountedEnumeration<Guid, Allocation>();
	}

	IConnection IServerPool.CreateConnection(Guid imageId)
	{
		if (!allocations.TryGetReference(imageId, out var result))
		{
			throw new DatabaseNotFoundException(imageId);
		}
		result.Value.EnsureLoaded();
		return new Connection(result);
	}

	IConnection IServerPool.CreateConnection(Guid imageId, Func<Allocation> allocationFactory)
	{
		Func<Guid, Allocation> valueFactory = (Guid id) => allocationFactory();
		TrackedObjectReference<Allocation> orCreateReference = allocations.GetOrCreateReference(imageId, valueFactory);
		orCreateReference.Value.EnsureLoaded();
		return new Connection(orCreateReference);
	}

	private void DisposeAllocations()
	{
		if (allocations != null)
		{
			allocations.Dispose();
			allocations = null;
		}
	}

	private void InitializeConfigurationLock()
	{
		configurationLock = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
		readLock = new ConfigurationReaderLockWrapper(this, configurationLock);
		upgradeableReadLock = new ConfigurationUpgradeableReaderLockWrapper(this, configurationLock);
		writeLock = new ConfigurationWriterLockWrapper(this, configurationLock);
	}

	private IDisposable LockConfigurationAndThenDispose()
	{
		return new ConfigurationDisposerLockWrapper(this).Acquire();
	}
}
