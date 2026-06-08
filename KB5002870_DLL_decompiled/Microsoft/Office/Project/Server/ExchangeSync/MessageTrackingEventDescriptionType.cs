using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum MessageTrackingEventDescriptionType
{
	Submitted,
	Resolved,
	Expanded,
	Delivered,
	MovedToFolderByInboxRule,
	RulesCc,
	FailedGeneral,
	FailedModeration,
	FailedTransportRules,
	SmtpSend,
	SmtpSendCrossSite,
	SmtpSendCrossForest,
	SmtpReceive,
	Forwarded,
	Pending,
	PendingModeration,
	ApprovedModeration,
	QueueRetry,
	QueueRetryNoRetryTime,
	MessageDefer,
	TransferredToForeignOrg,
	TransferredToPartnerOrg,
	TransferredToLegacyExchangeServer,
	DelayedAfterTransferToPartnerOrg,
	Read,
	NotRead
}
