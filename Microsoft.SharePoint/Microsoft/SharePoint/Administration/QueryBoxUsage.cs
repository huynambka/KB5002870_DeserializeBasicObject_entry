using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000041 RID: 65
	internal class QueryBoxUsage : SPSimpleUsageEvent
	{
		// Token: 0x060002FA RID: 762 RVA: 0x0007566A File Offset: 0x0007386A
		public QueryBoxUsage(string pPageUrl)
		{
			this.PageUrl = pPageUrl;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00075679 File Offset: 0x00073879
		internal QueryBoxUsage()
		{
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060002FC RID: 764 RVA: 0x00075684 File Offset: 0x00073884
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object> { { "PageUrl", this.PageUrl } };
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000756A9 File Offset: 0x000738A9
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("QueryBoxUsage", this.PropertyDictionary);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x000756BC File Offset: 0x000738BC
		public static void WriteLog(string pPageUrl)
		{
			SPSimpleUsageEventLog.WriteLog("QueryBoxUsage", new Dictionary<string, object> { { "PageUrl", pPageUrl } });
		}

		// Token: 0x04000110 RID: 272
		internal string PageUrl;
	}
}
