using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DDA RID: 3546
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(WellKnownResponseObjectType))]
	[XmlInclude(typeof(PostReplyItemBaseType))]
	[XmlInclude(typeof(ReferenceItemResponseType))]
	[XmlInclude(typeof(SuppressReadReceiptType))]
	[XmlInclude(typeof(SmartResponseBaseType))]
	[XmlInclude(typeof(SmartResponseType))]
	[XmlInclude(typeof(CancelCalendarItemType))]
	[XmlInclude(typeof(ForwardItemType))]
	[XmlInclude(typeof(ReplyAllToItemType))]
	[XmlInclude(typeof(ReplyToItemType))]
	[XmlInclude(typeof(RemoveItemType))]
	[XmlInclude(typeof(DeclineItemType))]
	[XmlInclude(typeof(TentativelyAcceptItemType))]
	[XmlInclude(typeof(AcceptItemType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlInclude(typeof(PostReplyItemType))]
	[XmlInclude(typeof(ResponseObjectType))]
	[Serializable]
	public abstract class ResponseObjectCoreType : MessageType
	{
		// Token: 0x17002DFF RID: 11775
		// (get) Token: 0x06009881 RID: 39041 RVA: 0x004095C5 File Offset: 0x004077C5
		// (set) Token: 0x06009882 RID: 39042 RVA: 0x004095CD File Offset: 0x004077CD
		[XmlElement(Order = 0)]
		public ItemIdType ReferenceItemId
		{
			get
			{
				return this.referenceItemIdField;
			}
			set
			{
				this.referenceItemIdField = value;
			}
		}

		// Token: 0x0400560F RID: 22031
		private ItemIdType referenceItemIdField;
	}
}
