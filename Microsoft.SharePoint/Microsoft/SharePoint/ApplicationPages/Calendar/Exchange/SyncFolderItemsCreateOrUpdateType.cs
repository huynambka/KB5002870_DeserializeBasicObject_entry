using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DC6 RID: 3526
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class SyncFolderItemsCreateOrUpdateType
	{
		// Token: 0x17002D62 RID: 11618
		// (get) Token: 0x06009737 RID: 38711 RVA: 0x00408AD8 File Offset: 0x00406CD8
		// (set) Token: 0x06009738 RID: 38712 RVA: 0x00408AE0 File Offset: 0x00406CE0
		[XmlElement("MeetingCancellation", typeof(MeetingCancellationMessageType), Order = 0)]
		[XmlElement("MeetingMessage", typeof(MeetingMessageType), Order = 0)]
		[XmlElement("Task", typeof(TaskType), Order = 0)]
		[XmlElement("Contact", typeof(ContactItemType), Order = 0)]
		[XmlElement("DistributionList", typeof(DistributionListType), Order = 0)]
		[XmlElement("Item", typeof(ItemType), Order = 0)]
		[XmlElement("CalendarItem", typeof(CalendarItemType), Order = 0)]
		[XmlElement("MeetingRequest", typeof(MeetingRequestMessageType), Order = 0)]
		[XmlElement("MeetingResponse", typeof(MeetingResponseMessageType), Order = 0)]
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

		// Token: 0x0400555A RID: 21850
		private ItemType itemField;
	}
}
