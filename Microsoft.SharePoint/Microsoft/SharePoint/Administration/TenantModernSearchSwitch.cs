using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200008F RID: 143
	internal class TenantModernSearchSwitch : SPSimpleUsageEvent
	{
		// Token: 0x06000480 RID: 1152 RVA: 0x0007DEE0 File Offset: 0x0007C0E0
		public TenantModernSearchSwitch(Guid pTenantId, bool pEnabled)
		{
			this.TenantId = pTenantId;
			this.Enabled = pEnabled;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0007DEF6 File Offset: 0x0007C0F6
		internal TenantModernSearchSwitch()
		{
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0007DF00 File Offset: 0x0007C100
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

		// Token: 0x06000483 RID: 1155 RVA: 0x0007DF40 File Offset: 0x0007C140
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("TenantModernSearchSwitch", this.PropertyDictionary);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0007DF54 File Offset: 0x0007C154
		public static void WriteLog(Guid pTenantId, bool pEnabled)
		{
			SPSimpleUsageEventLog.WriteLog("TenantModernSearchSwitch", new Dictionary<string, object>
			{
				{ "TenantId", pTenantId },
				{ "Enabled", pEnabled }
			});
		}

		// Token: 0x0400039A RID: 922
		internal Guid TenantId;

		// Token: 0x0400039B RID: 923
		internal bool Enabled;
	}
}
