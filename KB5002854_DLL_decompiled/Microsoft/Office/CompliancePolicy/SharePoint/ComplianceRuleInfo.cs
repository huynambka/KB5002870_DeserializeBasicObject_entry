using System;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class ComplianceRuleInfo
{
	public Guid RuleId { get; set; }

	public SPComplianceTag TagToApply { get; set; }

	public SPComplianceTag Tag { get; set; }

	public string RetentionBasedOnField { get; set; }

	public DateTime RetentionBasedOnDateUtc { get; set; }

	public RetentionActionType ActionType { get; set; }
}
