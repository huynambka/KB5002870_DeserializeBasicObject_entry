using System;
using Microsoft.Office.CompliancePolicy.SharePoint;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

public class PolicyRuleRemoveAction : IPolicyRuleAction
{
	private Guid id;

	public PolicyRuleRemoveAction(Guid id)
	{
		this.id = id;
	}

	public void ApplyToPolicyStore(SPPolicyStore policyStore, Guid policyId)
	{
		if (policyStore == null)
		{
			throw new ArgumentNullException("policyStore");
		}
		policyStore.DeletePolicyRule(id);
	}
}
