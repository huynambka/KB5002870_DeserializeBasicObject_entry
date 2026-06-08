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
public class NonEmptyArrayOfAllItemsType
{
	private ItemType[] itemsField;

	[XmlElement("AcceptItem", typeof(AcceptItemType))]
	[XmlElement("AcceptSharingInvitation", typeof(AcceptSharingInvitationType))]
	[XmlElement("CalendarItem", typeof(CalendarItemType))]
	[XmlElement("CancelCalendarItem", typeof(CancelCalendarItemType))]
	[XmlElement("Contact", typeof(ContactItemType))]
	[XmlElement("DeclineItem", typeof(DeclineItemType))]
	[XmlElement("DistributionList", typeof(DistributionListType))]
	[XmlElement("ForwardItem", typeof(ForwardItemType))]
	[XmlElement("Item", typeof(ItemType))]
	[XmlElement("MeetingCancellation", typeof(MeetingCancellationMessageType))]
	[XmlElement("MeetingMessage", typeof(MeetingMessageType))]
	[XmlElement("MeetingRequest", typeof(MeetingRequestMessageType))]
	[XmlElement("MeetingResponse", typeof(MeetingResponseMessageType))]
	[XmlElement("Message", typeof(MessageType))]
	[XmlElement("PostItem", typeof(PostItemType))]
	[XmlElement("PostReplyItem", typeof(PostReplyItemType))]
	[XmlElement("RemoveItem", typeof(RemoveItemType))]
	[XmlElement("ReplyAllToItem", typeof(ReplyAllToItemType))]
	[XmlElement("ReplyToItem", typeof(ReplyToItemType))]
	[XmlElement("SuppressReadReceipt", typeof(SuppressReadReceiptType))]
	[XmlElement("Task", typeof(TaskType))]
	[XmlElement("TentativelyAcceptItem", typeof(TentativelyAcceptItemType))]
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
