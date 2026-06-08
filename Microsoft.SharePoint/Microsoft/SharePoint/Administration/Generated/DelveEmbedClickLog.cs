using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000120 RID: 288
	internal class DelveEmbedClickLog : BaseSlapiEvent
	{
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x00092164 File Offset: 0x00090364
		// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x0009216C File Offset: 0x0009036C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid DelveEmbedId { get; private set; }

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x00092175 File Offset: 0x00090375
		// (set) Token: 0x06000DC6 RID: 3526 RVA: 0x0009217D File Offset: 0x0009037D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string TargetUrl { get; private set; }

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x00092186 File Offset: 0x00090386
		// (set) Token: 0x06000DC8 RID: 3528 RVA: 0x0009218E File Offset: 0x0009038E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string LinkType { get; private set; }

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x00092197 File Offset: 0x00090397
		// (set) Token: 0x06000DCA RID: 3530 RVA: 0x0009219F File Offset: 0x0009039F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Redirected { get; private set; }

		// Token: 0x06000DCB RID: 3531 RVA: 0x000921A8 File Offset: 0x000903A8
		public DelveEmbedClickLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("DelveEmbedId", out obj) && obj is Guid)
			{
				this.DelveEmbedId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("TargetUrl", out obj))
			{
				this.TargetUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("LinkType", out obj))
			{
				this.LinkType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Redirected", out obj) && obj is bool)
			{
				this.Redirected = (bool)obj;
			}
		}
	}
}
