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
public class NotificationType
{
	private string subscriptionIdField;

	private string previousWatermarkField;

	private bool moreEventsField;

	private BaseNotificationEventType[] itemsField;

	private ItemsChoiceType[] itemsElementNameField;

	[XmlElement(Order = 0)]
	public string SubscriptionId
	{
		get
		{
			return subscriptionIdField;
		}
		set
		{
			subscriptionIdField = value;
		}
	}

	[XmlElement(Order = 1)]
	public string PreviousWatermark
	{
		get
		{
			return previousWatermarkField;
		}
		set
		{
			previousWatermarkField = value;
		}
	}

	[XmlElement(Order = 2)]
	public bool MoreEvents
	{
		get
		{
			return moreEventsField;
		}
		set
		{
			moreEventsField = value;
		}
	}

	[XmlChoiceIdentifier("ItemsElementName")]
	[XmlElement("CopiedEvent", typeof(MovedCopiedEventType), Order = 3)]
	[XmlElement("CreatedEvent", typeof(BaseObjectChangedEventType), Order = 3)]
	[XmlElement("DeletedEvent", typeof(BaseObjectChangedEventType), Order = 3)]
	[XmlElement("ModifiedEvent", typeof(ModifiedEventType), Order = 3)]
	[XmlElement("MovedEvent", typeof(MovedCopiedEventType), Order = 3)]
	[XmlElement("NewMailEvent", typeof(BaseObjectChangedEventType), Order = 3)]
	[XmlElement("StatusEvent", typeof(BaseNotificationEventType), Order = 3)]
	public BaseNotificationEventType[] Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
		}
	}

	[XmlElement("ItemsElementName", Order = 4)]
	[XmlIgnore]
	public ItemsChoiceType[] ItemsElementName
	{
		get
		{
			return itemsElementNameField;
		}
		set
		{
			itemsElementNameField = value;
		}
	}
}
