using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000049 RID: 73
	internal class SuiteSearchClick : SPSimpleUsageEvent
	{
		// Token: 0x06000322 RID: 802 RVA: 0x00075C58 File Offset: 0x00073E58
		public SuiteSearchClick(string pPageImpressionId, string pClickBlockIndex, string pClickResultIndex, string pClickType)
		{
			this.PageImpressionId = pPageImpressionId;
			this.ClickBlockIndex = pClickBlockIndex;
			this.ClickResultIndex = pClickResultIndex;
			this.ClickType = pClickType;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00075C7D File Offset: 0x00073E7D
		internal SuiteSearchClick()
		{
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00075C88 File Offset: 0x00073E88
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "PageImpressionId", this.PageImpressionId },
					{ "ClickBlockIndex", this.ClickBlockIndex },
					{ "ClickResultIndex", this.ClickResultIndex },
					{ "ClickType", this.ClickType }
				};
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00075CE0 File Offset: 0x00073EE0
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SuiteSearchClick", this.PropertyDictionary);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00075CF4 File Offset: 0x00073EF4
		public static void WriteLog(string pPageImpressionId, string pClickBlockIndex, string pClickResultIndex, string pClickType)
		{
			SPSimpleUsageEventLog.WriteLog("SuiteSearchClick", new Dictionary<string, object>
			{
				{ "PageImpressionId", pPageImpressionId },
				{ "ClickBlockIndex", pClickBlockIndex },
				{ "ClickResultIndex", pClickResultIndex },
				{ "ClickType", pClickType }
			});
		}

		// Token: 0x04000126 RID: 294
		internal string PageImpressionId;

		// Token: 0x04000127 RID: 295
		internal string ClickBlockIndex;

		// Token: 0x04000128 RID: 296
		internal string ClickResultIndex;

		// Token: 0x04000129 RID: 297
		internal string ClickType;
	}
}
