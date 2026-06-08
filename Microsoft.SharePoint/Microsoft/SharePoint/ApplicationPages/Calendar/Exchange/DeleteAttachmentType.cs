using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EF7 RID: 3831
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class DeleteAttachmentType : BaseRequestType
	{
		// Token: 0x17003066 RID: 12390
		// (get) Token: 0x06009E3D RID: 40509 RVA: 0x0040C613 File Offset: 0x0040A813
		// (set) Token: 0x06009E3E RID: 40510 RVA: 0x0040C61B File Offset: 0x0040A81B
		[XmlArrayItem("AttachmentId", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 0)]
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

		// Token: 0x04005A76 RID: 23158
		private RequestAttachmentIdType[] attachmentIdsField;
	}
}
