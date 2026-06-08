using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B15 RID: 2837
	internal class SPRoutingRuleLookupHelper : SPRequestManagementRuleLookupHelper<SPRoutingRule>
	{
		// Token: 0x060079F2 RID: 31218 RVA: 0x00385066 File Offset: 0x00383266
		public SPRoutingRuleLookupHelper(SPRequestManagementSettings settings)
			: base(settings)
		{
		}

		// Token: 0x060079F3 RID: 31219 RVA: 0x00385070 File Offset: 0x00383270
		internal SPRoutingTargetPoolCollection EvaluateRoutingRules(HttpRequest request)
		{
			SPRoutingTargetPoolCollection sproutingTargetPoolCollection = new SPRoutingTargetPoolCollection();
			List<SPRoutingRule> matchingRulesForRequest = base.GetMatchingRulesForRequest(request);
			foreach (SPRoutingRule sproutingRule in matchingRulesForRequest)
			{
				ULS.SendTraceTag(1120193U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Routing rule with name '{0}' matched", new object[] { sproutingRule.Name });
				SPRoutingMachinePool machinePool = sproutingRule.MachinePool;
				if (machinePool == null)
				{
					ULS.SendTraceTag(1622681U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Routing rule with name '{0}' refers to non-existent machine pool", new object[] { sproutingRule.Name });
				}
				else
				{
					sproutingTargetPoolCollection.Ensure(machinePool);
				}
			}
			return sproutingTargetPoolCollection;
		}
	}
}
