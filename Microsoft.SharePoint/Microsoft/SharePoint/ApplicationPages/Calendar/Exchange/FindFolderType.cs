using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F0E RID: 3854
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class FindFolderType : BaseRequestType
	{
		// Token: 0x1700308F RID: 12431
		// (get) Token: 0x06009E9F RID: 40607 RVA: 0x0040C94C File Offset: 0x0040AB4C
		// (set) Token: 0x06009EA0 RID: 40608 RVA: 0x0040C954 File Offset: 0x0040AB54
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

		// Token: 0x17003090 RID: 12432
		// (get) Token: 0x06009EA1 RID: 40609 RVA: 0x0040C95D File Offset: 0x0040AB5D
		// (set) Token: 0x06009EA2 RID: 40610 RVA: 0x0040C965 File Offset: 0x0040AB65
		[XmlElement("IndexedPageFolderView", typeof(IndexedPageViewType), Order = 1)]
		[XmlElement("FractionalPageFolderView", typeof(FractionalPageViewType), Order = 1)]
		public BasePagingType Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x17003091 RID: 12433
		// (get) Token: 0x06009EA3 RID: 40611 RVA: 0x0040C96E File Offset: 0x0040AB6E
		// (set) Token: 0x06009EA4 RID: 40612 RVA: 0x0040C976 File Offset: 0x0040AB76
		[XmlElement(Order = 2)]
		public RestrictionType Restriction
		{
			get
			{
				return this.restrictionField;
			}
			set
			{
				this.restrictionField = value;
			}
		}

		// Token: 0x17003092 RID: 12434
		// (get) Token: 0x06009EA5 RID: 40613 RVA: 0x0040C97F File Offset: 0x0040AB7F
		// (set) Token: 0x06009EA6 RID: 40614 RVA: 0x0040C987 File Offset: 0x0040AB87
		[XmlArrayItem("FolderId", typeof(FolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 3)]
		public BaseFolderIdType[] ParentFolderIds
		{
			get
			{
				return this.parentFolderIdsField;
			}
			set
			{
				this.parentFolderIdsField = value;
			}
		}

		// Token: 0x17003093 RID: 12435
		// (get) Token: 0x06009EA7 RID: 40615 RVA: 0x0040C990 File Offset: 0x0040AB90
		// (set) Token: 0x06009EA8 RID: 40616 RVA: 0x0040C998 File Offset: 0x0040AB98
		[XmlAttribute]
		public FolderQueryTraversalType Traversal
		{
			get
			{
				return this.traversalField;
			}
			set
			{
				this.traversalField = value;
			}
		}

		// Token: 0x04005ABB RID: 23227
		private FolderResponseShapeType folderShapeField;

		// Token: 0x04005ABC RID: 23228
		private BasePagingType itemField;

		// Token: 0x04005ABD RID: 23229
		private RestrictionType restrictionField;

		// Token: 0x04005ABE RID: 23230
		private BaseFolderIdType[] parentFolderIdsField;

		// Token: 0x04005ABF RID: 23231
		private FolderQueryTraversalType traversalField;
	}
}
