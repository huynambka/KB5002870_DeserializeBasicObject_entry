using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.Web.Environment.OfficeServer;

public class PerfCounterAdapter : PerfCounterAdapterBase
{
	public override bool SetCorrelationId(IPerfCorrelatable perfCorrelation)
	{
		return false;
	}

	public override void Add(PerfCounterId id, long value)
	{
		PCID pCID = UlsMapping.PerfCounterIdToUlsPerfCounterId(id);
		if (pCID != null)
		{
			ULS.PerfmonIncrement(pCID, value);
		}
	}

	public override void Set(PerfCounterId id, long value)
	{
		PCID pCID = UlsMapping.PerfCounterIdToUlsPerfCounterId(id);
		if (pCID != null)
		{
			ULS.PerfmonSet(pCID, value);
		}
	}
}
