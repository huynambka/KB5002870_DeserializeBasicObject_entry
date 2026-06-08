using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000F4 RID: 244
	internal class YammerPanelCollapseExpand : BaseSlapiEvent
	{
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x0008A048 File Offset: 0x00088248
		// (set) Token: 0x060008FA RID: 2298 RVA: 0x0008A050 File Offset: 0x00088250
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Collapsed { get; private set; }

		// Token: 0x060008FB RID: 2299 RVA: 0x0008A05C File Offset: 0x0008825C
		public YammerPanelCollapseExpand(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Collapsed", out obj) && obj is bool)
			{
				this.Collapsed = (bool)obj;
			}
		}
	}
}
