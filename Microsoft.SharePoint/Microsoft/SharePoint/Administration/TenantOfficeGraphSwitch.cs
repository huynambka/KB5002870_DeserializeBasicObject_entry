using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200008E RID: 142
	internal class TenantOfficeGraphSwitch : SPSimpleUsageEvent
	{
		// Token: 0x0600047B RID: 1147 RVA: 0x0007DE2B File Offset: 0x0007C02B
		public TenantOfficeGraphSwitch(Guid pTenantId, bool pEnabled)
		{
			this.TenantId = pTenantId;
			this.Enabled = pEnabled;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0007DE41 File Offset: 0x0007C041
		internal TenantOfficeGraphSwitch()
		{
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0007DE4C File Offset: 0x0007C04C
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

		// Token: 0x0600047E RID: 1150 RVA: 0x0007DE8C File Offset: 0x0007C08C
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("TenantOfficeGraphSwitch", this.PropertyDictionary);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0007DEA0 File Offset: 0x0007C0A0
		public static void WriteLog(Guid pTenantId, bool pEnabled)
		{
			SPSimpleUsageEventLog.WriteLog("TenantOfficeGraphSwitch", new Dictionary<string, object>
			{
				{ "TenantId", pTenantId },
				{ "Enabled", pEnabled }
			});
		}

		// Token: 0x04000398 RID: 920
		internal Guid TenantId;

		// Token: 0x04000399 RID: 921
		internal bool Enabled;
	}
}
