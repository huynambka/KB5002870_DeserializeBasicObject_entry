namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public enum RuleActionType
{
	NoOp,
	ApplyLabel,
	ApplyTag,
	BlockAccess,
	Encrypt,
	GenerateAlert,
	GenerateIncidentReport,
	Halt,
	Hold,
	Label,
	NotifyUser,
	RetentionExpire,
	RetentionRecycle,
	SelectivelyRetroactive
}
