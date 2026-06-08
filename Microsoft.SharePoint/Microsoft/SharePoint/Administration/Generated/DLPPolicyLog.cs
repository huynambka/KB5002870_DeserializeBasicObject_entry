using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000117 RID: 279
	internal class DLPPolicyLog : BaseSlapiEvent
	{
		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x000912F4 File Offset: 0x0008F4F4
		// (set) Token: 0x06000D3B RID: 3387 RVA: 0x000912FC File Offset: 0x0008F4FC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid IncidentId { get; private set; }

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x00091305 File Offset: 0x0008F505
		// (set) Token: 0x06000D3D RID: 3389 RVA: 0x0009130D File Offset: 0x0008F50D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string CategoryIdentifiers { get; private set; }

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x00091316 File Offset: 0x0008F516
		// (set) Token: 0x06000D3F RID: 3391 RVA: 0x0009131E File Offset: 0x0008F51E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string CustomData { get; private set; }

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x00091327 File Offset: 0x0008F527
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x0009132F File Offset: 0x0008F52F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string InternalData { get; private set; }

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x00091338 File Offset: 0x0008F538
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x00091340 File Offset: 0x0008F540
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Operation { get; private set; }

		// Token: 0x06000D44 RID: 3396 RVA: 0x0009134C File Offset: 0x0008F54C
		public DLPPolicyLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("IncidentId", out obj) && obj is Guid)
			{
				this.IncidentId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("CategoryIdentifiers", out obj))
			{
				this.CategoryIdentifiers = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("CustomData", out obj))
			{
				this.CustomData = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("InternalData", out obj))
			{
				this.InternalData = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Operation", out obj))
			{
				this.Operation = obj as string;
			}
		}
	}
}
