using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class AttendeeType
{
	private EmailAddressType mailboxField;

	private ResponseTypeType responseTypeField;

	private bool responseTypeFieldSpecified;

	private DateTime lastResponseTimeField;

	private bool lastResponseTimeFieldSpecified;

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

	public ResponseTypeType ResponseType
	{
		get
		{
			return responseTypeField;
		}
		set
		{
			responseTypeField = value;
		}
	}

	[XmlIgnore]
	public bool ResponseTypeSpecified
	{
		get
		{
			return responseTypeFieldSpecified;
		}
		set
		{
			responseTypeFieldSpecified = value;
		}
	}

	public DateTime LastResponseTime
	{
		get
		{
			return lastResponseTimeField;
		}
		set
		{
			lastResponseTimeField = value;
		}
	}

	[XmlIgnore]
	public bool LastResponseTimeSpecified
	{
		get
		{
			return lastResponseTimeFieldSpecified;
		}
		set
		{
			lastResponseTimeFieldSpecified = value;
		}
	}
}
