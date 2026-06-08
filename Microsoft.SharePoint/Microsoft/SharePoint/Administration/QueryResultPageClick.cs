using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000031 RID: 49
	internal class QueryResultPageClick : SPSimpleUsageEvent
	{
		// Token: 0x060002AA RID: 682 RVA: 0x00073CC2 File Offset: 0x00071EC2
		public QueryResultPageClick(int pBlockType, DateTime pClickTime, int pClickType, string pPageImpressionId, int pResultPosition, int pSubResultIndex, Guid pTenantId)
		{
			this.BlockType = pBlockType;
			this.ClickTime = pClickTime;
			this.ClickType = pClickType;
			this.PageImpressionId = pPageImpressionId;
			this.ResultPosition = pResultPosition;
			this.SubResultIndex = pSubResultIndex;
			this.TenantId = pTenantId;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00073CFF File Offset: 0x00071EFF
		internal QueryResultPageClick()
		{
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00073D08 File Offset: 0x00071F08
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "BlockType", this.BlockType },
					{ "ClickTime", this.ClickTime },
					{ "ClickType", this.ClickType },
					{ "PageImpressionId", this.PageImpressionId },
					{ "ResultPosition", this.ResultPosition },
					{ "SubResultIndex", this.SubResultIndex },
					{ "TenantId", this.TenantId }
				};
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00073DB1 File Offset: 0x00071FB1
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("QueryResultPageClick", this.PropertyDictionary);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00073DC4 File Offset: 0x00071FC4
		public static void WriteLog(int pBlockType, DateTime pClickTime, int pClickType, string pPageImpressionId, int pResultPosition, int pSubResultIndex, Guid pTenantId)
		{
			SPSimpleUsageEventLog.WriteLog("QueryResultPageClick", new Dictionary<string, object>
			{
				{ "BlockType", pBlockType },
				{ "ClickTime", pClickTime },
				{ "ClickType", pClickType },
				{ "PageImpressionId", pPageImpressionId },
				{ "ResultPosition", pResultPosition },
				{ "SubResultIndex", pSubResultIndex },
				{ "TenantId", pTenantId }
			});
		}

		// Token: 0x04000094 RID: 148
		internal int BlockType;

		// Token: 0x04000095 RID: 149
		internal DateTime ClickTime;

		// Token: 0x04000096 RID: 150
		internal int ClickType;

		// Token: 0x04000097 RID: 151
		internal string PageImpressionId;

		// Token: 0x04000098 RID: 152
		internal int ResultPosition;

		// Token: 0x04000099 RID: 153
		internal int SubResultIndex;

		// Token: 0x0400009A RID: 154
		internal Guid TenantId;
	}
}
