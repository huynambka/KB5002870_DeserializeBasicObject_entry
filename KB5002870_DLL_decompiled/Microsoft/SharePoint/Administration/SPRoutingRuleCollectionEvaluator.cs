using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPRoutingRuleCollectionEvaluator : SPRequestManagementRuleEvaluator<SPRoutingRule>
{
	public SPRoutingRuleCollectionEvaluator(SPRequestManagementSettings settings)
		: base(settings)
	{
	}

	internal SPRoutingTargetPoolCollection EvaluateRoutingRules(HttpRequest request)
	{
		EnsureFreshData();
		SPRoutingTargetPoolCollection sPRoutingTargetPoolCollection = new SPRoutingTargetPoolCollection();
		if (m_LookupHelpers != null)
		{
			foreach (int key in m_LookupHelpers.Keys)
			{
				ULS.SendTraceTag(1120162u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Evaluating rules for execution group '{0}'", key);
				if (m_LookupHelpers[key] is SPRoutingRuleLookupHelper sPRoutingRuleLookupHelper)
				{
					sPRoutingTargetPoolCollection = sPRoutingRuleLookupHelper.EvaluateRoutingRules(request);
					if (sPRoutingTargetPoolCollection.Count > 0)
					{
						ULS.SendTraceTag(1120163u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found matching rule in execution group '{0}'", key);
						break;
					}
				}
			}
		}
		return sPRoutingTargetPoolCollection;
	}

	protected override SPRequestManagementRuleLookupHelper<SPRoutingRule> CreateLookupHelper()
	{
		return new SPRoutingRuleLookupHelper(m_Settings);
	}

	protected override SPRequestManagementRuleCollection<SPRoutingRule> GetPersistedRules()
	{
		return m_Settings.RoutingRules;
	}

	protected override bool IsUpdateEnabled()
	{
		if (m_Settings.RoutingEnabled)
		{
			return m_Settings.IsRequestManagementServiceOnline();
		}
		return false;
	}
}
