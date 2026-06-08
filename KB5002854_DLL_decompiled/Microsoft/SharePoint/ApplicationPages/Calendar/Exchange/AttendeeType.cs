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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class AttendeeType
{
	private EmailAddressType mailboxField;

	private ResponseTypeType responseTypeField;

	private bool responseTypeFieldSpecified;

	private DateTime lastResponseTimeField;

	private bool lastResponseTimeFieldSpecified;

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

	[XmlElement(Order = 2)]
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
