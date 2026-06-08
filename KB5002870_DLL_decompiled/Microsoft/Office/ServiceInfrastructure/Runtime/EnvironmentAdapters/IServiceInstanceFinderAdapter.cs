using System.Collections.Generic;
using System.ServiceModel;
using System.Web;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IServiceInstanceFinderAdapter
{
	string MachineFunction { get; }

	string MachineId { get; }

	string MachineCluster { get; }

	string SliceName { get; }

	List<ServiceInstance> FindAllServiceInstances();

	void SetSoftAffinity(HttpContext context);

	ServiceLoadBalancer GetLoadBalancerForService(OfficeServiceType serviceType);

	ServiceLoadBalancer GetLoadBalancerForServiceExcludingCurrentScaleUnit(OfficeServiceType serviceType);

	void ConfigureServiceHost(ServiceHostBase serviceHost);

	ServiceInstance FindMachine(string machineId, OfficeServiceType serviceType);

	string FindLocalAgentDirectory(OfficeServiceType serviceType);

	bool IsClusterLocal(string clusterId);

	string GetClusterFqdn();
}
