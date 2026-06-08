using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AF3 RID: 2803
	internal sealed class SPRequestManagementPerformanceCounters
	{
		// Token: 0x060078B1 RID: 30897 RVA: 0x0037E6AC File Offset: 0x0037C8AC
		internal static ULSPerfmonInstance GetInstance(string name)
		{
			if (SPRequestManagementPerformanceCounters.s_prefix == null)
			{
				SPRequestManagementPerformanceCounters.s_prefix = SPPerformanceCounterAgent.GetInstanceName();
			}
			string text = SPRequestManagementPerformanceCounters.s_prefix;
			if (!string.IsNullOrEmpty(name))
			{
				text = text + " : " + name;
			}
			return ULSPerfmonInstanceManager.GetInstance(POID.RequestManagement_Obj, text);
		}

		// Token: 0x04004492 RID: 17554
		private static string s_prefix;
	}
}
