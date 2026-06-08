using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000046 RID: 70
	internal class SuiteSearchImpression : SPSimpleUsageEvent
	{
		// Token: 0x06000313 RID: 787 RVA: 0x0007599F File Offset: 0x00073B9F
		public SuiteSearchImpression(string pPageImpressionId)
		{
			this.PageImpressionId = pPageImpressionId;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x000759AE File Offset: 0x00073BAE
		internal SuiteSearchImpression()
		{
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000315 RID: 789 RVA: 0x000759B8 File Offset: 0x00073BB8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object> { { "PageImpressionId", this.PageImpressionId } };
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x000759DD File Offset: 0x00073BDD
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SuiteSearchImpression", this.PropertyDictionary);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x000759F0 File Offset: 0x00073BF0
		public static void WriteLog(string pPageImpressionId)
		{
			SPSimpleUsageEventLog.WriteLog("SuiteSearchImpression", new Dictionary<string, object> { { "PageImpressionId", pPageImpressionId } });
		}

		// Token: 0x0400011A RID: 282
		internal string PageImpressionId;
	}
}
