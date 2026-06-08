using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DD8 RID: 3544
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class NonEmptyArrayOfAllItemsType
	{
		// Token: 0x17002DEA RID: 11754
		// (get) Token: 0x06009855 RID: 38997 RVA: 0x00409450 File Offset: 0x00407650
		// (set) Token: 0x06009856 RID: 38998 RVA: 0x00409458 File Offset: 0x00407658
		[XmlElement("Contact", typeof(ContactItemType), Order = 0)]
		[XmlElement("SuppressReadReceipt", typeof(SuppressReadReceiptType), Order = 0)]
		[XmlElement("ReplyToItem", typeof(ReplyToItemType), Order = 0)]
		[XmlElement("PostItem", typeof(PostItemType), Order = 0)]
		[XmlElement("RemoveItem", typeof(RemoveItemType), Order = 0)]
		[XmlElement("TentativelyAcceptItem", typeof(TentativelyAcceptItemType), Order = 0)]
		[XmlElement("Task", typeof(TaskType), Order = 0)]
		[XmlElement("ReplyAllToItem", typeof(ReplyAllToItemType), Order = 0)]
		[XmlElement("Message", typeof(MessageType), Order = 0)]
		[XmlElement("MeetingResponse", typeof(MeetingResponseMessageType), Order = 0)]
		[XmlElement("DistributionList", typeof(DistributionListType), Order = 0)]
		[XmlElement("ForwardItem", typeof(ForwardItemType), Order = 0)]
		[XmlElement("Item", typeof(ItemType), Order = 0)]
		[XmlElement("MeetingCancellation", typeof(MeetingCancellationMessageType), Order = 0)]
		[XmlElement("MeetingMessage", typeof(MeetingMessageType), Order = 0)]
		[XmlElement("MeetingRequest", typeof(MeetingRequestMessageType), Order = 0)]
		[XmlElement("DeclineItem", typeof(DeclineItemType), Order = 0)]
		[XmlElement("AcceptItem", typeof(AcceptItemType), Order = 0)]
		[XmlElement("CalendarItem", typeof(CalendarItemType), Order = 0)]
		[XmlElement("CancelCalendarItem", typeof(CancelCalendarItemType), Order = 0)]
		[XmlElement("PostReplyItem", typeof(PostReplyItemType), Order = 0)]
		public ItemType[] Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x040055FA RID: 22010
		private ItemType[] itemsField;
	}
}
