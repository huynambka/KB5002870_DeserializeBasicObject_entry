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
public class NonEmptyArrayOfAllItemsType
{
	private ItemType[] itemsField;

	[XmlElement("AcceptItem", typeof(AcceptItemType), Order = 0)]
	[XmlElement("CalendarItem", typeof(CalendarItemType), Order = 0)]
	[XmlElement("CancelCalendarItem", typeof(CancelCalendarItemType), Order = 0)]
	[XmlElement("Contact", typeof(ContactItemType), Order = 0)]
	[XmlElement("DeclineItem", typeof(DeclineItemType), Order = 0)]
	[XmlElement("DistributionList", typeof(DistributionListType), Order = 0)]
	[XmlElement("ForwardItem", typeof(ForwardItemType), Order = 0)]
	[XmlElement("Item", typeof(ItemType), Order = 0)]
	[XmlElement("MeetingCancellation", typeof(MeetingCancellationMessageType), Order = 0)]
	[XmlElement("MeetingMessage", typeof(MeetingMessageType), Order = 0)]
	[XmlElement("MeetingRequest", typeof(MeetingRequestMessageType), Order = 0)]
	[XmlElement("MeetingResponse", typeof(MeetingResponseMessageType), Order = 0)]
	[XmlElement("Message", typeof(MessageType), Order = 0)]
	[XmlElement("PostItem", typeof(PostItemType), Order = 0)]
	[XmlElement("PostReplyItem", typeof(PostReplyItemType), Order = 0)]
	[XmlElement("RemoveItem", typeof(RemoveItemType), Order = 0)]
	[XmlElement("ReplyAllToItem", typeof(ReplyAllToItemType), Order = 0)]
	[XmlElement("ReplyToItem", typeof(ReplyToItemType), Order = 0)]
	[XmlElement("SuppressReadReceipt", typeof(SuppressReadReceiptType), Order = 0)]
	[XmlElement("Task", typeof(TaskType), Order = 0)]
	[XmlElement("TentativelyAcceptItem", typeof(TentativelyAcceptItemType), Order = 0)]
	public ItemType[] Items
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
}
