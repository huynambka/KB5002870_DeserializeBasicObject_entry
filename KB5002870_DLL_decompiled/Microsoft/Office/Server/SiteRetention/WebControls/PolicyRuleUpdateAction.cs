using System;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

public class PolicyRuleUpdateAction : IPolicyRuleAction
{
	private PolicyRule rule;

	private Guid id;

	public PolicyRuleUpdateAction(Guid id, PolicyRule rule)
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
		SPPolicyRule policyRule = policyStore.GetPolicyRule(id);
		policyRule.Rule = rule;
		policyRule.Name = rule.Name;
		policyRule.MarkAsUpdated();
		policyStore.UpdatePolicyRule(policyRule);
	}
}
