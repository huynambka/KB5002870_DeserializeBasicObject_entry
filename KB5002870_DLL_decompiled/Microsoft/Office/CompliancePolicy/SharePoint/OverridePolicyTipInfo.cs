namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class OverridePolicyTipInfo
{
	public string CorrelationId { get; set; }

	public string TenantId { get; set; }

	public string ItemId { get; set; }

	public SPPolicyTipOverrideUserAction UserAction { get; set; }

	public string[] Rules { get; set; }

	public string Justification { get; set; }
}
