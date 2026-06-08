using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ConversionServices.Local.Environment;

internal sealed class PerfCounterAdapter : PerfCounterAdapterBase
{
	internal PerfCounterAdapter()
	{
	}

	public override void Add(PerfCounterId id, long value)
	{
	}

	public override void Set(PerfCounterId id, long value)
	{
	}

	public override bool SetCorrelationId(IPerfCorrelatable perfCorrelation)
	{
		return false;
	}
}
