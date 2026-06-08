using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.2152")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class ResolutionType
{
	private EmailAddressType mailboxField;

	private ContactItemType contactField;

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

	[XmlElement(Order = 1)]
	public ContactItemType Contact
	{
		get
		{
			return contactField;
		}
		set
		{
			contactField = value;
		}
	}
}
