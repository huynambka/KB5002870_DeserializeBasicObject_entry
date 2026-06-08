using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E79 RID: 3705
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[Serializable]
	public class DeleteAttachmentResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002F9D RID: 12189
		// (get) Token: 0x06009C3B RID: 39995 RVA: 0x0040B533 File Offset: 0x00409733
		// (set) Token: 0x06009C3C RID: 39996 RVA: 0x0040B53B File Offset: 0x0040973B
		[XmlElement(Order = 0)]
		public RootItemIdType RootItemId
		{
			get
			{
				return this.rootItemIdField;
			}
			set
			{
				this.rootItemIdField = value;
			}
		}

		// Token: 0x04005957 RID: 22871
		private RootItemIdType rootItemIdField;
	}
}
