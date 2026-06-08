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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class SetUserOofSettingsRequest : BaseRequestType
{
	private EmailAddress mailboxField;

	private UserOofSettings userOofSettingsField;

	[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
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

	[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public UserOofSettings UserOofSettings
	{
		get
		{
			return userOofSettingsField;
		}
		set
		{
			userOofSettingsField = value;
		}
	}
}
