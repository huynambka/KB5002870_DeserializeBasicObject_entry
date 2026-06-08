using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001299 RID: 4761
	internal sealed class SPAuthenticationPerformanceCounters
	{
		// Token: 0x1700386A RID: 14442
		// (get) Token: 0x0600BC9E RID: 48286 RVA: 0x004C7EEB File Offset: 0x004C60EB
		private static string PerfmonInstanceName
		{
			get
			{
				return SPPerformanceCounterAgent.GetInstanceName();
			}
		}

		// Token: 0x1700386B RID: 14443
		// (get) Token: 0x0600BC9F RID: 48287 RVA: 0x004C7EF2 File Offset: 0x004C60F2
		internal static ULSPerfmonInstance PerfmonInstance
		{
			get
			{
				return SPAuthenticationPerformanceCounters._PerfmonInstance;
			}
		}

		// Token: 0x04006F4B RID: 28491
		private static readonly ULSPerfmonInstance _PerfmonInstance = ULSPerfmonInstanceManager.GetInstance(POID.SPAuth_Obj, SPAuthenticationPerformanceCounters.PerfmonInstanceName);
	}
}
