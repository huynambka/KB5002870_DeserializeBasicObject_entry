using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IGetSetPerfCounterAdapter : IPerfCounterAdapter, ISimplePerfCounterAdapter
{
	void Set(PerfCounterId id, string instanceName, long value);

	void Add(PerfCounterId id, string instanceName, long value);

	long GetCountValue(PerfCounterId id);

	long GetCountValue(PerfCounterId id, string instanceName);

	long GetRawValue(PerfCounterId id);

	long GetRawValue(PerfCounterId id, string instanceName);
}
