using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F0A RID: 3850
	[XmlInclude(typeof(CopyFolderType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DesignerCategory("code")]
	[XmlInclude(typeof(MoveFolderType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class BaseMoveCopyFolderType : BaseRequestType
	{
		// Token: 0x1700308B RID: 12427
		// (get) Token: 0x06009E93 RID: 40595 RVA: 0x0040C8E8 File Offset: 0x0040AAE8
		// (set) Token: 0x06009E94 RID: 40596 RVA: 0x0040C8F0 File Offset: 0x0040AAF0
		[XmlElement(Order = 0)]
		public TargetFolderIdType ToFolderId
		{
			get
			{
				return this.toFolderIdField;
			}
			set
			{
				this.toFolderIdField = value;
			}
		}

		// Token: 0x1700308C RID: 12428
		// (get) Token: 0x06009E95 RID: 40597 RVA: 0x0040C8F9 File Offset: 0x0040AAF9
		// (set) Token: 0x06009E96 RID: 40598 RVA: 0x0040C901 File Offset: 0x0040AB01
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

		// Token: 0x04005AB7 RID: 23223
		private TargetFolderIdType toFolderIdField;

		// Token: 0x04005AB8 RID: 23224
		private BaseFolderIdType[] folderIdsField;
	}
}
