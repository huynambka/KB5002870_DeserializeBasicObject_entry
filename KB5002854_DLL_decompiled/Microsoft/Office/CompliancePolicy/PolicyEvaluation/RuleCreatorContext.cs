namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class RuleCreatorContext
{
	public string PolicyOwner { get; set; }

	public RuleCreatorContext()
	{
	}

	public RuleCreatorContext(string policyOwner)
	{
		PolicyOwner = policyOwner;
	}
}
