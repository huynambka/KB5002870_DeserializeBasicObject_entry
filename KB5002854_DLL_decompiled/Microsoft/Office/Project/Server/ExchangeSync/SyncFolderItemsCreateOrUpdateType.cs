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
public class SyncFolderItemsCreateOrUpdateType
{
	private ItemType itemField;

	[XmlElement("CalendarItem", typeof(CalendarItemType))]
	[XmlElement("Contact", typeof(ContactItemType))]
	[XmlElement("DistributionList", typeof(DistributionListType))]
	[XmlElement("Item", typeof(ItemType))]
	[XmlElement("MeetingCancellation", typeof(MeetingCancellationMessageType))]
	[XmlElement("MeetingMessage", typeof(MeetingMessageType))]
	[XmlElement("MeetingRequest", typeof(MeetingRequestMessageType))]
	[XmlElement("MeetingResponse", typeof(MeetingResponseMessageType))]
	[XmlElement("Message", typeof(MessageType))]
	[XmlElement("PostItem", typeof(PostItemType))]
	[XmlElement("Task", typeof(TaskType))]
	public ItemType Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}
}
