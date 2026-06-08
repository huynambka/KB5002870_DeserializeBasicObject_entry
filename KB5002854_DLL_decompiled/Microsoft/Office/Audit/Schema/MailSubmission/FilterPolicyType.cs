namespace Microsoft.Office.Audit.Schema.MailSubmission;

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
