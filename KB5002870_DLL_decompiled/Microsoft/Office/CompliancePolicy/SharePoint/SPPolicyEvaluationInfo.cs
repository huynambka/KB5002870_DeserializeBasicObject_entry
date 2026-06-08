namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPPolicyEvaluationInfo
{
	public SPDlpAccessScope DlpAccessScope { get; set; }

	public string[] ApplicablePolicies { get; set; }

	public string[] OverriddenRules { get; set; }

	public string[] MatchedRules { get; set; }
}
