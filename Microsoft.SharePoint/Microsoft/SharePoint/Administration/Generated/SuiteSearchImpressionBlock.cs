using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000CD RID: 205
	internal class SuiteSearchImpressionBlock : BaseSlapiEvent
	{
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x000864E4 File Offset: 0x000846E4
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x000864EC File Offset: 0x000846EC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PageImpressionId { get; private set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x000864F5 File Offset: 0x000846F5
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x000864FD File Offset: 0x000846FD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BlockIndex { get; private set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x00086506 File Offset: 0x00084706
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x0008650E File Offset: 0x0008470E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BlockType { get; private set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00086517 File Offset: 0x00084717
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x0008651F File Offset: 0x0008471F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Latency { get; private set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00086528 File Offset: 0x00084728
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x00086530 File Offset: 0x00084730
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SourcePageImpressionId { get; private set; }

		// Token: 0x060006C2 RID: 1730 RVA: 0x0008653C File Offset: 0x0008473C
		public SuiteSearchImpressionBlock(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("PageImpressionId", out obj))
			{
				this.PageImpressionId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BlockIndex", out obj))
			{
				this.BlockIndex = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BlockType", out obj))
			{
				this.BlockType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Latency", out obj))
			{
				this.Latency = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SourcePageImpressionId", out obj))
			{
				this.SourcePageImpressionId = obj as string;
			}
		}
	}
}
