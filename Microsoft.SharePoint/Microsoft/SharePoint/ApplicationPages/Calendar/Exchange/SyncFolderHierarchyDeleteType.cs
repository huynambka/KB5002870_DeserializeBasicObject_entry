using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E64 RID: 3684
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class SyncFolderHierarchyDeleteType
	{
		// Token: 0x17002F57 RID: 12119
		// (get) Token: 0x06009B9C RID: 39836 RVA: 0x0040AFF5 File Offset: 0x004091F5
		// (set) Token: 0x06009B9D RID: 39837 RVA: 0x0040AFFD File Offset: 0x004091FD
		[XmlElement(Order = 0)]
		public FolderIdType FolderId
		{
			get
			{
				return this.folderIdField;
			}
			set
			{
				this.folderIdField = value;
			}
		}

		// Token: 0x04005905 RID: 22789
		private FolderIdType folderIdField;
	}
}
