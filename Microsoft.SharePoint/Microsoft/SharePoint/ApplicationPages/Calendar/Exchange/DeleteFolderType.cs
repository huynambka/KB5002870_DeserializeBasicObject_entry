using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F0D RID: 3853
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class DeleteFolderType : BaseRequestType
	{
		// Token: 0x1700308D RID: 12429
		// (get) Token: 0x06009E9A RID: 40602 RVA: 0x0040C922 File Offset: 0x0040AB22
		// (set) Token: 0x06009E9B RID: 40603 RVA: 0x0040C92A File Offset: 0x0040AB2A
		[XmlArray(Order = 0)]
		[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("FolderId", typeof(FolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		public BaseFolderIdType[] FolderIds
		{
			get
			{
				return this.folderIdsField;
			}
			set
			{
				this.folderIdsField = value;
			}
		}

		// Token: 0x1700308E RID: 12430
		// (get) Token: 0x06009E9C RID: 40604 RVA: 0x0040C933 File Offset: 0x0040AB33
		// (set) Token: 0x06009E9D RID: 40605 RVA: 0x0040C93B File Offset: 0x0040AB3B
		[XmlAttribute]
		public DisposalType DeleteType
		{
			get
			{
				return this.deleteTypeField;
			}
			set
			{
				this.deleteTypeField = value;
			}
		}

		// Token: 0x04005AB9 RID: 23225
		private BaseFolderIdType[] folderIdsField;

		// Token: 0x04005ABA RID: 23226
		private DisposalType deleteTypeField;
	}
}
