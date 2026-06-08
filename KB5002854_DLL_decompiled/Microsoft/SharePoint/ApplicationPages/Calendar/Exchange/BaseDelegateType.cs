using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlInclude(typeof(AddDelegateType))]
[XmlInclude(typeof(GetDelegateType))]
[XmlInclude(typeof(RemoveDelegateType))]
[XmlInclude(typeof(UpdateDelegateType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public abstract class BaseDelegateType : BaseRequestType
{
	private EmailAddressType mailboxField;

	[XmlElement(Order = 0)]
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
