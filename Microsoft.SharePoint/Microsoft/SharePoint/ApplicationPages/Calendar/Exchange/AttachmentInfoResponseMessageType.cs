using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E7A RID: 3706
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class AttachmentInfoResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002F9E RID: 12190
		// (get) Token: 0x06009C3E RID: 39998 RVA: 0x0040B54C File Offset: 0x0040974C
		// (set) Token: 0x06009C3F RID: 39999 RVA: 0x0040B554 File Offset: 0x00409754
		[XmlArrayItem("ItemAttachment", typeof(ItemAttachmentType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 0)]
		[XmlArrayItem("FileAttachment", typeof(FileAttachmentType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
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

		// Token: 0x04005958 RID: 22872
		private AttachmentType[] attachmentsField;
	}
}
