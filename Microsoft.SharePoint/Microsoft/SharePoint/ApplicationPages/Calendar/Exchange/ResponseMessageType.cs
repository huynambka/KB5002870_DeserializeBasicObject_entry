using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DAE RID: 3502
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[XmlInclude(typeof(AttachmentInfoResponseMessageType))]
	[XmlInclude(typeof(ItemInfoResponseMessageType))]
	[XmlInclude(typeof(UpdateItemResponseMessageType))]
	[XmlInclude(typeof(FindFolderResponseMessageType))]
	[XmlInclude(typeof(FolderInfoResponseMessageType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlInclude(typeof(DeleteAttachmentResponseMessageType))]
	[XmlInclude(typeof(DelegateUserResponseMessageType))]
	[XmlInclude(typeof(ConvertIdResponseMessageType))]
	[XmlInclude(typeof(BaseDelegateResponseMessageType))]
	[XmlInclude(typeof(UpdateDelegateResponseMessageType))]
	[XmlInclude(typeof(RemoveDelegateResponseMessageType))]
	[XmlInclude(typeof(AddDelegateResponseMessageType))]
	[XmlInclude(typeof(GetDelegateResponseMessageType))]
	[XmlInclude(typeof(SyncFolderItemsResponseMessageType))]
	[DesignerCategory("code")]
	[XmlInclude(typeof(SyncFolderHierarchyResponseMessageType))]
	[XmlInclude(typeof(SendNotificationResponseMessageType))]
	[XmlInclude(typeof(GetEventsResponseMessageType))]
	[XmlInclude(typeof(SubscribeResponseMessageType))]
	[XmlInclude(typeof(ExpandDLResponseMessageType))]
	[XmlInclude(typeof(ResolveNamesResponseMessageType))]
	[XmlInclude(typeof(FindItemResponseMessageType))]
	[Serializable]
	public class ResponseMessageType
	{
		// Token: 0x17002D33 RID: 11571
		// (get) Token: 0x060096C7 RID: 38599 RVA: 0x00408729 File Offset: 0x00406929
		// (set) Token: 0x060096C8 RID: 38600 RVA: 0x00408731 File Offset: 0x00406931
		[XmlElement(Order = 0)]
		public string MessageText
		{
			get
			{
				return this.messageTextField;
			}
			set
			{
				this.messageTextField = value;
			}
		}

		// Token: 0x17002D34 RID: 11572
		// (get) Token: 0x060096C9 RID: 38601 RVA: 0x0040873A File Offset: 0x0040693A
		// (set) Token: 0x060096CA RID: 38602 RVA: 0x00408742 File Offset: 0x00406942
		[XmlElement(Order = 1)]
		public ResponseCodeType ResponseCode
		{
			get
			{
				return this.responseCodeField;
			}
			set
			{
				this.responseCodeField = value;
			}
		}

		// Token: 0x17002D35 RID: 11573
		// (get) Token: 0x060096CB RID: 38603 RVA: 0x0040874B File Offset: 0x0040694B
		// (set) Token: 0x060096CC RID: 38604 RVA: 0x00408753 File Offset: 0x00406953
		[XmlIgnore]
		public bool ResponseCodeSpecified
		{
			get
			{
				return this.responseCodeFieldSpecified;
			}
			set
			{
				this.responseCodeFieldSpecified = value;
			}
		}

		// Token: 0x17002D36 RID: 11574
		// (get) Token: 0x060096CD RID: 38605 RVA: 0x0040875C File Offset: 0x0040695C
		// (set) Token: 0x060096CE RID: 38606 RVA: 0x00408764 File Offset: 0x00406964
		[XmlElement(Order = 2)]
		public int DescriptiveLinkKey
		{
			get
			{
				return this.descriptiveLinkKeyField;
			}
			set
			{
				this.descriptiveLinkKeyField = value;
			}
		}

		// Token: 0x17002D37 RID: 11575
		// (get) Token: 0x060096CF RID: 38607 RVA: 0x0040876D File Offset: 0x0040696D
		// (set) Token: 0x060096D0 RID: 38608 RVA: 0x00408775 File Offset: 0x00406975
		[XmlIgnore]
		public bool DescriptiveLinkKeySpecified
		{
			get
			{
				return this.descriptiveLinkKeyFieldSpecified;
			}
			set
			{
				this.descriptiveLinkKeyFieldSpecified = value;
			}
		}

		// Token: 0x17002D38 RID: 11576
		// (get) Token: 0x060096D1 RID: 38609 RVA: 0x0040877E File Offset: 0x0040697E
		// (set) Token: 0x060096D2 RID: 38610 RVA: 0x00408786 File Offset: 0x00406986
		[XmlElement(Order = 3)]
		public ResponseMessageTypeMessageXml MessageXml
		{
			get
			{
				return this.messageXmlField;
			}
			set
			{
				this.messageXmlField = value;
			}
		}

		// Token: 0x17002D39 RID: 11577
		// (get) Token: 0x060096D3 RID: 38611 RVA: 0x0040878F File Offset: 0x0040698F
		// (set) Token: 0x060096D4 RID: 38612 RVA: 0x00408797 File Offset: 0x00406997
		[XmlAttribute]
		public ResponseClassType ResponseClass
		{
			get
			{
				return this.responseClassField;
			}
			set
			{
				this.responseClassField = value;
			}
		}

		// Token: 0x040053D7 RID: 21463
		private string messageTextField;

		// Token: 0x040053D8 RID: 21464
		private ResponseCodeType responseCodeField;

		// Token: 0x040053D9 RID: 21465
		private bool responseCodeFieldSpecified;

		// Token: 0x040053DA RID: 21466
		private int descriptiveLinkKeyField;

		// Token: 0x040053DB RID: 21467
		private bool descriptiveLinkKeyFieldSpecified;

		// Token: 0x040053DC RID: 21468
		private ResponseMessageTypeMessageXml messageXmlField;

		// Token: 0x040053DD RID: 21469
		private ResponseClassType responseClassField;
	}
}
