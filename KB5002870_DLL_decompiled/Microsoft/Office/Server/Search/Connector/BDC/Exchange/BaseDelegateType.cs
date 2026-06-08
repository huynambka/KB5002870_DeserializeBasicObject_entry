using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlInclude(typeof(AddDelegateType))]
[XmlInclude(typeof(GetDelegateType))]
[XmlInclude(typeof(RemoveDelegateType))]
[XmlInclude(typeof(UpdateDelegateType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public abstract class BaseDelegateType : BaseRequestType
{
	private EmailAddressType mailboxField;

	public EmailAddressType Mailbox
	{
		get
		{
			return mailboxField;
		}
		set
		{
			mailboxField = value;
		}
	}
}
