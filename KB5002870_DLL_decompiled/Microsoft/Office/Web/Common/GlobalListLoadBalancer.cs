using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Microsoft.Office.ServiceInfrastructure.Runtime;

namespace Microsoft.Office.Web.Common;

public class GlobalListLoadBalancer : ServiceLoadBalancer
{
	private class MachineUriCache
	{
		internal readonly Dictionary<string, string> MachineUris = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		internal StringConsistentHasher Hasher = new StringConsistentHasher(1);

		internal string GetUri(string id)
		{
			string bucketForItem = Hasher.GetBucketForItem(id);
			if (bucketForItem != null)
			{
				if (MachineUris.TryGetValue(bucketForItem, out var value))
				{
					return value;
				}
				Log.ShipAssertTag(4847778u, (LogCategory)390, false, "No URI found for machine: {0}", bucketForItem);
			}
			return null;
		}
	}

	private const LogCategory LogCategory = (LogCategory)390;

	private IReadOnlyDictionary<string, string> _machineFunctionToOstracizingSettingNameMapping;

	private readonly OfficeServiceType _agentType;

	private readonly string _machineFilter;

	private readonly bool _excludeCurrentScaleUnit;

	private static readonly object LockRefreshListOnOstrasize = new object();

	private readonly PeriodicTimer _refreshTimer;

	private MachineUriCache _machineUriCache;

	public override OfficeServiceType AgentType => _agentType;

	public GlobalListLoadBalancer(OfficeServiceType serviceType)
		: this(serviceType, excludeCurrentScaleUnit: false)
	{
	}

	public GlobalListLoadBalancer(OfficeServiceType serviceType, bool excludeCurrentScaleUnit)
		: this(serviceType, null, excludeCurrentScaleUnit)
	{
	}

	public GlobalListLoadBalancer(OfficeServiceType serviceType, string machineFilter, bool excludeCurrentScaleUnit)
	{
		_agentType = serviceType;
		_machineFilter = machineFilter;
		_excludeCurrentScaleUnit = excludeCurrentScaleUnit;
		Log.TraceTag(5793560u, (LogCategory)390, Log.Level.Info, "GlobalListLoadBalancer: Creating new LoadBalancer [Agent: {0}]", _agentType);
		ListEnsured();
		_refreshTimer = new PeriodicTimer(RefreshList, RuntimeSettings.Instance.GlobalListRefreshInterval);
		_refreshTimer.StartDelayed();
		_machineFunctionToOstracizingSettingNameMapping = new Dictionary<string, string>(Config.GetClusterSpecificValueWithFallback("MachineFunctionToOstracizingSettingNameMapping", new Dictionary<string, string>()), StringComparer.OrdinalIgnoreCase);
		Config.OnSettingChanged += OnSettingChanged;
	}

