using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E78 RID: 3704
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ArrayOfRealItemsType
	{
		// Token: 0x17002F9C RID: 12188
		// (get) Token: 0x06009C38 RID: 39992 RVA: 0x0040B51A File Offset: 0x0040971A
		// (set) Token: 0x06009C39 RID: 39993 RVA: 0x0040B522 File Offset: 0x00409722
		[XmlElement("Contact", typeof(ContactItemType), Order = 0)]
		[XmlElement("MeetingMessage", typeof(MeetingMessageType), Order = 0)]
		[XmlElement("Task", typeof(TaskType), Order = 0)]
		[XmlElement("DistributionList", typeof(DistributionListType), Order = 0)]
		[XmlElement("Item", typeof(ItemType), Order = 0)]
		[XmlElement("MeetingCancellation", typeof(MeetingCancellationMessageType), Order = 0)]
		[XmlElement("CalendarItem", typeof(CalendarItemType), Order = 0)]
		[XmlElement("MeetingRequest", typeof(MeetingRequestMessageType), Order = 0)]
		[XmlElement("MeetingResponse", typeof(MeetingResponseMessageType), Order = 0)]
		[XmlElement("Message", typeof(MessageType), Order = 0)]
		[XmlElement("PostItem", typeof(PostItemType), Order = 0)]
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

		// Token: 0x04005956 RID: 22870
		private ItemType[] itemsField;
	}
}
