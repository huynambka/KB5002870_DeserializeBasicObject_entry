using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000091 RID: 145
	internal class ProjectCircuitBreakerWarmUpLog : SPSimpleUsageEvent
	{
		// Token: 0x0600048A RID: 1162 RVA: 0x0007E048 File Offset: 0x0007C248
		public ProjectCircuitBreakerWarmUpLog(string pMachineName, string pTenantHost, string pIncomingUrl)
		{
			this.MachineName = pMachineName;
			this.TenantHost = pTenantHost;
			this.IncomingUrl = pIncomingUrl;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0007E065 File Offset: 0x0007C265
		internal ProjectCircuitBreakerWarmUpLog()
		{
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x0007E070 File Offset: 0x0007C270
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "MachineName", this.MachineName },
					{ "TenantHost", this.TenantHost },
					{ "IncomingUrl", this.IncomingUrl }
				};
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0007E0B7 File Offset: 0x0007C2B7
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectCircuitBreakerWarmUpLog", this.PropertyDictionary);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0007E0CC File Offset: 0x0007C2CC
		public static void WriteLog(string pMachineName, string pTenantHost, string pIncomingUrl)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectCircuitBreakerWarmUpLog", new Dictionary<string, object>
			{
				{ "MachineName", pMachineName },
				{ "TenantHost", pTenantHost },
				{ "IncomingUrl", pIncomingUrl }
			});
		}

		// Token: 0x0400039E RID: 926
		internal string MachineName;

		// Token: 0x0400039F RID: 927
		internal string TenantHost;

		// Token: 0x040003A0 RID: 928
		internal string IncomingUrl;
	}
}
