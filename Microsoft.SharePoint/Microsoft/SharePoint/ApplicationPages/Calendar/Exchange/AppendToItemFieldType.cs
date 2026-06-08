using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ED1 RID: 3793
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class AppendToItemFieldType : ItemChangeDescriptionType
	{
		// Token: 0x17003025 RID: 12325
		// (get) Token: 0x06009D98 RID: 40344 RVA: 0x0040C0A3 File Offset: 0x0040A2A3
		// (set) Token: 0x06009D99 RID: 40345 RVA: 0x0040C0AB File Offset: 0x0040A2AB
		[XmlElement("Message", typeof(MessageType), Order = 0)]
		[XmlElement("Item", typeof(ItemType), Order = 0)]
		[XmlElement("PostItem", typeof(PostItemType), Order = 0)]
		[XmlElement("Task", typeof(TaskType), Order = 0)]
		[XmlElement("MeetingMessage", typeof(MeetingMessageType), Order = 0)]
		[XmlElement("Contact", typeof(ContactItemType), Order = 0)]
		[XmlElement("MeetingCancellation", typeof(MeetingCancellationMessageType), Order = 0)]
		[XmlElement("CalendarItem", typeof(CalendarItemType), Order = 0)]
		[XmlElement("DistributionList", typeof(DistributionListType), Order = 0)]
		[XmlElement("MeetingResponse", typeof(MeetingResponseMessageType), Order = 0)]
		[XmlElement("MeetingRequest", typeof(MeetingRequestMessageType), Order = 0)]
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

		// Token: 0x04005A29 RID: 23081
		private ItemType item1Field;
	}
}
