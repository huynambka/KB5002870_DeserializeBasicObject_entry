namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public enum RuleMode
{
	Audit = 1,
	AuditAndNotify,
	Enforce,
	PendingDeletion,
	Test
}
