using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DD6 RID: 3542
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class AttachmentIdType : RequestAttachmentIdType
	{
		// Token: 0x17002DE3 RID: 11747
		// (get) Token: 0x06009845 RID: 38981 RVA: 0x004093C9 File Offset: 0x004075C9
		// (set) Token: 0x06009846 RID: 38982 RVA: 0x004093D1 File Offset: 0x004075D1
		[XmlAttribute]
		public string RootItemId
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

		// Token: 0x17002DE4 RID: 11748
		// (get) Token: 0x06009847 RID: 38983 RVA: 0x004093DA File Offset: 0x004075DA
		// (set) Token: 0x06009848 RID: 38984 RVA: 0x004093E2 File Offset: 0x004075E2
		[XmlAttribute]
		public string RootItemChangeKey
		{
			get
			{
				return this.rootItemChangeKeyField;
			}
			set
			{
				this.rootItemChangeKeyField = value;
			}
		}

		// Token: 0x040055F3 RID: 22003
		private string rootItemIdField;

		// Token: 0x040055F4 RID: 22004
		private string rootItemChangeKeyField;
	}
}
