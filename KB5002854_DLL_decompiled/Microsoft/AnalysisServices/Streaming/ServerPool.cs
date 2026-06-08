using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.AnalysisServices.Streaming.Azure;
using Microsoft.AnalysisServices.Streaming.Configuration;
using Microsoft.AnalysisServices.Streaming.Diagnostics;
using Microsoft.AnalysisServices.Streaming.Interop;
using Microsoft.AnalysisServices.Streaming.OnPremise;
using Microsoft.Excel.Streaming;
using Microsoft.Excel.Streaming.UsageReporting;

namespace Microsoft.AnalysisServices.Streaming;

public sealed class ServerPool
{
	private class SetInteropToken : IDisposable
	{
		public void Dispose()
		{
			interop.Value = null;
		}
	}

	private static class Errors
	{
		public static InvalidOperationException CannotInitializeMultipleTimes => new InvalidOperationException(SR.ServerPoolErrors_CannotInitializeMultipleTimes);

		public static InvalidOperationException MissingServiceIdentifier => new InvalidOperationException(SR.ServerPoolErrors_MissingServiceIdentifier);

		public static InvalidOperationException AzureServerModeRequired => new InvalidOperationException(SR.ServerPoolErrors_WrongServerModeFormat("Azure", "On Premise"));

		public static InvalidOperationException OnPremiseServerModeRequired => new InvalidOperationException(SR.ServerPoolErrors_WrongServerModeFormat("On Premise", "Azure"));
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct ConfigurationReaderLock : IDisposable
	{
		public static ConfigurationReaderLock Acquire()
		{
			configurationLock.EnterReadLock();
			try
			{
				return default(ConfigurationReaderLock);
			}
			catch
			{
				configurationLock.ExitReadLock();
				throw;
			}
		}

		public void Dispose()
		{
			configurationLock.ExitReadLock();
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct ConfigurationWriterLock : IDisposable
	{
		public static ConfigurationWriterLock Acquire()
		{
			configurationLock.EnterWriteLock();
			try
			{
				return default(ConfigurationWriterLock);
			}
			catch
			{
				configurationLock.ExitWriteLock();
				throw;
			}
		}

		public void Dispose()
		{
			configurationLock.ExitWriteLock();
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct ConfigurationUpgradeableReaderLock : IDisposable
	{
		public static ConfigurationUpgradeableReaderLock Acquire()
		{
			configurationLock.EnterUpgradeableReadLock();
			try
			{
				return default(ConfigurationUpgradeableReaderLock);
			}
			catch
			{
				configurationLock.ExitUpgradeableReadLock();
				throw;
			}
		}

		public void Dispose()
		{
			configurationLock.ExitUpgradeableReadLock();
		}
	}

	private sealed class ServerCollection : ICollection<string>, IEnumerable<string>, IEnumerable
	{
		private static readonly ServerCollection instance = new ServerCollection();

		public static ServerCollection Instance => instance;

		public int Count => ExecuteReadOperation((ICollection<string> c) => c.Count);

		public bool IsReadOnly => ExecuteReadOperation((ICollection<string> c) => c.IsReadOnly);

		private ServerCollection()
		{
		}

		public void ReplaceValues(ICollection<string> newValues)
		{
			using (ConfigurationWriterLock.Acquire())
			{
				if (!IsInitialized)
				{
					Diagnostics.LogError("Cannot change server list on uninitialized server pool.");
					throw Errors.MissingServiceIdentifier;
				}
				if (isConfigurationOverridden)
				{
					Diagnostics.LogVerbose("SSPM: Not replacing pre-configured server list.");
					return;
				}
				newValues = newValues.Where((string s) => !string.IsNullOrEmpty(s)).ToArray();
				IServerPoolFactory serverPoolFactoryForServerList = GetServerPoolFactoryForServerList(newValues);
				Diagnostics.LogVerbose("SSPM: Replacing server list with {0} servers. Original server pool type: {1}; Required type factory: {2}", newValues.Count, baseServerPool.GetType().FullName, serverPoolFactoryForServerList.GetType().FullName);
				if (!serverPoolFactoryForServerList.IsServerPoolCompatible(baseServerPool))
				{
					Diagnostics.LogVerbose("SSPM: ... Replacing incompatible server pool.");
					SetAndInitializeBaseServerPool(serverPoolFactoryForServerList.CreateServerPool());
				}
				baseServerPool.Servers = newValues;
			}
		}

		private void ExecuteReadOperation(Action<ICollection<string>> operation)
		{
			ExecuteReadOperation(delegate(ICollection<string> s)
			{
				operation(s);
				return true;
			});
		}

		private TResult ExecuteReadOperation<TResult>(Func<ICollection<string>, TResult> operation)
		{
			using (ConfigurationReaderLock.Acquire())
			{
				if (!IsInitialized)
				{
					Diagnostics.LogError("Cannot access SSPM server list on an uninitialized server pool.");
					throw Errors.MissingServiceIdentifier;
				}
				return operation(baseServerPool.Servers);
			}
		}

		private void ExecuteWriteOperation(Action<ICollection<string>> operation)
		{
			ExecuteWriteOperation(delegate(ICollection<string> s)
			{
				operation(s);
				return true;
			});
		}

		private TResult ExecuteWriteOperation<TResult>(Func<ICollection<string>, TResult> operation)
		{
			using (ConfigurationWriterLock.Acquire())
			{
				if (!IsInitialized)
				{
					Diagnostics.LogError("Cannot access SSPM server list on an uninitialized server pool.");
					throw Errors.MissingServiceIdentifier;
				}
				if (isConfigurationOverridden)
				{
					return default(TResult);
				}
				ICollection<string> collection = new List<string>(baseServerPool.Servers);
				TResult result = operation(collection);
				IServerPoolFactory serverPoolFactoryForServerList = GetServerPoolFactoryForServerList(collection);
				if (serverPoolFactoryForServerList.IsServerPoolCompatible(baseServerPool))
				{
					return operation(baseServerPool.Servers);
				}
				SetAndInitializeBaseServerPool(serverPoolFactoryForServerList.CreateServerPool());
				baseServerPool.Servers = collection;
				return result;
			}
		}

		public void Add(string item)
		{
			ExecuteWriteOperation(delegate(ICollection<string> c)
			{
				c.Add(item);
			});
		}

		public void Clear()
		{
			ExecuteWriteOperation(delegate(ICollection<string> c)
			{
				c.Clear();
			});
		}

		public bool Contains(string item)
		{
			return ExecuteReadOperation((ICollection<string> c) => c.Contains(item));
		}

		public void CopyTo(string[] array, int arrayIndex)
		{
			ExecuteReadOperation(delegate(ICollection<string> c)
			{
				c.CopyTo(array, arrayIndex);
			});
		}

		public bool Remove(string item)
		{
			return ExecuteWriteOperation((ICollection<string> c) => c.Remove(item));
		}

		public IEnumerator<string> GetEnumerator()
		{
			string[] array = ExecuteReadOperation((ICollection<string> c) => c.ToArray());
			return (IEnumerator<string>)array.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private static volatile string applicationName = "Excel Services SSPM";

	private static IBaseServerPool baseServerPool = EmptyServerPool.Instance;

	private static DiagnosticsModule diagnosticsModule = new DiagnosticsModule();

	private static bool isServerPoolObjectExplicit = false;

	private static bool isConfigurationOverridden = false;

	private static bool isServiceIdFromConfiguration = false;

	private static ThreadLocal<ICallbacks> interop = new ThreadLocal<ICallbacks>(() => (ICallbacks)null);

	private static LoadBalancer loadBalancer = null;

	private static volatile Version minimumEngineVersion = new Version(11, 0, 2800, 0);

	private static Guid? serviceId = null;

	private static object usageTracker;

	private static UsagePool usageReportingClient;

	private static string s2sCertFriendlyName;

	private static ReaderWriterLockSlim configurationLock = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

	public static string ApplicationName
	{
		get
		{
			return applicationName;
		}
		set
		{
			applicationName = value;
		}
	}

	public static string ClientCertificateThumbprint
	{
		get
		{
			return baseServerPool.ClientCertificateThumbprint;
		}
		set
		{
			if (!isConfigurationOverridden)
			{
				baseServerPool.ClientCertificateThumbprint = value;
			}
		}
	}

	public static DiagnosticsModule Diagnostics => diagnosticsModule;

	public static bool IsCloudService { get; set; }

	public static bool IsInitialized
	{
		get
		{
			using (ConfigurationReaderLock.Acquire())
			{
				return serviceId.HasValue;
			}
		}
	}

	public static LoadBalancer LoadBalancer
	{
		get
		{
			Diagnostics.LogInformationWithoutPII("Streaming::ServerPool LoadBalancer");
			return LazyInitializer.EnsureInitialized(ref loadBalancer, () => new MemoryBasedLoadBalancer());
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			loadBalancer = value;
		}
	}

	public static Version MinimumEngineVersion
	{
		get
		{
			return minimumEngineVersion;
		}
		set
		{
			minimumEngineVersion = value;
		}
	}

	public static ICollection<string> Servers
	{
		get
		{
			return ServerCollection.Instance;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!isConfigurationOverridden)
			{
				ServerCollection.Instance.ReplaceValues(value);
			}
		}
	}

	public static Guid ServiceId
	{
		get
		{
			using (ConfigurationReaderLock.Acquire())
			{
				if (!serviceId.HasValue)
				{
					Diagnostics.LogError("Attempted to access ServerPool.ServiceId before SSPM initialization.");
					throw Errors.MissingServiceIdentifier;
				}
				return serviceId.Value;
			}
		}
	}

	public static object UsageTracker => usageTracker;

	public static string S2SCertFriendlyName => s2sCertFriendlyName;

	internal static UsagePool UsageReportingClient
	{
		get
		{
			if (usageReportingClient == null)
			{
				usageReportingClient = new UsagePool();
			}
			return usageReportingClient;
		}
	}

	internal static Microsoft.AnalysisServices.Streaming.Azure.IServerPool Azure
	{
		get
		{
			if (!(baseServerPool is Microsoft.AnalysisServices.Streaming.Azure.IServerPool result))
			{
				Diagnostics.LogError("SSPM operation requires Azure mode server pool.");
				throw Errors.AzureServerModeRequired;
			}
			return result;
		}
	}

	internal static Microsoft.AnalysisServices.Streaming.OnPremise.IServerPool OnPremise
	{
		get
		{
			Diagnostics.LogInformationWithoutPII("Streaming::ServerPool OnPremise");
			if (!(baseServerPool is Microsoft.AnalysisServices.Streaming.OnPremise.IServerPool result))
			{
				Diagnostics.LogError("SSPM operation requires on premise mode server pool.");
				throw Errors.AzureServerModeRequired;
			}
			return result;
		}
	}

	internal static IDatabaseFactory DatabaseFactory => baseServerPool.DatabaseFactory;

	internal static ICallbacks Interop => interop.Value;

	public static void Initialize(Guid serviceId)
	{
		if (serviceId == Guid.Empty)
		{
			Diagnostics.LogError("SSPM cannot be initialized without a valid service identifier (serviceId = {0}).", serviceId);
			throw Errors.MissingServiceIdentifier;
		}
		using (ConfigurationWriterLock.Acquire())
		{
			if (!isServiceIdFromConfiguration)
			{
				if (IsInitialized)
				{
					Diagnostics.LogError("SSPM cannot be reinitialized (current serviceId = {0}).", ServerPool.serviceId);
					throw Errors.CannotInitializeMultipleTimes;
				}
				ServerPool.serviceId = serviceId;
			}
			TryReadSettingsFromConfiguration();
		}
	}

	public static void TryInitializeFromConfiguration()
	{
		if (IsInitialized)
		{
			return;
		}
		using (ConfigurationWriterLock.Acquire())
		{
			if (!IsInitialized)
			{
				TryReadSettingsFromConfiguration();
			}
		}
	}

	private static void TryReadSettingsFromConfiguration()
	{
		using (ConfigurationWriterLock.Acquire())
		{
			SspmConfigurationSection configuration = SspmConfigurationSection.GetConfiguration();
			if (configuration == null)
			{
				Diagnostics.LogVerbose("No SSPM configuration section found.");
				return;
			}
			if (configuration.ServiceId != Guid.Empty)
			{
				serviceId = configuration.ServiceId;
				isServiceIdFromConfiguration = true;
			}
			else if (!IsInitialized)
			{
				Diagnostics.LogError("SSPM attempted to read settings from a configuration file, but no service identifier was provided.");
				throw Errors.MissingServiceIdentifier;
			}
			string[] array = (from elem in configuration.DataSources.OfType<ServerConfigElement>()
				select elem.Server).ToArray();
			Diagnostics.LogInformation("Using data sources from SSPM configuration section:");
			string[] array2 = array;
			foreach (string text in array2)
			{
				Diagnostics.LogVerbose("--> {0}", text);
			}
			Servers = array;
			if (configuration.ClientCertificate != null)
			{
				baseServerPool.ClientCertificateThumbprint = configuration.ClientCertificate.Thumbprint;
			}
			if (!string.IsNullOrWhiteSpace(configuration.UsageTrackerFQTN))
			{
				try
				{
					SetUsageTrackerFQTN(configuration.UsageTrackerFQTN);
				}
				catch (Exception ex)
				{
					Diagnostics.LogError(ex.ToString());
				}
			}
			isConfigurationOverridden = true;
		}
	}

	[Obsolete("Call ServerPool.Initialize(serviceId) and set ServerPool.DataSources separately.")]
	public static void Initialize(Guid serviceId, IEnumerable<string> servers)
	{
		Initialize(serviceId);
		Servers = servers.ToArray();
	}

	[Obsolete("Use the ServerPool.DataSources property instead.")]
	public void Reinitialize(IEnumerable<string> servers)
	{
		Servers = servers.ToArray();
	}

	[Obsolete("Use ClientCertificateThumbprint property instead.")]
	public static void SetClientCertificateThumbprint(string certThumbprint)
	{
		ClientCertificateThumbprint = certThumbprint;
	}

	public static void SetServiceCallCertificate(string certFriendlyName)
	{
		if (string.IsNullOrEmpty(s2sCertFriendlyName) || !string.Equals(s2sCertFriendlyName, certFriendlyName, StringComparison.OrdinalIgnoreCase))
		{
			s2sCertFriendlyName = certFriendlyName;
			UsageReportingClient.ResetCerts();
		}
	}

	public static void SetUsageTrackerFQTN(string fqtn)
	{
		Diagnostics.LogInformationWithoutPII("Streaming::ServerPool SetUsageTrackerFQTN");
		if (isConfigurationOverridden)
		{
			Diagnostics.LogInformation("Ignoring call to SetUsageTrackerFQTN because configuration was provided in config file");
			return;
		}
		usageTracker = WorkbookModelUsageWrapper.LoadTracker(fqtn);
		usageReportingClient = null;
	}

	public static void Uninitialize()
	{
		using (ConfigurationWriterLock.Acquire())
		{
			isConfigurationOverridden = false;
			baseServerPool.Dispose();
			baseServerPool = EmptyServerPool.Instance;
			serviceId = null;
		}
	}

	private static void SetAndInitializeBaseServerPool(IBaseServerPool value)
	{
		using (ConfigurationWriterLock.Acquire())
		{
			if (!IsInitialized)
			{
				Diagnostics.LogError("SSPM cannot set up underlying server pool without a valid service identifier.");
				throw Errors.MissingServiceIdentifier;
			}
			if (!isServerPoolObjectExplicit)
			{
				string clientCertificateThumbprint = baseServerPool.ClientCertificateThumbprint;
				baseServerPool.Dispose();
				baseServerPool = value;
				baseServerPool.Initialize(ServiceId);
				baseServerPool.ClientCertificateThumbprint = clientCertificateThumbprint;
			}
		}
	}

	private static IServerPoolFactory GetServerPoolFactoryForServerList(ICollection<string> servers)
	{
		if (IsAzureServerList(servers))
		{
			IsCloudService = true;
			return new ServerPoolFactory<Microsoft.AnalysisServices.Streaming.Azure.ServerPool, Microsoft.AnalysisServices.Streaming.Azure.IServerPool>();
		}
		Diagnostics.LogInformationWithoutPII("Streaming::ServerPool GetServerPoolFactoryForServerList");
		IsCloudService = false;
		return new ServerPoolFactory<Microsoft.AnalysisServices.Streaming.OnPremise.ServerPool, Microsoft.AnalysisServices.Streaming.OnPremise.IServerPool>();
	}

	private static bool IsAzureServerList(ICollection<string> servers)
	{
		string text = string.Empty;
		if (servers.Count() != 1)
		{
			return false;
		}
		foreach (string server in servers)
		{
			text = server;
		}
		if (text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	internal static IDisposable SetInteropCallbacks(ICallbacks value)
	{
		interop.Value = value;
		try
		{
			return new SetInteropToken();
		}
		catch
		{
			interop.Value = null;
			throw;
		}
	}

	internal static void Initialize(Guid serviceId, IBaseServerPool serverPoolImplementation)
	{
		Initialize(serviceId);
		baseServerPool = serverPoolImplementation;
		baseServerPool.Initialize(serviceId);
	}
}
