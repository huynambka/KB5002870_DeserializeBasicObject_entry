using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPRequestManagementPerformanceCounters
{
	private static string s_prefix;

	internal static ULSPerfmonInstance GetInstance(string name)
	{
		if (s_prefix == null)
		{
			s_prefix = SPPerformanceCounterAgent.GetInstanceName();
		}
		string text = s_prefix;
		if (!string.IsNullOrEmpty(name))
		{
			text = text + " : " + name;
		}
		return ULSPerfmonInstanceManager.GetInstance(POID.RequestManagement_Obj, text);
	}
}
