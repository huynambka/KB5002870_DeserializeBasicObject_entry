using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading;
using System.Web;

namespace Microsoft.Office.Web.Common;

public interface IServiceInstanceFinder
{
	uint UpdateIntervalInMilliseconds { get; set; }

	DateTime TimeOfLastCacheRefresh { get; }

	string MachineCluster { get; }

	string MachineFunction { get; }

	string MachineId { get; }

	string MachineLogId { get; }

	uint ScaleUnit { get; }

	IList<ServiceInstance> GetServiceInstances();

	IList<ServiceInstance> GetServiceInstances(OfficeServiceType serviceType);

	IEnumerable<ServiceInstance> GetLocalAgentInstances();

	ServiceInstance GetLocalAgentInstance(OfficeServiceType agentType);

	string FindLocalAgentDirectory(OfficeServiceType agentType);

	ServiceInstance GetAgentInstance(OfficeServiceType agentType, string machineId);

	void ForceCacheRefreshAsync();

	void RegisterListRefreshEvent(EventWaitHandle handle);

	void UnregisterListRefreshEvent(EventWaitHandle handle);

	void SetSoftAffinity(HttpContext context);

	ServiceLoadBalancer GetLoadBalancerForService(OfficeServiceType agentType);

	ServiceLoadBalancer GetLoadBalancerForServiceExcludingCurrentScaleUnit(OfficeServiceType agentType);

	void ConfigureServiceHost(ServiceHostBase serviceHost);

	bool IsClusterLocal(string clusterName);
}
