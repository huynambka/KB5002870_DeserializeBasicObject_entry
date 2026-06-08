using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DD5 RID: 3541
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(AttachmentIdType))]
	[Serializable]
	public class RequestAttachmentIdType : BaseItemIdType
	{
		// Token: 0x17002DE2 RID: 11746
		// (get) Token: 0x06009842 RID: 38978 RVA: 0x004093B0 File Offset: 0x004075B0
		// (set) Token: 0x06009843 RID: 38979 RVA: 0x004093B8 File Offset: 0x004075B8
		[XmlAttribute]
		public string Id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x040055F2 RID: 22002
		private string idField;
	}
}
