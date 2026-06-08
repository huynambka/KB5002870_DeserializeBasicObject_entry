using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Host;

internal sealed class ExcelServerPerfCounterAdapterMoss : ISimplePerfCounterAdapter
{
	public void Set(PerfCounter.PerfCounterId id, long value)
	{
		PCID pCID = MapIdToUlsId(id);
		if (pCID != null)
		{
			ULS.PerfmonSet(pCID, value);
		}
	}

	public void Add(PerfCounter.PerfCounterId id, long value)
	{
		PCID pCID = MapIdToUlsId(id);
		if (pCID != null)
		{
			ULS.PerfmonIncrement(pCID, value);
		}
	}

	private static PCID MapIdToUlsId(PerfCounter.PerfCounterId id)
	{
		return UlsMapping.PerfCounterIdToUlsPerfCounterId(id);
	}
}
