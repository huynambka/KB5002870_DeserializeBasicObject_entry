using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000047 RID: 71
	internal class SuiteSearchImpressionBlock : SPSimpleUsageEvent
	{
		// Token: 0x06000318 RID: 792 RVA: 0x00075A1A File Offset: 0x00073C1A
		public SuiteSearchImpressionBlock(string pPageImpressionId, string pBlockIndex, string pBlockType, string pLatency, string pSourcePageImpressionId)
		{
			this.PageImpressionId = pPageImpressionId;
			this.BlockIndex = pBlockIndex;
			this.BlockType = pBlockType;
			this.Latency = pLatency;
			this.SourcePageImpressionId = pSourcePageImpressionId;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00075A47 File Offset: 0x00073C47
		internal SuiteSearchImpressionBlock()
		{
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00075A50 File Offset: 0x00073C50
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "PageImpressionId", this.PageImpressionId },
					{ "BlockIndex", this.BlockIndex },
					{ "BlockType", this.BlockType },
					{ "Latency", this.Latency },
					{ "SourcePageImpressionId", this.SourcePageImpressionId }
				};
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00075AB9 File Offset: 0x00073CB9
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SuiteSearchImpressionBlock", this.PropertyDictionary);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00075ACC File Offset: 0x00073CCC
		public static void WriteLog(string pPageImpressionId, string pBlockIndex, string pBlockType, string pLatency, string pSourcePageImpressionId)
		{
			SPSimpleUsageEventLog.WriteLog("SuiteSearchImpressionBlock", new Dictionary<string, object>
			{
				{ "PageImpressionId", pPageImpressionId },
				{ "BlockIndex", pBlockIndex },
				{ "BlockType", pBlockType },
				{ "Latency", pLatency },
				{ "SourcePageImpressionId", pSourcePageImpressionId }
			});
		}

		// Token: 0x0400011B RID: 283
		internal string PageImpressionId;

		// Token: 0x0400011C RID: 284
		internal string BlockIndex;

		// Token: 0x0400011D RID: 285
		internal string BlockType;

		// Token: 0x0400011E RID: 286
		internal string Latency;

		// Token: 0x0400011F RID: 287
		internal string SourcePageImpressionId;
	}
}
