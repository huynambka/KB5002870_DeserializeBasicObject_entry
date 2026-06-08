namespace Microsoft.Office.Audit.Schema.SLAPI.MailSubmission;

public enum FilterPolicyType
{
	None,
	MailFlowRule,
	SafeSender,
	BlockedSender,
	AdvancedSpamFilteringOption,
	SenderDomainAllowList,
	SenderDomainBlockList
}
