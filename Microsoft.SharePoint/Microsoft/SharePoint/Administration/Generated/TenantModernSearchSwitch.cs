using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200011C RID: 284
	internal class TenantModernSearchSwitch : BaseSlapiEvent
	{
		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x0009184C File Offset: 0x0008FA4C
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x00091854 File Offset: 0x0008FA54
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x0009185D File Offset: 0x0008FA5D
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x00091865 File Offset: 0x0008FA65
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Enabled { get; private set; }

		// Token: 0x06000D73 RID: 3443 RVA: 0x00091870 File Offset: 0x0008FA70
		public TenantModernSearchSwitch(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("TenantId", out obj) && obj is Guid)
			{
				this.TenantId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("Enabled", out obj) && obj is bool)
			{
				this.Enabled = (bool)obj;
			}
		}
	}
}
