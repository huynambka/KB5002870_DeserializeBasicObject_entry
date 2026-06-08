using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200006B RID: 107
	internal class YammerPanelCollapseExpand : SPSimpleUsageEvent
	{
		// Token: 0x060003CC RID: 972 RVA: 0x00078ED4 File Offset: 0x000770D4
		public YammerPanelCollapseExpand(bool pCollapsed)
		{
			this.Collapsed = pCollapsed;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00078EE3 File Offset: 0x000770E3
		internal YammerPanelCollapseExpand()
		{
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00078EEC File Offset: 0x000770EC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object> { { "Collapsed", this.Collapsed } };
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00078F16 File Offset: 0x00077116
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("YammerPanelCollapseExpand", this.PropertyDictionary);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00078F28 File Offset: 0x00077128
		public static void WriteLog(bool pCollapsed)
		{
			SPSimpleUsageEventLog.WriteLog("YammerPanelCollapseExpand", new Dictionary<string, object> { { "Collapsed", pCollapsed } });
		}

		// Token: 0x0400020D RID: 525
		internal bool Collapsed;
	}
}
