using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200005A RID: 90
	internal class QueryBoxDisplay : SPSimpleUsageEvent
	{
		// Token: 0x06000377 RID: 887 RVA: 0x00077975 File Offset: 0x00075B75
		public QueryBoxDisplay(string pWebTemplate, string pPageTemplate)
		{
			this.WebTemplate = pWebTemplate;
			this.PageTemplate = pPageTemplate;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0007798B File Offset: 0x00075B8B
		internal QueryBoxDisplay()
		{
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00077994 File Offset: 0x00075B94
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "WebTemplate", this.WebTemplate },
					{ "PageTemplate", this.PageTemplate }
				};
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000779CA File Offset: 0x00075BCA
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("QueryBoxDisplay", this.PropertyDictionary);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x000779DC File Offset: 0x00075BDC
		public static void WriteLog(string pWebTemplate, string pPageTemplate)
		{
			SPSimpleUsageEventLog.WriteLog("QueryBoxDisplay", new Dictionary<string, object>
			{
				{ "WebTemplate", pWebTemplate },
				{ "PageTemplate", pPageTemplate }
			});
		}

		// Token: 0x040001AD RID: 429
		internal string WebTemplate;

		// Token: 0x040001AE RID: 430
		internal string PageTemplate;
	}
}
