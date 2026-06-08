namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public enum LabelActionType : short
{
	None,
	Retention,
	DLP,
	Encrypt,
	ApplyContentMarkingHeader,
	ApplyContentMarkingFooter,
	Watermark,
	AppendLabelToSubject,
	AccessMembership,
	SiteLabel
}
