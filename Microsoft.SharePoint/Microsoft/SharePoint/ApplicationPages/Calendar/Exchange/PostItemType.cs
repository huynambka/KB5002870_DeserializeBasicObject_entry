using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E14 RID: 3604
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class PostItemType : ItemType
	{
		// Token: 0x17002EB0 RID: 11952
		// (get) Token: 0x06009A0F RID: 39439 RVA: 0x0040A2E6 File Offset: 0x004084E6
		// (set) Token: 0x06009A10 RID: 39440 RVA: 0x0040A2EE File Offset: 0x004084EE
		[XmlElement(DataType = "base64Binary", Order = 0)]
		public byte[] ConversationIndex
		{
			get
			{
				return this.conversationIndexField;
			}
			set
			{
				this.conversationIndexField = value;
			}
		}

		// Token: 0x17002EB1 RID: 11953
		// (get) Token: 0x06009A11 RID: 39441 RVA: 0x0040A2F7 File Offset: 0x004084F7
		// (set) Token: 0x06009A12 RID: 39442 RVA: 0x0040A2FF File Offset: 0x004084FF
		[XmlElement(Order = 1)]
		public string ConversationTopic
		{
			get
			{
				return this.conversationTopicField;
			}
			set
			{
				this.conversationTopicField = value;
			}
		}

		// Token: 0x17002EB2 RID: 11954
		// (get) Token: 0x06009A13 RID: 39443 RVA: 0x0040A308 File Offset: 0x00408508
		// (set) Token: 0x06009A14 RID: 39444 RVA: 0x0040A310 File Offset: 0x00408510
		[XmlElement(Order = 2)]
		public SingleRecipientType From
		{
			get
			{
				return this.fromField;
			}
			set
			{
				this.fromField = value;
			}
		}

		// Token: 0x17002EB3 RID: 11955
		// (get) Token: 0x06009A15 RID: 39445 RVA: 0x0040A319 File Offset: 0x00408519
		// (set) Token: 0x06009A16 RID: 39446 RVA: 0x0040A321 File Offset: 0x00408521
		[XmlElement(Order = 3)]
		public string InternetMessageId
		{
			get
			{
				return this.internetMessageIdField;
			}
			set
			{
				this.internetMessageIdField = value;
			}
		}

		// Token: 0x17002EB4 RID: 11956
		// (get) Token: 0x06009A17 RID: 39447 RVA: 0x0040A32A File Offset: 0x0040852A
		// (set) Token: 0x06009A18 RID: 39448 RVA: 0x0040A332 File Offset: 0x00408532
		[XmlElement(Order = 4)]
		public bool IsRead
		{
			get
			{
				return this.isReadField;
			}
			set
			{
				this.isReadField = value;
			}
		}

		// Token: 0x17002EB5 RID: 11957
		// (get) Token: 0x06009A19 RID: 39449 RVA: 0x0040A33B File Offset: 0x0040853B
		// (set) Token: 0x06009A1A RID: 39450 RVA: 0x0040A343 File Offset: 0x00408543
		[XmlIgnore]
		public bool IsReadSpecified
		{
			get
			{
				return this.isReadFieldSpecified;
			}
			set
			{
				this.isReadFieldSpecified = value;
			}
		}

		// Token: 0x17002EB6 RID: 11958
		// (get) Token: 0x06009A1B RID: 39451 RVA: 0x0040A34C File Offset: 0x0040854C
		// (set) Token: 0x06009A1C RID: 39452 RVA: 0x0040A354 File Offset: 0x00408554
		[XmlElement(Order = 5)]
		public DateTime PostedTime
		{
			get
			{
				return this.postedTimeField;
			}
			set
			{
				this.postedTimeField = value;
			}
		}

		// Token: 0x17002EB7 RID: 11959
		// (get) Token: 0x06009A1D RID: 39453 RVA: 0x0040A35D File Offset: 0x0040855D
		// (set) Token: 0x06009A1E RID: 39454 RVA: 0x0040A365 File Offset: 0x00408565
		[XmlIgnore]
		public bool PostedTimeSpecified
		{
			get
			{
				return this.postedTimeFieldSpecified;
			}
			set
			{
				this.postedTimeFieldSpecified = value;
			}
		}

		// Token: 0x17002EB8 RID: 11960
		// (get) Token: 0x06009A1F RID: 39455 RVA: 0x0040A36E File Offset: 0x0040856E
		// (set) Token: 0x06009A20 RID: 39456 RVA: 0x0040A376 File Offset: 0x00408576
		[XmlElement(Order = 6)]
		public string References
		{
			get
			{
				return this.referencesField;
			}
			set
			{
				this.referencesField = value;
			}
		}

		// Token: 0x17002EB9 RID: 11961
		// (get) Token: 0x06009A21 RID: 39457 RVA: 0x0040A37F File Offset: 0x0040857F
		// (set) Token: 0x06009A22 RID: 39458 RVA: 0x0040A387 File Offset: 0x00408587
		[XmlElement(Order = 7)]
		public SingleRecipientType Sender
		{
			get
			{
				return this.senderField;
			}
			set
			{
				this.senderField = value;
			}
		}

		// Token: 0x04005735 RID: 22325
		private byte[] conversationIndexField;

		// Token: 0x04005736 RID: 22326
		private string conversationTopicField;

		// Token: 0x04005737 RID: 22327
		private SingleRecipientType fromField;

		// Token: 0x04005738 RID: 22328
		private string internetMessageIdField;

		// Token: 0x04005739 RID: 22329
		private bool isReadField;

		// Token: 0x0400573A RID: 22330
		private bool isReadFieldSpecified;

		// Token: 0x0400573B RID: 22331
		private DateTime postedTimeField;

		// Token: 0x0400573C RID: 22332
		private bool postedTimeFieldSpecified;

		// Token: 0x0400573D RID: 22333
		private string referencesField;

		// Token: 0x0400573E RID: 22334
		private SingleRecipientType senderField;
	}
}
