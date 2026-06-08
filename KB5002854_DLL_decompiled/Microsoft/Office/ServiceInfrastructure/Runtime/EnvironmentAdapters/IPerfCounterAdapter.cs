using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IPerfCounterAdapter : ISimplePerfCounterAdapter
{
	bool SetCorrelationId(IPerfCorrelatable perfCorrelation);

	void Initialize();
}
