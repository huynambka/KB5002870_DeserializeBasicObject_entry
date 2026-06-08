using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPThrottlingRuleLookupHelper : SPRequestManagementRuleLookupHelper<SPThrottlingRule>
{
	public SPThrottlingRuleLookupHelper(SPRequestManagementSettings settings)
		: base(settings)
	{
	}

	internal int GetThreshold(HttpRequest request)
	{
		int num = int.MaxValue;
		List<SPThrottlingRule> matchingRulesForRequest = GetMatchingRulesForRequest(request);
		foreach (SPThrottlingRule item in matchingRulesForRequest)
		{
			ULS.SendTraceTag(1120198u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Throttling rule with name '{0}' matched", item.Name);
			if (item.Threshold < num)
			{
				num = item.Threshold;
			}
		}
		ULS.SendTraceTag(106526u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Lookup helper lowest threshold for request is '{0}'", num);
		return num;
	}
}
