using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200011E RID: 286
	internal class ProjectCircuitBreakerWarmUpLog : BaseSlapiEvent
	{
		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x0009195C File Offset: 0x0008FB5C
		// (set) Token: 0x06000D7A RID: 3450 RVA: 0x00091964 File Offset: 0x0008FB64
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TenantHost { get; private set; }

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x0009196D File Offset: 0x0008FB6D
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x00091975 File Offset: 0x0008FB75
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string IncomingUrl { get; private set; }

		// Token: 0x06000D7D RID: 3453 RVA: 0x00091980 File Offset: 0x0008FB80
		public ProjectCircuitBreakerWarmUpLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("TenantHost", out obj))
			{
				this.TenantHost = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IncomingUrl", out obj))
			{
				this.IncomingUrl = obj as string;
			}
		}
	}
}
