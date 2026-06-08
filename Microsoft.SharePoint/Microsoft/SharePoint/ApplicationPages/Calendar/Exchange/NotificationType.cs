using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E67 RID: 3687
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class NotificationType
	{
		// Token: 0x17002F59 RID: 12121
		// (get) Token: 0x06009BA2 RID: 39842 RVA: 0x0040B027 File Offset: 0x00409227
		// (set) Token: 0x06009BA3 RID: 39843 RVA: 0x0040B02F File Offset: 0x0040922F
		[XmlElement(Order = 0)]
		public string SubscriptionId
		{
			get
			{
				return this.subscriptionIdField;
			}
			set
			{
				this.subscriptionIdField = value;
			}
		}

		// Token: 0x17002F5A RID: 12122
		// (get) Token: 0x06009BA4 RID: 39844 RVA: 0x0040B038 File Offset: 0x00409238
		// (set) Token: 0x06009BA5 RID: 39845 RVA: 0x0040B040 File Offset: 0x00409240
		[XmlElement(Order = 1)]
		public string PreviousWatermark
		{
			get
			{
				return this.previousWatermarkField;
			}
			set
			{
				this.previousWatermarkField = value;
			}
		}

		// Token: 0x17002F5B RID: 12123
		// (get) Token: 0x06009BA6 RID: 39846 RVA: 0x0040B049 File Offset: 0x00409249
		// (set) Token: 0x06009BA7 RID: 39847 RVA: 0x0040B051 File Offset: 0x00409251
		[XmlElement(Order = 2)]
		public bool MoreEvents
		{
			get
			{
				return this.moreEventsField;
			}
			set
			{
				this.moreEventsField = value;
			}
		}

		// Token: 0x17002F5C RID: 12124
		// (get) Token: 0x06009BA8 RID: 39848 RVA: 0x0040B05A File Offset: 0x0040925A
		// (set) Token: 0x06009BA9 RID: 39849 RVA: 0x0040B062 File Offset: 0x00409262
		[XmlElement("StatusEvent", typeof(BaseNotificationEventType), Order = 3)]
		[XmlElement("ModifiedEvent", typeof(ModifiedEventType), Order = 3)]
		[XmlElement("DeletedEvent", typeof(BaseObjectChangedEventType), Order = 3)]
		[XmlElement("MovedEvent", typeof(MovedCopiedEventType), Order = 3)]
		[XmlElement("CopiedEvent", typeof(MovedCopiedEventType), Order = 3)]
		[XmlElement("CreatedEvent", typeof(BaseObjectChangedEventType), Order = 3)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("NewMailEvent", typeof(BaseObjectChangedEventType), Order = 3)]
		public BaseNotificationEventType[] Items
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

		// Token: 0x17002F5D RID: 12125
		// (get) Token: 0x06009BAA RID: 39850 RVA: 0x0040B06B File Offset: 0x0040926B
		// (set) Token: 0x06009BAB RID: 39851 RVA: 0x0040B073 File Offset: 0x00409273
		[XmlElement("ItemsElementName", Order = 4)]
		[XmlIgnore]
		public ItemsChoiceType[] ItemsElementName
		{
			get
			{
				return this.itemsElementNameField;
			}
			set
			{
				this.itemsElementNameField = value;
			}
		}

		// Token: 0x0400590B RID: 22795
		private string subscriptionIdField;

		// Token: 0x0400590C RID: 22796
		private string previousWatermarkField;

		// Token: 0x0400590D RID: 22797
		private bool moreEventsField;

		// Token: 0x0400590E RID: 22798
		private BaseNotificationEventType[] itemsField;

		// Token: 0x0400590F RID: 22799
		private ItemsChoiceType[] itemsElementNameField;
	}
}
