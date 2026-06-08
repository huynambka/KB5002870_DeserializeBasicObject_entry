using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F11 RID: 3857
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class GetFolderType : BaseRequestType
	{
		// Token: 0x17003096 RID: 12438
		// (get) Token: 0x06009EAF RID: 40623 RVA: 0x0040C9D3 File Offset: 0x0040ABD3
		// (set) Token: 0x06009EB0 RID: 40624 RVA: 0x0040C9DB File Offset: 0x0040ABDB
		[XmlElement(Order = 0)]
		public FolderResponseShapeType FolderShape
		{
			get
			{
				return this.folderShapeField;
			}
			set
			{
				this.folderShapeField = value;
			}
		}

		// Token: 0x17003097 RID: 12439
		// (get) Token: 0x06009EB1 RID: 40625 RVA: 0x0040C9E4 File Offset: 0x0040ABE4
		// (set) Token: 0x06009EB2 RID: 40626 RVA: 0x0040C9EC File Offset: 0x0040ABEC
		[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("FolderId", typeof(FolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 1)]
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

		// Token: 0x04005AC6 RID: 23238
		private FolderResponseShapeType folderShapeField;

		// Token: 0x04005AC7 RID: 23239
		private BaseFolderIdType[] folderIdsField;
	}
}
