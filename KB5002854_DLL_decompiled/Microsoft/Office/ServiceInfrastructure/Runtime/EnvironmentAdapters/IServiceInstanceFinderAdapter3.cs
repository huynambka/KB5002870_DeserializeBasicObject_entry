using System.Collections.Generic;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IServiceInstanceFinderAdapter3 : IServiceInstanceFinderAdapter2, IServiceInstanceFinderAdapter
{
	IEnumerable<ServiceInstance> GetLocalAgentInstances();

	IEnumerable<ServiceInstance> FindAllServiceInstancesUnfiltered();

	IEnumerable<ServiceInstance> FindAllServiceInstancesUnfiltered(OfficeServiceType serviceType);
}
