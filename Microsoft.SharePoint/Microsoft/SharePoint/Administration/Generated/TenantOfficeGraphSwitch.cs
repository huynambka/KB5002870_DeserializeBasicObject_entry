using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200011B RID: 283
	internal class TenantOfficeGraphSwitch : BaseSlapiEvent
	{
		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x000917C4 File Offset: 0x0008F9C4
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x000917CC File Offset: 0x0008F9CC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x000917D5 File Offset: 0x0008F9D5
		// (set) Token: 0x06000D6D RID: 3437 RVA: 0x000917DD File Offset: 0x0008F9DD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Enabled { get; private set; }

		// Token: 0x06000D6E RID: 3438 RVA: 0x000917E8 File Offset: 0x0008F9E8
		public TenantOfficeGraphSwitch(SPLogEventUsageEntry entry)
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
