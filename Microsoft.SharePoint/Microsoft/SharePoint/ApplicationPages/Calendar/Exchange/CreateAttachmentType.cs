using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EF8 RID: 3832
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CreateAttachmentType : BaseRequestType
	{
		// Token: 0x17003067 RID: 12391
		// (get) Token: 0x06009E40 RID: 40512 RVA: 0x0040C62C File Offset: 0x0040A82C
		// (set) Token: 0x06009E41 RID: 40513 RVA: 0x0040C634 File Offset: 0x0040A834
		[XmlElement(Order = 0)]
		public ItemIdType ParentItemId
		{
			get
			{
				return this.parentItemIdField;
			}
			set
			{
				this.parentItemIdField = value;
			}
		}

		// Token: 0x17003068 RID: 12392
		// (get) Token: 0x06009E42 RID: 40514 RVA: 0x0040C63D File Offset: 0x0040A83D
		// (set) Token: 0x06009E43 RID: 40515 RVA: 0x0040C645 File Offset: 0x0040A845
		[XmlArrayItem("ItemAttachment", typeof(ItemAttachmentType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("FileAttachment", typeof(FileAttachmentType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 1)]
		public AttachmentType[] Attachments
		{
			get
			{
				return this.attachmentsField;
			}
			set
			{
				this.attachmentsField = value;
			}
		}

		// Token: 0x04005A77 RID: 23159
		private ItemIdType parentItemIdField;

		// Token: 0x04005A78 RID: 23160
		private AttachmentType[] attachmentsField;
	}
}
