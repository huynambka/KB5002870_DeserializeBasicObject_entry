using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000042 RID: 66
	public class PeopleSearchInstrumentation : SPSimpleUsageEvent
	{
		// Token: 0x060002FF RID: 767 RVA: 0x000756E6 File Offset: 0x000738E6
		public PeopleSearchInstrumentation(string pSubFeature, string pAnalysisResult)
		{
			this.SubFeature = pSubFeature;
			this.AnalysisResult = pAnalysisResult;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x000756FC File Offset: 0x000738FC
		internal PeopleSearchInstrumentation()
		{
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00075704 File Offset: 0x00073904
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SubFeature", this.SubFeature },
					{ "AnalysisResult", this.AnalysisResult }
				};
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0007573A File Offset: 0x0007393A
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("PeopleSearchInstrumentation", this.PropertyDictionary);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0007574C File Offset: 0x0007394C
		public static void WriteLog(string pSubFeature, string pAnalysisResult)
		{
			SPSimpleUsageEventLog.WriteLog("PeopleSearchInstrumentation", new Dictionary<string, object>
			{
				{ "SubFeature", pSubFeature },
				{ "AnalysisResult", pAnalysisResult }
			});
		}

		// Token: 0x04000111 RID: 273
		internal string SubFeature;

		// Token: 0x04000112 RID: 274
		internal string AnalysisResult;
	}
}
