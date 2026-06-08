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
public class FindMessageTrackingSearchResultType
{
	private string subjectField;

	private EmailAddressType senderField;

	private EmailAddressType purportedSenderField;

	private EmailAddressType[] recipientsField;

	private DateTime submittedTimeField;

	private string messageTrackingReportIdField;

	private string previousHopServerField;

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

	[XmlArrayItem("Mailbox", IsNullable = false)]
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

	public DateTime SubmittedTime
	{
		get
		{
			return submittedTimeField;
		}
		set
		{
			submittedTimeField = value;
		}
	}

	public string MessageTrackingReportId
	{
		get
		{
			return messageTrackingReportIdField;
		}
		set
		{
			messageTrackingReportIdField = value;
		}
	}

	public string PreviousHopServer
	{
		get
		{
			return previousHopServerField;
		}
		set
		{
			previousHopServerField = value;
		}
	}
}
