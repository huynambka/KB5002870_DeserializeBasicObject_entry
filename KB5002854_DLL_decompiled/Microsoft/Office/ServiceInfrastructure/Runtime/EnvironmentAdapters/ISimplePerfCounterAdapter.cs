using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface ISimplePerfCounterAdapter
{
	void Set(PerfCounterId id, long value);

	void Add(PerfCounterId id, long value);
}
