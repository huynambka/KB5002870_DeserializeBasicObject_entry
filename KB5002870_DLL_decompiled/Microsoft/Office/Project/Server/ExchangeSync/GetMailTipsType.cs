using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetMailTipsType : BaseRequestType
{
	private EmailAddressType sendingAsField;

	private EmailAddressType[] recipientsField;

	private MailTipTypes mailTipsRequestedField;

	public EmailAddressType SendingAs
	{
		get
		{
			return sendingAsField;
		}
		set
		{
			sendingAsField = value;
		}
	}

	[XmlArrayItem("Mailbox", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public EmailAddressType[] Recipients
	{
		get
		{
			return recipientsField;
		}
		set
		{
			recipientsField = value;
		}
	}

	public MailTipTypes MailTipsRequested
	{
		get
		{
			return mailTipsRequestedField;
		}
		set
		{
			mailTipsRequestedField = value;
		}
	}
}
