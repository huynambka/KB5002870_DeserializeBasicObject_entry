using System;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal class SPRuleCreator : RuleCreator
{
	public SPRuleCreator(IWorkloadExtensibility workloadExtensibility)
		: base(workloadExtensibility)
	{
	}

	protected override void OnError(RuleCreatorContext context, Exception exception)
	{
	}
}