	private void OnSettingChanged(object sender, SettingChangedEventArgs e)
	{
		if (!Config.GetClusterSpecificValueWithFallback("RefreshServiceListIfOstracizeListChanged", defaultValue: false))
		{
			return;
		}
		string value = null;
		if (!_machineFunctionToOstracizingSettingNameMapping.TryGetValue(ServiceInstanceFinder.MachineFunction, out value) || !string.Equals(e.Name, value, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		Log.TraceTag(34969116u, (LogCategory)390, Log.Level.Info, "GlobalListLoadBalancer: OnSettingChanged - waiting for ServiceInstanceFinder to refresh it's cache, since the '{0}' BRS has been updated", value);
		EventWaitHandle waitListRefresh = new EventWaitHandle(initialState: false, EventResetMode.AutoReset);
		ServiceInstanceFinder.RegisterListRefreshEvent(waitListRefresh);
		ThreadPool.RegisterWaitForSingleObject(waitListRefresh, delegate
		{
			Log.TraceTag(34969117u, (LogCategory)390, Log.Level.Info, "GlobalListLoadBalancer: OnSettingChanged - refreshing the service list, since the ServiceInstanceFinder has refresh its cache");
			lock (LockRefreshListOnOstrasize)
			{
				ServiceInstanceFinder.UnregisterListRefreshEvent(waitListRefresh);
				RefreshList();
			}
			Log.TraceTag(34969118u, (LogCategory)390, Log.Level.Info, "GlobalListLoadBalancer: OnSettingChanged - refreshing the service list, since the ServiceInstanceFinder has refresh its cache");
		}, null, -1, executeOnlyOnce: true);
	}

	private void RefreshList()
	{
		try
		{
			ListEnsured();
		}
		catch (Exception ex)
		{
			Log.TraceTag(4847779u, (LogCategory)390, Log.Level.Error, "GlobalListLoadBalancer: RefreshList - An exception was thrown: {0}", ex);
		}
	}

	private void AddBucketsForService(MachineUriCache cache, OfficeServiceType serviceType)
	{
		List<string> list = new List<string>();
		Log.TraceTag(6092431u, (LogCategory)390, Log.Level.Info, "GlobalListLoadBalancer: AddBucketsForService [OfficeServiceType: {0}] [ExcludeCurrentScaleUnit: {1}] [ServiceInstanceFinder.ScaleUnit: {2}]", serviceType, _excludeCurrentScaleUnit, ServiceInstanceFinder.ScaleUnit);
		foreach (ServiceInstance serviceInstance in ServiceInstanceFinder.GetServiceInstances(serviceType))
		{
			if ((string.IsNullOrEmpty(_machineFilter) || string.Equals(_machineFilter, serviceInstance.MachineName, StringComparison.OrdinalIgnoreCase)) && (!_excludeCurrentScaleUnit || serviceInstance.ScaleUnit != ServiceInstanceFinder.ScaleUnit))
			{
				string value = null;
				if (serviceInstance.ServiceUri != null)
				{
					value = serviceInstance.ServiceUri.AbsoluteUri;
				}
				if (!string.IsNullOrEmpty(value))
				{
					list.Add(serviceInstance.MachineName);
					cache.MachineUris.Add(serviceInstance.MachineName, value);
				}
				else
				{
					Log.TraceTag(4847808u, (LogCategory)390, Log.Level.Warning, "GlobalListLoadBalancer: ServiceInstance URI has null/empty Uri [type: {0}, name: {1}]", serviceInstance.ServiceType, serviceInstance.MachineName);
				}
			}
		}
		int clusterSpecificValue = Config.GetClusterSpecificValue(string.Concat(_agentType, "ConsistentHashNodes"), 50);
		cache.Hasher = new StringConsistentHasher(clusterSpecificValue);
		cache.Hasher.AddBuckets(list);
	}

	private void ListEnsured()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			MachineUriCache machineUriCache = _machineUriCache;
			Log.TraceTag(4847809u, (LogCategory)390, Log.Level.Info, "GlobalListLoadBalancer: Refreshing list for service {0}. Reason: {1}", _agentType, (machineUriCache == null || machineUriCache.Hasher == null) ? "null hasher" : ((!machineUriCache.Hasher.HasBuckets) ? "empty hasher" : "refresh interval"));
			machineUriCache = new MachineUriCache();
			AddBucketsForService(machineUriCache, _agentType);
			_machineUriCache = machineUriCache;
			if (machineUriCache.Hasher == null || !machineUriCache.Hasher.HasBuckets)
			{
				Log.TraceTag(4847810u, (LogCategory)390, Log.Level.Info, "GlobalListLoadBalancer: 0 URI's are available for service {0}", _agentType);
			}
		}
		finally
		{
			stopwatch.Stop();
			Log.TraceTag(4847811u, (LogCategory)390, Log.Level.Info, "GlobalListLoadBalancer: Finished refreshing list. [Agent: {0}; Time (ms): {1}]", _agentType, stopwatch.ElapsedMilliseconds);
		}
	}

	public override string GetLoadBalancedUri(string id)
	{
		MachineUriCache machineUriCache = _machineUriCache;
		if (machineUriCache == null)
		{
			Log.TraceTag(4847812u, (LogCategory)390, Log.Level.Error, "Uri cache is not available in GlobalListLoadBalancer.GetLoadBalancedUri [Agent: {0}]", _agentType);
			return string.Empty;
		}
		if (machineUriCache.Hasher == null || !machineUriCache.Hasher.HasBuckets)
		{
			RefreshList();
			machineUriCache = _machineUriCache;
		}
		string uri = machineUriCache.GetUri(id);
		if (string.IsNullOrEmpty(uri))
		{
			Log.TraceTag(4847813u, (LogCategory)390, Log.Level.Warning, "GlobalListLoadBalancer: Null URI returned from Consistent Hasher. ExcludeCurrentScaleUnit: {0}", _excludeCurrentScaleUnit);
		}
		return uri;
	}

	public override void ReportFailedUri(string uri)
	{
		Log.TraceTag(4847815u, (LogCategory)390, Log.Level.Info, "GlobalListLoadBalancer.ReportFailedUri: {0}", uri);
		MachineUriCache machineUriCache = _machineUriCache;
		if (machineUriCache == null)
		{
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		string text = string.Empty;
		foreach (KeyValuePair<string, string> machineUri in machineUriCache.MachineUris)
		{
			if (uri.Equals(machineUri.Value, StringComparison.OrdinalIgnoreCase))
			{
				text = machineUri.Key;
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			machineUriCache.Hasher.RemoveBucket(text);
		}
		stopwatch.Stop();
		Log.TraceTag(4847816u, (LogCategory)390, Log.Level.Info, "GlobalListLoadBalancer.ReportFailedUri finished. [Agent: {0}; Time (ms): {1}]", _agentType, stopwatch.ElapsedMilliseconds);
	}
}
