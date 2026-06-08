using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000B7 RID: 183
	internal class QueryResultPageClick : BaseSlapiEvent
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0008477C File Offset: 0x0008297C
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x00084784 File Offset: 0x00082984
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int BlockType { get; private set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0008478D File Offset: 0x0008298D
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x00084795 File Offset: 0x00082995
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime ClickTime { get; private set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0008479E File Offset: 0x0008299E
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x000847A6 File Offset: 0x000829A6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ClickType { get; private set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x000847AF File Offset: 0x000829AF
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x000847B7 File Offset: 0x000829B7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PageImpressionId { get; private set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x000847C0 File Offset: 0x000829C0
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x000847C8 File Offset: 0x000829C8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ResultPosition { get; private set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x000847D1 File Offset: 0x000829D1
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x000847D9 File Offset: 0x000829D9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SubResultIndex { get; private set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x000847E2 File Offset: 0x000829E2
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x000847EA File Offset: 0x000829EA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x060005A2 RID: 1442 RVA: 0x000847F4 File Offset: 0x000829F4
		public QueryResultPageClick(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("BlockType", out obj) && obj is int)
			{
				this.BlockType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ClickTime", out obj) && obj is DateTime)
			{
				this.ClickTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("ClickType", out obj) && obj is int)
			{
				this.ClickType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("PageImpressionId", out obj))
			{
				this.PageImpressionId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ResultPosition", out obj) && obj is int)
			{
				this.ResultPosition = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SubResultIndex", out obj) && obj is int)
			{
				this.SubResultIndex = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("TenantId", out obj) && obj is Guid)
			{
				this.TenantId = (Guid)obj;
			}
		}
	}
}
