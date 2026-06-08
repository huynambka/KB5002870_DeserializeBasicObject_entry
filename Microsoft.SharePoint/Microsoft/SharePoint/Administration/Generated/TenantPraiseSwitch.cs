using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200011D RID: 285
	internal class TenantPraiseSwitch : BaseSlapiEvent
	{
		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x000918D4 File Offset: 0x0008FAD4
		// (set) Token: 0x06000D75 RID: 3445 RVA: 0x000918DC File Offset: 0x0008FADC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x000918E5 File Offset: 0x0008FAE5
		// (set) Token: 0x06000D77 RID: 3447 RVA: 0x000918ED File Offset: 0x0008FAED
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Enabled { get; private set; }

		// Token: 0x06000D78 RID: 3448 RVA: 0x000918F8 File Offset: 0x0008FAF8
		public TenantPraiseSwitch(SPLogEventUsageEntry entry)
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
