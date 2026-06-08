using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DE7 RID: 3559
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class FileAttachmentType : AttachmentType
	{
		// Token: 0x17002E0F RID: 11791
		// (get) Token: 0x060098AB RID: 39083 RVA: 0x00409725 File Offset: 0x00407925
		// (set) Token: 0x060098AC RID: 39084 RVA: 0x0040972D File Offset: 0x0040792D
		[XmlElement(DataType = "base64Binary", Order = 0)]
		public byte[] Content
		{
			get
			{
				return this.contentField;
			}
			set
			{
				this.contentField = value;
			}
		}

		// Token: 0x04005638 RID: 22072
		private byte[] contentField;
	}
}
