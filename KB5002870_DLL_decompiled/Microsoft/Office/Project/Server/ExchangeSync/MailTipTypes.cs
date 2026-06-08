using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[Flags]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum MailTipTypes
{
	All = 1,
	OutOfOfficeMessage = 2,
	MailboxFullStatus = 4,
	CustomMailTip = 8,
	ExternalMemberCount = 0x10,
	TotalMemberCount = 0x20,
	MaxMessageSize = 0x40,
	DeliveryRestriction = 0x80,
	ModerationStatus = 0x100,
	InvalidRecipient = 0x200
}
