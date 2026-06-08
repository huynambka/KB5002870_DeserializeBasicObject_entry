using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200007B RID: 123
	internal class EgregiousMonitoredScope : SPSimpleUsageEvent
	{
		// Token: 0x0600041C RID: 1052 RVA: 0x0007B9B8 File Offset: 0x00079BB8
		public EgregiousMonitoredScope(string pName, string pParentName, long pDuration, long pCpuDuration, int pQueryCount)
		{
			this.Name = pName;
			this.ParentName = pParentName;
			this.Duration = pDuration;
			this.CpuDuration = pCpuDuration;
			this.QueryCount = pQueryCount;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0007B9E5 File Offset: 0x00079BE5
		internal EgregiousMonitoredScope()
		{
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0007B9F0 File Offset: 0x00079BF0
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Name", this.Name },
					{ "ParentName", this.ParentName },
					{ "Duration", this.Duration },
					{ "CpuDuration", this.CpuDuration },
					{ "QueryCount", this.QueryCount }
				};
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0007BA68 File Offset: 0x00079C68
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("EgregiousMonitoredScope", this.PropertyDictionary);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0007BA7C File Offset: 0x00079C7C
		public static void WriteLog(string pName, string pParentName, long pDuration, long pCpuDuration, int pQueryCount)
		{
			SPSimpleUsageEventLog.WriteLog("EgregiousMonitoredScope", new Dictionary<string, object>
			{
				{ "Name", pName },
				{ "ParentName", pParentName },
				{ "Duration", pDuration },
				{ "CpuDuration", pCpuDuration },
				{ "QueryCount", pQueryCount }
			});
		}

		// Token: 0x040002E1 RID: 737
		internal string Name;

		// Token: 0x040002E2 RID: 738
		internal string ParentName;

		// Token: 0x040002E3 RID: 739
		internal long Duration;

		// Token: 0x040002E4 RID: 740
		internal long CpuDuration;

		// Token: 0x040002E5 RID: 741
		internal int QueryCount;
	}
}
