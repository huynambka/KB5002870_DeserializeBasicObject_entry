using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class AppendToItemFieldType : ItemChangeDescriptionType
{
	private ItemType item1Field;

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
	public ItemType Item1
	{
		get
		{
			return item1Field;
		}
		set
		{
			item1Field = value;
		}
	}
}
