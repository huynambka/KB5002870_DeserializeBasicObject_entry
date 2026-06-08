namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class RulePackageData
{
	public PolicyRuleData Rule { get; set; }

	public PropertiesPackageData PropertiesData { get; set; }

	public RulePackageData()
	{
		PropertiesData = new PropertiesPackageData();
	}
}
