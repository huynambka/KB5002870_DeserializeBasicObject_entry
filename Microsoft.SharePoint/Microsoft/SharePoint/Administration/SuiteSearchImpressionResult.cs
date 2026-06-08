using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000048 RID: 72
	internal class SuiteSearchImpressionResult : SPSimpleUsageEvent
	{
		// Token: 0x0600031D RID: 797 RVA: 0x00075B27 File Offset: 0x00073D27
		public SuiteSearchImpressionResult(string pPageImpressionId, string pBlockIndex, string pChangedDate, string pResultId, string pResultPosition, string pResultType)
		{
			this.PageImpressionId = pPageImpressionId;
			this.BlockIndex = pBlockIndex;
			this.ChangedDate = pChangedDate;
			this.ResultId = pResultId;
			this.ResultPosition = pResultPosition;
			this.ResultType = pResultType;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00075B5C File Offset: 0x00073D5C
		internal SuiteSearchImpressionResult()
		{
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00075B64 File Offset: 0x00073D64
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "PageImpressionId", this.PageImpressionId },
					{ "BlockIndex", this.BlockIndex },
					{ "ChangedDate", this.ChangedDate },
					{ "ResultId", this.ResultId },
					{ "ResultPosition", this.ResultPosition },
					{ "ResultType", this.ResultType }
				};
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00075BDE File Offset: 0x00073DDE
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SuiteSearchImpressionResult", this.PropertyDictionary);
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00075BF0 File Offset: 0x00073DF0
		public static void WriteLog(string pPageImpressionId, string pBlockIndex, string pChangedDate, string pResultId, string pResultPosition, string pResultType)
		{
			SPSimpleUsageEventLog.WriteLog("SuiteSearchImpressionResult", new Dictionary<string, object>
			{
				{ "PageImpressionId", pPageImpressionId },
				{ "BlockIndex", pBlockIndex },
				{ "ChangedDate", pChangedDate },
				{ "ResultId", pResultId },
				{ "ResultPosition", pResultPosition },
				{ "ResultType", pResultType }
			});
		}

		// Token: 0x04000120 RID: 288
		internal string PageImpressionId;

		// Token: 0x04000121 RID: 289
		internal string BlockIndex;

		// Token: 0x04000122 RID: 290
		internal string ChangedDate;

		// Token: 0x04000123 RID: 291
		internal string ResultId;

		// Token: 0x04000124 RID: 292
		internal string ResultPosition;

		// Token: 0x04000125 RID: 293
		internal string ResultType;
	}
}
