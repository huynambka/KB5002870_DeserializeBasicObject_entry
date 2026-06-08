using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000B5 RID: 181
	internal class QueryResultImpressionBlock : BaseSlapiEvent
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x00084438 File Offset: 0x00082638
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x00084440 File Offset: 0x00082640
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid BlockId { get; private set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00084449 File Offset: 0x00082649
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x00084451 File Offset: 0x00082651
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int BlockIndex { get; private set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x0008445A File Offset: 0x0008265A
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x00084462 File Offset: 0x00082662
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int BlockType { get; private set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0008446B File Offset: 0x0008266B
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x00084473 File Offset: 0x00082673
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int QueryConditionRuleType { get; private set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0008447C File Offset: 0x0008267C
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x00084484 File Offset: 0x00082684
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TotalResultCount { get; private set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0008448D File Offset: 0x0008268D
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x00084495 File Offset: 0x00082695
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PageImpressionId { get; private set; }

		// Token: 0x06000580 RID: 1408 RVA: 0x000844A0 File Offset: 0x000826A0
		public QueryResultImpressionBlock(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("BlockId", out obj) && obj is Guid)
			{
				this.BlockId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("BlockIndex", out obj) && obj is int)
			{
				this.BlockIndex = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("BlockType", out obj) && obj is int)
			{
				this.BlockType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryConditionRuleType", out obj) && obj is int)
			{
				this.QueryConditionRuleType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalResultCount", out obj))
			{
				this.TotalResultCount = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PageImpressionId", out obj))
			{
				this.PageImpressionId = obj as string;
			}
		}
	}
}
