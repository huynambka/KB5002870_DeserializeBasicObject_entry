using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B20 RID: 2848
	internal class SPThrottlingRuleLookupHelper : SPRequestManagementRuleLookupHelper<SPThrottlingRule>
	{
		// Token: 0x06007A27 RID: 31271 RVA: 0x00385BF6 File Offset: 0x00383DF6
		public SPThrottlingRuleLookupHelper(SPRequestManagementSettings settings)
			: base(settings)
		{
		}

		// Token: 0x06007A28 RID: 31272 RVA: 0x00385C00 File Offset: 0x00383E00
		internal int GetThreshold(HttpRequest request)
		{
			int num = int.MaxValue;
			List<SPThrottlingRule> matchingRulesForRequest = base.GetMatchingRulesForRequest(request);
			foreach (SPThrottlingRule spthrottlingRule in matchingRulesForRequest)
			{
				ULS.SendTraceTag(1120198U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Throttling rule with name '{0}' matched", new object[] { spthrottlingRule.Name });
				if (spthrottlingRule.Threshold < num)
				{
					num = spthrottlingRule.Threshold;
				}
			}
			ULS.SendTraceTag(106526U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Lookup helper lowest threshold for request is '{0}'", new object[] { num });
			return num;
		}
	}
}
