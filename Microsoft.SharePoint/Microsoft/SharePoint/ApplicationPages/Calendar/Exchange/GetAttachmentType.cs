using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EF6 RID: 3830
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[Serializable]
	public class GetAttachmentType : BaseRequestType
	{
		// Token: 0x17003064 RID: 12388
		// (get) Token: 0x06009E38 RID: 40504 RVA: 0x0040C5E9 File Offset: 0x0040A7E9
		// (set) Token: 0x06009E39 RID: 40505 RVA: 0x0040C5F1 File Offset: 0x0040A7F1
		[XmlElement(Order = 0)]
		public AttachmentResponseShapeType AttachmentShape
		{
			get
			{
				return this.attachmentShapeField;
			}
			set
			{
				this.attachmentShapeField = value;
			}
		}

		// Token: 0x17003065 RID: 12389
		// (get) Token: 0x06009E3A RID: 40506 RVA: 0x0040C5FA File Offset: 0x0040A7FA
		// (set) Token: 0x06009E3B RID: 40507 RVA: 0x0040C602 File Offset: 0x0040A802
		[XmlArrayItem("AttachmentId", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 1)]
		public RequestAttachmentIdType[] AttachmentIds
		{
			get
			{
				return this.attachmentIdsField;
			}
			set
			{
				this.attachmentIdsField = value;
			}
		}

		// Token: 0x04005A74 RID: 23156
		private AttachmentResponseShapeType attachmentShapeField;

		// Token: 0x04005A75 RID: 23157
		private RequestAttachmentIdType[] attachmentIdsField;
	}
}
