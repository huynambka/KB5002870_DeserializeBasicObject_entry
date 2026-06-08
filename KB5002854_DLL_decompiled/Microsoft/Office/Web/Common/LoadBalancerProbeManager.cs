using Microsoft.Office.ServiceInfrastructure.Runtime;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public static class LoadBalancerProbeManager
{
	private static IGetSetPerfCounterAdapter _perfCounterAdapter = (IGetSetPerfCounterAdapter)HostEnvironment.PerfCounterAdapter;

	private const int CriticalErrorValue = 64;

	public static void RemoveFromLoadBalancer()
	{
		_perfCounterAdapter.Set(RuntimePerfCounters.WfeHealthCriticalError, 64L);
	}

	public static bool ShouldBeRemovedFromLoadBalancer()
	{
		if (Config.GetValue("EnableLoadBalancerProbeManager", defaultValue: false))
		{
			return _perfCounterAdapter.GetCountValue(RuntimePerfCounters.WfeHealthCriticalError) == 64;
		}
		return false;
	}
}
