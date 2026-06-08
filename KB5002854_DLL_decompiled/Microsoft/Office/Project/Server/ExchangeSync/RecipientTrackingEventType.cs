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
public class RecipientTrackingEventType
{
	private DateTime dateField;

	private EmailAddressType recipientField;

	private MessageTrackingDeliveryStatusType deliveryStatusField;

	private MessageTrackingEventDescriptionType eventDescriptionField;

	private string[] eventDataField;

	private string serverField;

	private string internalIdField;

	private bool bccRecipientField;

	private bool bccRecipientFieldSpecified;

	private bool hiddenRecipientField;

	private bool hiddenRecipientFieldSpecified;

	private string uniquePathIdField;

	public DateTime Date
	{
		get
		{
			return dateField;
		}
		set
		{
			dateField = value;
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

	public MessageTrackingDeliveryStatusType DeliveryStatus
	{
		get
		{
			return deliveryStatusField;
		}
		set
		{
			deliveryStatusField = value;
		}
	}

	public MessageTrackingEventDescriptionType EventDescription
	{
		get
		{
			return eventDescriptionField;
		}
		set
		{
			eventDescriptionField = value;
		}
	}

	[XmlArrayItem("String", IsNullable = false)]
	public string[] EventData
	{
		get
		{
			return eventDataField;
		}
		set
		{
			eventDataField = value;
		}
	}

	public string Server
	{
		get
		{
			return serverField;
		}
		set
		{
			serverField = value;
		}
	}

	[XmlElement(DataType = "nonNegativeInteger")]
	public string InternalId
	{
		get
		{
			return internalIdField;
		}
		set
		{
			internalIdField = value;
		}
	}

	public bool BccRecipient
	{
		get
		{
			return bccRecipientField;
		}
		set
		{
			bccRecipientField = value;
		}
	}

	[XmlIgnore]
	public bool BccRecipientSpecified
	{
		get
		{
			return bccRecipientFieldSpecified;
		}
		set
		{
			bccRecipientFieldSpecified = value;
		}
	}

	public bool HiddenRecipient
	{
		get
		{
			return hiddenRecipientField;
		}
		set
		{
			hiddenRecipientField = value;
		}
	}

	[XmlIgnore]
	public bool HiddenRecipientSpecified
	{
		get
		{
			return hiddenRecipientFieldSpecified;
		}
		set
		{
			hiddenRecipientFieldSpecified = value;
		}
	}

	public string UniquePathId
	{
		get
		{
			return uniquePathIdField;
		}
		set
		{
			uniquePathIdField = value;
		}
	}
}
