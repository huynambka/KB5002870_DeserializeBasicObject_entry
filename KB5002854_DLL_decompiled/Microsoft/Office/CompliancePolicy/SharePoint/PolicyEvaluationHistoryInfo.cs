namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class PolicyEvaluationHistoryInfo
{
	public string CorrelationId { get; set; }

	public string TenantId { get; set; }

	public string ItemId { get; set; }

	public SPPolicyScenario PolicyScenario { get; set; }

	public SPPolicyEvaluationInfoEnums PolicyEvaluationInfoEnum { get; set; }
}
