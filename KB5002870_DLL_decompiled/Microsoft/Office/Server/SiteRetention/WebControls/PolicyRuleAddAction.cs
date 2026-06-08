using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

public class PolicyRuleAddAction : IPolicyRuleAction
{
	private PolicyRule rule;

	private Guid id;

	public PolicyRuleAddAction(PolicyRule rule, Guid id)
	{
		this.rule = rule;
		this.id = id;
	}

	public void ApplyToPolicyStore(SPPolicyStore policyStore, Guid policyId)
	{
		if (policyStore == null)
		{
			throw new ArgumentNullException("policyStore");
		}
		SPPolicyRule sPPolicyRule = new SPPolicyRule();
		sPPolicyRule.Identity = id;
		sPPolicyRule.Rule = rule;
		sPPolicyRule.Name = rule.Name;
		sPPolicyRule.PolicyDefinitionConfigId = policyId;
		sPPolicyRule.Scenario = PolicyScenario.Retention;
		sPPolicyRule.Workload = Workload.SharePoint;
		sPPolicyRule.Source = PolicySource.Local;
		SPPolicyRule policyRule = sPPolicyRule;
		policyStore.UpdatePolicyRule(policyRule);
	}
}
