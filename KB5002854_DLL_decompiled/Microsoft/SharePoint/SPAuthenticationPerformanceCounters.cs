using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPAuthenticationPerformanceCounters
{
	private static readonly ULSPerfmonInstance _PerfmonInstance = ULSPerfmonInstanceManager.GetInstance(POID.SPAuth_Obj, PerfmonInstanceName);

	private static string PerfmonInstanceName => SPPerformanceCounterAgent.GetInstanceName();

	internal static ULSPerfmonInstance PerfmonInstance => _PerfmonInstance;
}
