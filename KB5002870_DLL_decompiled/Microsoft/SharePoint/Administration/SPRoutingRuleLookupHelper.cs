using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPRoutingRuleLookupHelper : SPRequestManagementRuleLookupHelper<SPRoutingRule>
{
	public SPRoutingRuleLookupHelper(SPRequestManagementSettings settings)
		: base(settings)
	{
	}

	internal SPRoutingTargetPoolCollection EvaluateRoutingRules(HttpRequest request)
	{
		SPRoutingTargetPoolCollection sPRoutingTargetPoolCollection = new SPRoutingTargetPoolCollection();
		List<SPRoutingRule> matchingRulesForRequest = GetMatchingRulesForRequest(request);
		foreach (SPRoutingRule item in matchingRulesForRequest)
		{
			ULS.SendTraceTag(1120193u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Routing rule with name '{0}' matched", item.Name);
			SPRoutingMachinePool machinePool = item.MachinePool;
			if (machinePool == null)
			{
				ULS.SendTraceTag(1622681u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Routing rule with name '{0}' refers to non-existent machine pool", item.Name);
			}
			else
			{
				sPRoutingTargetPoolCollection.Ensure(machinePool);
			}
		}
		return sPRoutingTargetPoolCollection;
	}
}
