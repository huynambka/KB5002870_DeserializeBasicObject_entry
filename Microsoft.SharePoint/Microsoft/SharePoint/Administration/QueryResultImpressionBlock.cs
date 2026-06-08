using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200002F RID: 47
	internal class QueryResultImpressionBlock : SPSimpleUsageEvent
	{
		// Token: 0x060002A0 RID: 672 RVA: 0x0007399A File Offset: 0x00071B9A
		public QueryResultImpressionBlock(Guid pBlockId, int pBlockIndex, int pBlockType, int pQueryConditionRuleType, string pTotalResultCount, string pPageImpressionId)
		{
			this.BlockId = pBlockId;
			this.BlockIndex = pBlockIndex;
			this.BlockType = pBlockType;
			this.QueryConditionRuleType = pQueryConditionRuleType;
			this.TotalResultCount = pTotalResultCount;
			this.PageImpressionId = pPageImpressionId;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x000739CF File Offset: 0x00071BCF
		internal QueryResultImpressionBlock()
		{
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x000739D8 File Offset: 0x00071BD8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "BlockId", this.BlockId },
					{ "BlockIndex", this.BlockIndex },
					{ "BlockType", this.BlockType },
					{ "QueryConditionRuleType", this.QueryConditionRuleType },
					{ "TotalResultCount", this.TotalResultCount },
					{ "PageImpressionId", this.PageImpressionId }
				};
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00073A66 File Offset: 0x00071C66
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("QueryResultImpressionBlock", this.PropertyDictionary);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00073A78 File Offset: 0x00071C78
		public static void WriteLog(Guid pBlockId, int pBlockIndex, int pBlockType, int pQueryConditionRuleType, string pTotalResultCount, string pPageImpressionId)
		{
			SPSimpleUsageEventLog.WriteLog("QueryResultImpressionBlock", new Dictionary<string, object>
			{
				{ "BlockId", pBlockId },
				{ "BlockIndex", pBlockIndex },
				{ "BlockType", pBlockType },
				{ "QueryConditionRuleType", pQueryConditionRuleType },
				{ "TotalResultCount", pTotalResultCount },
				{ "PageImpressionId", pPageImpressionId }
			});
		}

		// Token: 0x04000085 RID: 133
		internal Guid BlockId;

		// Token: 0x04000086 RID: 134
		internal int BlockIndex;

		// Token: 0x04000087 RID: 135
		internal int BlockType;

		// Token: 0x04000088 RID: 136
		internal int QueryConditionRuleType;

		// Token: 0x04000089 RID: 137
		internal string TotalResultCount;

		// Token: 0x0400008A RID: 138
		internal string PageImpressionId;
	}
}
