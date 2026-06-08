using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200004A RID: 74
	internal class SuiteSearchSmiley : SPSimpleUsageEvent
	{
		// Token: 0x06000327 RID: 807 RVA: 0x00075D42 File Offset: 0x00073F42
		public SuiteSearchSmiley(string pPageImpressionId, string pSmileyType, string pMessage)
		{
			this.PageImpressionId = pPageImpressionId;
			this.SmileyType = pSmileyType;
			this.Message = pMessage;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00075D5F File Offset: 0x00073F5F
		internal SuiteSearchSmiley()
		{
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000329 RID: 809 RVA: 0x00075D68 File Offset: 0x00073F68
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "PageImpressionId", this.PageImpressionId },
					{ "SmileyType", this.SmileyType },
					{ "Message", this.Message }
				};
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00075DAF File Offset: 0x00073FAF
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SuiteSearchSmiley", this.PropertyDictionary);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00075DC4 File Offset: 0x00073FC4
		public static void WriteLog(string pPageImpressionId, string pSmileyType, string pMessage)
		{
			SPSimpleUsageEventLog.WriteLog("SuiteSearchSmiley", new Dictionary<string, object>
			{
				{ "PageImpressionId", pPageImpressionId },
				{ "SmileyType", pSmileyType },
				{ "Message", pMessage }
			});
		}

		// Token: 0x0400012A RID: 298
		internal string PageImpressionId;

		// Token: 0x0400012B RID: 299
		internal string SmileyType;

		// Token: 0x0400012C RID: 300
		internal string Message;
	}
}
