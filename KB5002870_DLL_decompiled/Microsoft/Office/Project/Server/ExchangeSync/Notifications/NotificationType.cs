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
public class NotificationType
{
	private string subscriptionIdField;

	private string previousWatermarkField;

	private bool moreEventsField;

	private BaseNotificationEventType[] itemsField;

	private ItemsChoiceType[] itemsElementNameField;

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
	[XmlElement("CopiedEvent", typeof(MovedCopiedEventType))]
	[XmlElement("CreatedEvent", typeof(BaseObjectChangedEventType))]
	[XmlElement("DeletedEvent", typeof(BaseObjectChangedEventType))]
	[XmlElement("ModifiedEvent", typeof(ModifiedEventType))]
	[XmlElement("MovedEvent", typeof(MovedCopiedEventType))]
	[XmlElement("NewMailEvent", typeof(BaseObjectChangedEventType))]
	[XmlElement("StatusEvent", typeof(BaseNotificationEventType))]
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

	[XmlElement("ItemsElementName")]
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
