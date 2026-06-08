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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class MessageTrackingReportType
{
	private EmailAddressType senderField;

	private EmailAddressType purportedSenderField;

	private string subjectField;

	private DateTime submitTimeField;

	private bool submitTimeFieldSpecified;

	private EmailAddressType[] originalRecipientsField;

	private RecipientTrackingEventType[] recipientTrackingEventsField;

	public EmailAddressType Sender
	{
		get
		{
			return senderField;
		}
		set
		{
			senderField = value;
		}
	}

	public EmailAddressType PurportedSender
	{
		get
		{
			return purportedSenderField;
		}
		set
		{
			purportedSenderField = value;
		}
	}

	public string Subject
	{
		get
		{
			return subjectField;
		}
		set
		{
			subjectField = value;
		}
	}

	public DateTime SubmitTime
	{
		get
		{
			return submitTimeField;
		}
		set
		{
			submitTimeField = value;
		}
	}

	[XmlIgnore]
	public bool SubmitTimeSpecified
	{
		get
		{
			return submitTimeFieldSpecified;
		}
		set
		{
			submitTimeFieldSpecified = value;
		}
	}

	[XmlArrayItem("Address", IsNullable = false)]
	public EmailAddressType[] OriginalRecipients
	{
		get
		{
			return originalRecipientsField;
		}
		set
		{
			originalRecipientsField = value;
		}
	}

	[XmlArrayItem("RecipientTrackingEvent", IsNullable = false)]
	public RecipientTrackingEventType[] RecipientTrackingEvents
	{
		get
		{
			return recipientTrackingEventsField;
		}
		set
		{
			recipientTrackingEventsField = value;
		}
	}
}
