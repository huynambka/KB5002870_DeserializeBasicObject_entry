using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000030 RID: 48
	internal class QueryResultImpressionResult : SPSimpleUsageEvent
	{
		// Token: 0x060002A5 RID: 677 RVA: 0x00073AF4 File Offset: 0x00071CF4
		public QueryResultImpressionResult(int pBlockType, int pResultPosition, string pUrl, string pPageImpressionId, long pDocId, string pSiteId, string pWebId, string pListId, string pUniqueId)
		{
			this.BlockType = pBlockType;
			this.ResultPosition = pResultPosition;
			this.Url = pUrl;
			this.PageImpressionId = pPageImpressionId;
			this.DocId = pDocId;
			this.SiteId = pSiteId;
			this.WebId = pWebId;
			this.ListId = pListId;
			this.UniqueId = pUniqueId;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00073B4C File Offset: 0x00071D4C
		internal QueryResultImpressionResult()
		{
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00073B54 File Offset: 0x00071D54
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "BlockType", this.BlockType },
					{ "ResultPosition", this.ResultPosition },
					{ "Url", this.Url },
					{ "PageImpressionId", this.PageImpressionId },
					{ "DocId", this.DocId },
					{ "SiteId", this.SiteId },
					{ "WebId", this.WebId },
					{ "ListId", this.ListId },
					{ "UniqueId", this.UniqueId }
				};
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00073C10 File Offset: 0x00071E10
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("QueryResultImpressionResult", this.PropertyDictionary);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00073C24 File Offset: 0x00071E24
		public static void WriteLog(int pBlockType, int pResultPosition, string pUrl, string pPageImpressionId, long pDocId, string pSiteId, string pWebId, string pListId, string pUniqueId)
		{
			SPSimpleUsageEventLog.WriteLog("QueryResultImpressionResult", new Dictionary<string, object>
			{
				{ "BlockType", pBlockType },
				{ "ResultPosition", pResultPosition },
				{ "Url", pUrl },
				{ "PageImpressionId", pPageImpressionId },
				{ "DocId", pDocId },
				{ "SiteId", pSiteId },
				{ "WebId", pWebId },
				{ "ListId", pListId },
				{ "UniqueId", pUniqueId }
			});
		}

		// Token: 0x0400008B RID: 139
		internal int BlockType;

		// Token: 0x0400008C RID: 140
		internal int ResultPosition;

		// Token: 0x0400008D RID: 141
		internal string Url;

		// Token: 0x0400008E RID: 142
		internal string PageImpressionId;

		// Token: 0x0400008F RID: 143
		internal long DocId;

		// Token: 0x04000090 RID: 144
		internal string SiteId;

		// Token: 0x04000091 RID: 145
		internal string WebId;

		// Token: 0x04000092 RID: 146
		internal string ListId;

		// Token: 0x04000093 RID: 147
		internal string UniqueId;
	}
}
