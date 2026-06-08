using System;
using Microsoft.Office.CompliancePolicy.SharePoint;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

public interface IPolicyRuleAction
{
	void ApplyToPolicyStore(SPPolicyStore policyStore, Guid policyId);
}
