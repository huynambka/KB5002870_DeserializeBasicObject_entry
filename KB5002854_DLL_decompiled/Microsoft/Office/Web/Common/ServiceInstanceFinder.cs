using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using System.Web;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public static class ServiceInstanceFinder
{
	private class ServiceInstanceCache
	{
		public DateTime CacheTime { get; private set; }

		public IList<ServiceInstance> AllInstances { get; private set; }

		public ConcurrentDictionary<OfficeServiceType, IList<ServiceInstance>> ServiceTypeInstances { get; private set; }

		public ServiceInstanceCache(DateTime cacheTime, IList<ServiceInstance> allInstances, ConcurrentDictionary<OfficeServiceType, IList<ServiceInstance>> serviceTypeInstances)
		{
			CacheTime = cacheTime;
			AllInstances = allInstances;
			ServiceTypeInstances = serviceTypeInstances;
		}
	}

	private const string NoDataOnFirstRequestMessage = "ServiceInstanceFinderAdapter did not return data on first request";

	private static uint _updateIntervalInMilliseconds;

	private static readonly List<EventWaitHandle> _waitHandles;

	private static readonly Timer _refreshTimer;

	private static bool _firstRefreshOccurred;

	private static volatile ServiceInstanceCache _lastServiceInstanceData;

	public static uint UpdateIntervalInMilliseconds
	{
		get
		{
			return _updateIntervalInMilliseconds;
		}
		set
		{
			Log.TraceTag(4850574u, (LogCategory)390, Log.Level.Info, "Refresh time is being set to {0}", value);
			_updateIntervalInMilliseconds = value;
			_refreshTimer.Change(0u, _updateIntervalInMilliseconds);
		}
	}

	public static DateTime TimeOfLastCacheRefresh => _lastServiceInstanceData.CacheTime;

	public static string MachineCluster => HostEnvironment.ServiceInstanceFinderAdapter.MachineCluster;

	public static string MachineFunction => HostEnvironment.ServiceInstanceFinderAdapter.MachineFunction;

	public static string MachineId => HostEnvironment.ServiceInstanceFinderAdapter.MachineId;

	public static string MachineLogId => GetLocalAgentInstances().First().MachineName;

	public static uint ScaleUnit => GetLocalAgentInstances().First().ScaleUnit;

	public static string SliceName => HostEnvironment.ServiceInstanceFinderAdapter.SliceName;

	static ServiceInstanceFinder()
	{
		_updateIntervalInMilliseconds = 300000u;
		_waitHandles = new List<EventWaitHandle>();
		_refreshTimer = new Timer(RefreshList, null, _updateIntervalInMilliseconds, _updateIntervalInMilliseconds);
		_lastServiceInstanceData = new ServiceInstanceCache(default(DateTime), new List<ServiceInstance>(0).AsReadOnly(), new ConcurrentDictionary<OfficeServiceType, IList<ServiceInstance>>());
		RefreshList(null);
		if (!_firstRefreshOccurred)
		{
			Log.ShipAssertTag(4850573u, (LogCategory)390, false, "Initial populate of the agent instances list is null, unable to continue. Data was supposed to be provided by an instance of {0}", HostEnvironment.ServiceInstanceFinderAdapter.GetType().FullName);
			throw new OfficeServiceException("ServiceInstanceFinderAdapter did not return data on first request");
		}
	}

	private static void RefreshList(object state)
	{
		Log.TraceTag(4850575u, (LogCategory)390, Log.Level.Info, "Service list is being updated.");
		IList<ServiceInstance> list = null;
		try
		{
			List<ServiceInstance> list2 = HostEnvironment.ServiceInstanceFinderAdapter.FindAllServiceInstances();
			if (list2 == null)
			{
				Log.ShipAssertTag(4850577u, (LogCategory)390, condition: false, "ServiceInstanceFinderAdapter returned a null list");
				return;
			}
			list = list2.AsReadOnly();
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			Log.TraceTag(4850578u, (LogCategory)390, Log.Level.Error, "ServiceInstanceFinderAdapter.FindAllServiceInstances() threw an exception: {0}", ex);
			if (!_firstRefreshOccurred)
			{
				Log.TraceTag(4850579u, (LogCategory)390, Log.Level.Error, "ServiceInstanceFinder has no data because of an adapter exception, throwing exception to terminate process");
				throw new OfficeServiceException("ServiceInstanceFinderAdapter did not return data on first request", ex);
			}
		}
		if (list == null)
		{
			return;
		}
		Log.TraceTag(4850580u, (LogCategory)390, Log.Level.Info, "Cached service list has {0} service instances before the update", _lastServiceInstanceData.AllInstances.Count);
		_lastServiceInstanceData = new ServiceInstanceCache(DateTime.UtcNow, list, new ConcurrentDictionary<OfficeServiceType, IList<ServiceInstance>>());
		_firstRefreshOccurred = true;
		Log.TraceTag(4850581u, (LogCategory)390, Log.Level.Info, "Cached service lists has {0} service instances after the update", _lastServiceInstanceData.AllInstances.Count);
		lock (_waitHandles)
		{
			Log.TraceTag(4850582u, (LogCategory)390, Log.Level.Verbose, "Notifying all {0} wait handles of the cache refresh.", _waitHandles.Count);
			foreach (EventWaitHandle waitHandle in _waitHandles)
			{
				waitHandle.Set();
			}
		}
	}

	public static IList<ServiceInstance> GetServiceInstances()
	{
		return _lastServiceInstanceData.AllInstances;
	}

	public static IList<ServiceInstance> GetServiceInstances(OfficeServiceType serviceType)
	{
		ServiceInstanceCache currentData = _lastServiceInstanceData;
		return currentData.ServiceTypeInstances.GetOrAdd(serviceType, (OfficeServiceType x) => currentData.AllInstances.Where((ServiceInstance instance) => instance.ServiceType == x).ToList().AsReadOnly());
	}

	public static IEnumerable<ServiceInstance> GetLocalAgentInstances()
	{
		if (HostEnvironment.ServiceInstanceFinderAdapter is IServiceInstanceFinderAdapter3 serviceInstanceFinderAdapter)
		{
			return serviceInstanceFinderAdapter.GetLocalAgentInstances();
		}
		return from instance in GetServiceInstances()
			where string.Equals(instance.MachineId, MachineId, StringComparison.Ordinal)
			select instance;
	}

	public static ServiceInstance GetLocalAgentInstance(OfficeServiceType agentType)
	{
		return GetAgentInstance(agentType, MachineId);
	}

	public static string FindLocalAgentDirectory(OfficeServiceType agentType)
	{
		if (GetServiceInstances().Any((ServiceInstance x) => x.MachineFunction.Equals(MachineFunction, StringComparison.OrdinalIgnoreCase) && x.ServiceType == agentType))
		{
			return HostEnvironment.ServiceInstanceFinderAdapter.FindLocalAgentDirectory(agentType);
		}
		return null;
	}

	public static ServiceInstance GetAgentInstance(OfficeServiceType agentType, string machineId)
	{
		ServiceInstance serviceInstance = HostEnvironment.ServiceInstanceFinderAdapter.FindMachine(machineId, agentType);
		if (serviceInstance != null)
		{
			return serviceInstance;
		}
		return GetServiceInstances().FirstOrDefault((ServiceInstance instance) => instance.ServiceType == agentType && string.Equals(instance.MachineId, machineId, StringComparison.Ordinal));
	}

	public static void ForceCacheRefreshAsync()
	{
		Log.TraceTag(4850583u, (LogCategory)390, Log.Level.Info, "Service list is being force refreshed");
		_refreshTimer.Change(0u, _updateIntervalInMilliseconds);
	}

	public static void RegisterListRefreshEvent(EventWaitHandle handle)
	{
		lock (_waitHandles)
		{
			_waitHandles.Add(handle);
		}
		Log.TraceTag(4850584u, (LogCategory)390, Log.Level.Info, "Service has registered for configuration change notices, now have {0} handles", _waitHandles.Count);
	}

	public static void UnregisterListRefreshEvent(EventWaitHandle handle)
	{
		lock (_waitHandles)
		{
			_waitHandles.Remove(handle);
		}
		Log.TraceTag(4850585u, (LogCategory)390, Log.Level.Info, "Service has unregistered for configuration change notices, now have {0} handles", _waitHandles.Count);
	}

	public static void SetSoftAffinity(HttpContext context)
	{
		HostEnvironment.ServiceInstanceFinderAdapter.SetSoftAffinity(context);
	}

	public static ServiceLoadBalancer GetLoadBalancerForService(OfficeServiceType agentType)
	{
		return HostEnvironment.ServiceInstanceFinderAdapter.GetLoadBalancerForService(agentType);
	}

	public static ServiceLoadBalancer GetLoadBalancerForServiceExcludingCurrentScaleUnit(OfficeServiceType agentType)
	{
		return HostEnvironment.ServiceInstanceFinderAdapter.GetLoadBalancerForServiceExcludingCurrentScaleUnit(agentType);
	}

	public static void ConfigureServiceHost(ServiceHostBase serviceHost)
	{
		HostEnvironment.ServiceInstanceFinderAdapter.ConfigureServiceHost(serviceHost);
	}

	public static bool IsClusterLocal(string clusterName)
	{
		return HostEnvironment.ServiceInstanceFinderAdapter.IsClusterLocal(clusterName);
	}

	public static string GetClusterFqdn()
	{
		return HostEnvironment.ServiceInstanceFinderAdapter.GetClusterFqdn();
	}
}
