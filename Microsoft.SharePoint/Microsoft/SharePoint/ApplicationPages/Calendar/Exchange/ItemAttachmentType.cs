using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DE8 RID: 3560
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class ItemAttachmentType : AttachmentType
	{
		// Token: 0x17002E10 RID: 11792
		// (get) Token: 0x060098AE RID: 39086 RVA: 0x0040973E File Offset: 0x0040793E
		// (set) Token: 0x060098AF RID: 39087 RVA: 0x00409746 File Offset: 0x00407946
		[XmlElement("Task", typeof(TaskType), Order = 0)]
		[XmlElement("Contact", typeof(ContactItemType), Order = 0)]
		[XmlElement("Item", typeof(ItemType), Order = 0)]
		[XmlElement("MeetingResponse", typeof(MeetingResponseMessageType), Order = 0)]
		[XmlElement("CalendarItem", typeof(CalendarItemType), Order = 0)]
		[XmlElement("MeetingMessage", typeof(MeetingMessageType), Order = 0)]
		[XmlElement("MeetingRequest", typeof(MeetingRequestMessageType), Order = 0)]
		[XmlElement("MeetingCancellation", typeof(MeetingCancellationMessageType), Order = 0)]
		[XmlElement("Message", typeof(MessageType), Order = 0)]
		[XmlElement("PostItem", typeof(PostItemType), Order = 0)]
		public ItemType Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x04005639 RID: 22073
		private ItemType itemField;
	}
}
