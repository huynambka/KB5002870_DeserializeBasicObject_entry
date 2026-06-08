using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ED7 RID: 3799
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class SetItemFieldType : ItemChangeDescriptionType
	{
		// Token: 0x17003028 RID: 12328
		// (get) Token: 0x06009DA4 RID: 40356 RVA: 0x0040C106 File Offset: 0x0040A306
		// (set) Token: 0x06009DA5 RID: 40357 RVA: 0x0040C10E File Offset: 0x0040A30E
		[XmlElement("DistributionList", typeof(DistributionListType), Order = 0)]
		[XmlElement("PostItem", typeof(PostItemType), Order = 0)]
		[XmlElement("Message", typeof(MessageType), Order = 0)]
		[XmlElement("Task", typeof(TaskType), Order = 0)]
		[XmlElement("MeetingMessage", typeof(MeetingMessageType), Order = 0)]
		[XmlElement("Contact", typeof(ContactItemType), Order = 0)]
		[XmlElement("CalendarItem", typeof(CalendarItemType), Order = 0)]
		[XmlElement("MeetingCancellation", typeof(MeetingCancellationMessageType), Order = 0)]
		[XmlElement("Item", typeof(ItemType), Order = 0)]
		[XmlElement("MeetingRequest", typeof(MeetingRequestMessageType), Order = 0)]
		[XmlElement("MeetingResponse", typeof(MeetingResponseMessageType), Order = 0)]
		public ItemType Item1
		{
			get
			{
				return this.item1Field;
			}
			set
			{
				this.item1Field = value;
			}
		}

		// Token: 0x04005A2C RID: 23084
		private ItemType item1Field;
	}
}
