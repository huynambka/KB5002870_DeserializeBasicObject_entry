using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000090 RID: 144
	internal class TenantPraiseSwitch : SPSimpleUsageEvent
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x0007DF94 File Offset: 0x0007C194
		public TenantPraiseSwitch(Guid pTenantId, bool pEnabled)
		{
			this.TenantId = pTenantId;
			this.Enabled = pEnabled;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0007DFAA File Offset: 0x0007C1AA
		internal TenantPraiseSwitch()
		{
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0007DFB4 File Offset: 0x0007C1B4
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "TenantId", this.TenantId },
					{ "Enabled", this.Enabled }
				};
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0007DFF4 File Offset: 0x0007C1F4
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("TenantPraiseSwitch", this.PropertyDictionary);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0007E008 File Offset: 0x0007C208
		public static void WriteLog(Guid pTenantId, bool pEnabled)
		{
			SPSimpleUsageEventLog.WriteLog("TenantPraiseSwitch", new Dictionary<string, object>
			{
				{ "TenantId", pTenantId },
				{ "Enabled", pEnabled }
			});
		}

		// Token: 0x0400039C RID: 924
		internal Guid TenantId;

		// Token: 0x0400039D RID: 925
		internal bool Enabled;
	}
}
