using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000CA RID: 202
	internal class YammerPanelWOPIError : BaseSlapiEvent
	{
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x000863FC File Offset: 0x000845FC
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00086404 File Offset: 0x00084604
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ErrorCode { get; private set; }

		// Token: 0x060006B1 RID: 1713 RVA: 0x00086410 File Offset: 0x00084610
		public YammerPanelWOPIError(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ErrorCode", out obj) && obj is int)
			{
				this.ErrorCode = (int)obj;
			}
		}
	}
}
