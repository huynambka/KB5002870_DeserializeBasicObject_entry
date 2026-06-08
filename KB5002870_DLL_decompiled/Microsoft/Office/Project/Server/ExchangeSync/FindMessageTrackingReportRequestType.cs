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
public class FindMessageTrackingReportRequestType : BaseRequestType
{
	private MessageTrackingScopeType scopeField;

	private string domainField;

	private EmailAddressType senderField;

	private EmailAddressType purportedSenderField;

	private EmailAddressType recipientField;

	private string subjectField;

	private DateTime startDateTimeField;

	private bool startDateTimeFieldSpecified;

	private DateTime endDateTimeField;

	private bool endDateTimeFieldSpecified;

	private string messageIdField;

	private EmailAddressType federatedDeliveryMailboxField;

	private string diagnosticsLevelField;

	public MessageTrackingScopeType Scope
	{
		get
		{
			return scopeField;
		}
		set
		{
			scopeField = value;
		}
	}

	public string Domain
	{
		get
		{
			return domainField;
		}
		set
		{
			domainField = value;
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

	public EmailAddressType Recipient
	{
		get
		{
			return recipientField;
		}
		set
		{
			recipientField = value;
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

	public DateTime StartDateTime
	{
		get
		{
			return startDateTimeField;
		}
		set
		{
			startDateTimeField = value;
		}
	}

	[XmlIgnore]
	public bool StartDateTimeSpecified
	{
		get
		{
			return startDateTimeFieldSpecified;
		}
		set
		{
			startDateTimeFieldSpecified = value;
		}
	}

	public DateTime EndDateTime
	{
		get
		{
			return endDateTimeField;
		}
		set
		{
			endDateTimeField = value;
		}
	}

	[XmlIgnore]
	public bool EndDateTimeSpecified
	{
		get
		{
			return endDateTimeFieldSpecified;
		}
		set
		{
			endDateTimeFieldSpecified = value;
		}
	}

	public string MessageId
	{
		get
		{
			return messageIdField;
		}
		set
		{
			messageIdField = value;
		}
	}

	public EmailAddressType FederatedDeliveryMailbox
	{
		get
		{
			return federatedDeliveryMailboxField;
		}
		set
		{
			federatedDeliveryMailboxField = value;
		}
	}

	public string DiagnosticsLevel
	{
		get
		{
			return diagnosticsLevelField;
		}
		set
		{
			diagnosticsLevelField = value;
		}
	}
}
