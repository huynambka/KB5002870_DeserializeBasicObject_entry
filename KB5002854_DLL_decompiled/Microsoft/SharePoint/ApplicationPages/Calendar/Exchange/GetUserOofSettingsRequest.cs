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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetUserOofSettingsRequest : BaseRequestType
{
	private EmailAddress mailboxField;

	[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", Order = 0)]
	public EmailAddress Mailbox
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
