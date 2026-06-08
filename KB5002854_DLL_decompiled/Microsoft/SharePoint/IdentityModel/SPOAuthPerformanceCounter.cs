using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPOAuthPerformanceCounter
{
	private PCIDBase PCID { get; set; }

	public SPOAuthPerformanceCounter(PCIDBase pcid)
	{
		PCID = pcid;
	}

	public void Increment(long value)
	{
		SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID, value);
	}

	public void Increment()
	{
		SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID, 1L);
	}
}
