using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading;
using System.Web;

namespace Microsoft.Office.Web.Common;

public class ServiceInstanceFinderWrapper : IServiceInstanceFinder
{
	public uint UpdateIntervalInMilliseconds
	{
		get
		{
			return ServiceInstanceFinder.UpdateIntervalInMilliseconds;
		}
		set
		{
			ServiceInstanceFinder.UpdateIntervalInMilliseconds = value;
		}
	}

	public DateTime TimeOfLastCacheRefresh => ServiceInstanceFinder.TimeOfLastCacheRefresh;

	public string MachineCluster => ServiceInstanceFinder.MachineCluster;

	public string MachineFunction => ServiceInstanceFinder.MachineFunction;

	public string MachineId => ServiceInstanceFinder.MachineId;

	public string MachineLogId => ServiceInstanceFinder.MachineLogId;

	public uint ScaleUnit => ServiceInstanceFinder.ScaleUnit;

	public IList<ServiceInstance> GetServiceInstances()
	{
		return ServiceInstanceFinder.GetServiceInstances();
	}

	public IList<ServiceInstance> GetServiceInstances(OfficeServiceType serviceType)
	{
		return ServiceInstanceFinder.GetServiceInstances(serviceType);
	}

	public IEnumerable<ServiceInstance> GetLocalAgentInstances()
	{
		return ServiceInstanceFinder.GetLocalAgentInstances();
	}

	public ServiceInstance GetLocalAgentInstance(OfficeServiceType agentType)
	{
		return ServiceInstanceFinder.GetLocalAgentInstance(agentType);
	}

	public string FindLocalAgentDirectory(OfficeServiceType serviceType)
	{
		return ServiceInstanceFinder.FindLocalAgentDirectory(serviceType);
	}

	public ServiceInstance GetAgentInstance(OfficeServiceType agentType, string machineId)
	{
		return ServiceInstanceFinder.GetAgentInstance(agentType, machineId);
	}

	public void ForceCacheRefreshAsync()
	{
		ServiceInstanceFinder.ForceCacheRefreshAsync();
	}

	public void RegisterListRefreshEvent(EventWaitHandle handle)
	{
		ServiceInstanceFinder.RegisterListRefreshEvent(handle);
	}

	public void UnregisterListRefreshEvent(EventWaitHandle handle)
	{
		ServiceInstanceFinder.UnregisterListRefreshEvent(handle);
	}

	public void SetSoftAffinity(HttpContext context)
	{
		ServiceInstanceFinder.SetSoftAffinity(context);
	}

	public ServiceLoadBalancer GetLoadBalancerForService(OfficeServiceType agentType)
	{
		return ServiceInstanceFinder.GetLoadBalancerForService(agentType);
	}

	public ServiceLoadBalancer GetLoadBalancerForServiceExcludingCurrentScaleUnit(OfficeServiceType agentType)
	{
		return ServiceInstanceFinder.GetLoadBalancerForServiceExcludingCurrentScaleUnit(agentType);
	}

	public void ConfigureServiceHost(ServiceHostBase serviceHost)
	{
		ServiceInstanceFinder.ConfigureServiceHost(serviceHost);
	}

	public bool IsClusterLocal(string clusterName)
	{
		return ServiceInstanceFinder.IsClusterLocal(clusterName);
	}
}
