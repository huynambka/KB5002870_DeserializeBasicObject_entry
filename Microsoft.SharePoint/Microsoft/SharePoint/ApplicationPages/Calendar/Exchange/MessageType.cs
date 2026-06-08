using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DD9 RID: 3545
	[XmlInclude(typeof(WellKnownResponseObjectType))]
	[XmlInclude(typeof(SmartResponseBaseType))]
	[XmlInclude(typeof(MeetingMessageType))]
	[XmlInclude(typeof(MeetingCancellationMessageType))]
	[XmlInclude(typeof(MeetingResponseMessageType))]
	[XmlInclude(typeof(MeetingRequestMessageType))]
	[XmlInclude(typeof(ResponseObjectCoreType))]
	[XmlInclude(typeof(ResponseObjectType))]
	[XmlInclude(typeof(PostReplyItemBaseType))]
	[XmlInclude(typeof(PostReplyItemType))]
	[XmlInclude(typeof(RemoveItemType))]
	[XmlInclude(typeof(ReferenceItemResponseType))]
	[XmlInclude(typeof(SuppressReadReceiptType))]
	[XmlInclude(typeof(DeclineItemType))]
	[XmlInclude(typeof(SmartResponseType))]
	[XmlInclude(typeof(CancelCalendarItemType))]
	[XmlInclude(typeof(ForwardItemType))]
	[XmlInclude(typeof(ReplyAllToItemType))]
	[XmlInclude(typeof(ReplyToItemType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(TentativelyAcceptItemType))]
	[XmlInclude(typeof(AcceptItemType))]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class MessageType : ItemType
	{
		// Token: 0x17002DEB RID: 11755
		// (get) Token: 0x06009858 RID: 39000 RVA: 0x00409469 File Offset: 0x00407669
		// (set) Token: 0x06009859 RID: 39001 RVA: 0x00409471 File Offset: 0x00407671
		[XmlElement(Order = 0)]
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

		// Token: 0x17002DEC RID: 11756
		// (get) Token: 0x0600985A RID: 39002 RVA: 0x0040947A File Offset: 0x0040767A
		// (set) Token: 0x0600985B RID: 39003 RVA: 0x00409482 File Offset: 0x00407682
		[XmlArray(Order = 1)]
		[XmlArrayItem("Mailbox", IsNullable = false)]
		public EmailAddressType[] ToRecipients
		{
			get
			{
				return this.toRecipientsField;
			}
			set
			{
				this.toRecipientsField = value;
			}
		}

		// Token: 0x17002DED RID: 11757
		// (get) Token: 0x0600985C RID: 39004 RVA: 0x0040948B File Offset: 0x0040768B
		// (set) Token: 0x0600985D RID: 39005 RVA: 0x00409493 File Offset: 0x00407693
		[XmlArrayItem("Mailbox", IsNullable = false)]
		[XmlArray(Order = 2)]
		public EmailAddressType[] CcRecipients
		{
			get
			{
				return this.ccRecipientsField;
			}
			set
			{
				this.ccRecipientsField = value;
			}
		}

		// Token: 0x17002DEE RID: 11758
		// (get) Token: 0x0600985E RID: 39006 RVA: 0x0040949C File Offset: 0x0040769C
		// (set) Token: 0x0600985F RID: 39007 RVA: 0x004094A4 File Offset: 0x004076A4
		[XmlArrayItem("Mailbox", IsNullable = false)]
		[XmlArray(Order = 3)]
		public EmailAddressType[] BccRecipients
		{
			get
			{
				return this.bccRecipientsField;
			}
			set
			{
				this.bccRecipientsField = value;
			}
		}

		// Token: 0x17002DEF RID: 11759
		// (get) Token: 0x06009860 RID: 39008 RVA: 0x004094AD File Offset: 0x004076AD
		// (set) Token: 0x06009861 RID: 39009 RVA: 0x004094B5 File Offset: 0x004076B5
		[XmlElement(Order = 4)]
		public bool IsReadReceiptRequested
		{
			get
			{
				return this.isReadReceiptRequestedField;
			}
			set
			{
				this.isReadReceiptRequestedField = value;
			}
		}

		// Token: 0x17002DF0 RID: 11760
		// (get) Token: 0x06009862 RID: 39010 RVA: 0x004094BE File Offset: 0x004076BE
		// (set) Token: 0x06009863 RID: 39011 RVA: 0x004094C6 File Offset: 0x004076C6
		[XmlIgnore]
		public bool IsReadReceiptRequestedSpecified
		{
			get
			{
				return this.isReadReceiptRequestedFieldSpecified;
			}
			set
			{
				this.isReadReceiptRequestedFieldSpecified = value;
			}
		}

		// Token: 0x17002DF1 RID: 11761
		// (get) Token: 0x06009864 RID: 39012 RVA: 0x004094CF File Offset: 0x004076CF
		// (set) Token: 0x06009865 RID: 39013 RVA: 0x004094D7 File Offset: 0x004076D7
		[XmlElement(Order = 5)]
		public bool IsDeliveryReceiptRequested
		{
			get
			{
				return this.isDeliveryReceiptRequestedField;
			}
			set
			{
				this.isDeliveryReceiptRequestedField = value;
			}
		}

		// Token: 0x17002DF2 RID: 11762
		// (get) Token: 0x06009866 RID: 39014 RVA: 0x004094E0 File Offset: 0x004076E0
		// (set) Token: 0x06009867 RID: 39015 RVA: 0x004094E8 File Offset: 0x004076E8
		[XmlIgnore]
		public bool IsDeliveryReceiptRequestedSpecified
		{
			get
			{
				return this.isDeliveryReceiptRequestedFieldSpecified;
			}
			set
			{
				this.isDeliveryReceiptRequestedFieldSpecified = value;
			}
		}

		// Token: 0x17002DF3 RID: 11763
		// (get) Token: 0x06009868 RID: 39016 RVA: 0x004094F1 File Offset: 0x004076F1
		// (set) Token: 0x06009869 RID: 39017 RVA: 0x004094F9 File Offset: 0x004076F9
		[XmlElement(DataType = "base64Binary", Order = 6)]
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

		// Token: 0x17002DF4 RID: 11764
		// (get) Token: 0x0600986A RID: 39018 RVA: 0x00409502 File Offset: 0x00407702
		// (set) Token: 0x0600986B RID: 39019 RVA: 0x0040950A File Offset: 0x0040770A
		[XmlElement(Order = 7)]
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

		// Token: 0x17002DF5 RID: 11765
		// (get) Token: 0x0600986C RID: 39020 RVA: 0x00409513 File Offset: 0x00407713
		// (set) Token: 0x0600986D RID: 39021 RVA: 0x0040951B File Offset: 0x0040771B
		[XmlElement(Order = 8)]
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

		// Token: 0x17002DF6 RID: 11766
		// (get) Token: 0x0600986E RID: 39022 RVA: 0x00409524 File Offset: 0x00407724
		// (set) Token: 0x0600986F RID: 39023 RVA: 0x0040952C File Offset: 0x0040772C
		[XmlElement(Order = 9)]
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

		// Token: 0x17002DF7 RID: 11767
		// (get) Token: 0x06009870 RID: 39024 RVA: 0x00409535 File Offset: 0x00407735
		// (set) Token: 0x06009871 RID: 39025 RVA: 0x0040953D File Offset: 0x0040773D
		[XmlElement(Order = 10)]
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

		// Token: 0x17002DF8 RID: 11768
		// (get) Token: 0x06009872 RID: 39026 RVA: 0x00409546 File Offset: 0x00407746
		// (set) Token: 0x06009873 RID: 39027 RVA: 0x0040954E File Offset: 0x0040774E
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

		// Token: 0x17002DF9 RID: 11769
		// (get) Token: 0x06009874 RID: 39028 RVA: 0x00409557 File Offset: 0x00407757
		// (set) Token: 0x06009875 RID: 39029 RVA: 0x0040955F File Offset: 0x0040775F
		[XmlElement(Order = 11)]
		public bool IsResponseRequested
		{
			get
			{
				return this.isResponseRequestedField;
			}
			set
			{
				this.isResponseRequestedField = value;
			}
		}

		// Token: 0x17002DFA RID: 11770
		// (get) Token: 0x06009876 RID: 39030 RVA: 0x00409568 File Offset: 0x00407768
		// (set) Token: 0x06009877 RID: 39031 RVA: 0x00409570 File Offset: 0x00407770
		[XmlIgnore]
		public bool IsResponseRequestedSpecified
		{
			get
			{
				return this.isResponseRequestedFieldSpecified;
			}
			set
			{
				this.isResponseRequestedFieldSpecified = value;
			}
		}

		// Token: 0x17002DFB RID: 11771
		// (get) Token: 0x06009878 RID: 39032 RVA: 0x00409579 File Offset: 0x00407779
		// (set) Token: 0x06009879 RID: 39033 RVA: 0x00409581 File Offset: 0x00407781
		[XmlElement(Order = 12)]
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

		// Token: 0x17002DFC RID: 11772
		// (get) Token: 0x0600987A RID: 39034 RVA: 0x0040958A File Offset: 0x0040778A
		// (set) Token: 0x0600987B RID: 39035 RVA: 0x00409592 File Offset: 0x00407792
		[XmlArrayItem("Mailbox", IsNullable = false)]
		[XmlArray(Order = 13)]
		public EmailAddressType[] ReplyTo
		{
			get
			{
				return this.replyToField;
			}
			set
			{
				this.replyToField = value;
			}
		}

		// Token: 0x17002DFD RID: 11773
		// (get) Token: 0x0600987C RID: 39036 RVA: 0x0040959B File Offset: 0x0040779B
		// (set) Token: 0x0600987D RID: 39037 RVA: 0x004095A3 File Offset: 0x004077A3
		[XmlElement(Order = 14)]
		public SingleRecipientType ReceivedBy
		{
			get
			{
				return this.receivedByField;
			}
			set
			{
				this.receivedByField = value;
			}
		}

		// Token: 0x17002DFE RID: 11774
		// (get) Token: 0x0600987E RID: 39038 RVA: 0x004095AC File Offset: 0x004077AC
		// (set) Token: 0x0600987F RID: 39039 RVA: 0x004095B4 File Offset: 0x004077B4
		[XmlElement(Order = 15)]
		public SingleRecipientType ReceivedRepresenting
		{
			get
			{
				return this.receivedRepresentingField;
			}
			set
			{
				this.receivedRepresentingField = value;
			}
		}

		// Token: 0x040055FB RID: 22011
		private SingleRecipientType senderField;

		// Token: 0x040055FC RID: 22012
		private EmailAddressType[] toRecipientsField;

		// Token: 0x040055FD RID: 22013
		private EmailAddressType[] ccRecipientsField;

		// Token: 0x040055FE RID: 22014
		private EmailAddressType[] bccRecipientsField;

		// Token: 0x040055FF RID: 22015
		private bool isReadReceiptRequestedField;

		// Token: 0x04005600 RID: 22016
		private bool isReadReceiptRequestedFieldSpecified;

		// Token: 0x04005601 RID: 22017
		private bool isDeliveryReceiptRequestedField;

		// Token: 0x04005602 RID: 22018
		private bool isDeliveryReceiptRequestedFieldSpecified;

		// Token: 0x04005603 RID: 22019
		private byte[] conversationIndexField;

		// Token: 0x04005604 RID: 22020
		private string conversationTopicField;

		// Token: 0x04005605 RID: 22021
		private SingleRecipientType fromField;

		// Token: 0x04005606 RID: 22022
		private string internetMessageIdField;

		// Token: 0x04005607 RID: 22023
		private bool isReadField;

		// Token: 0x04005608 RID: 22024
		private bool isReadFieldSpecified;

		// Token: 0x04005609 RID: 22025
		private bool isResponseRequestedField;

		// Token: 0x0400560A RID: 22026
		private bool isResponseRequestedFieldSpecified;

		// Token: 0x0400560B RID: 22027
		private string referencesField;

		// Token: 0x0400560C RID: 22028
		private EmailAddressType[] replyToField;

		// Token: 0x0400560D RID: 22029
		private SingleRecipientType receivedByField;

		// Token: 0x0400560E RID: 22030
		private SingleRecipientType receivedRepresentingField;
	}
}
