using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EF9 RID: 3833
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[Serializable]
	public class FindItemType : BaseRequestType
	{
		// Token: 0x17003069 RID: 12393
		// (get) Token: 0x06009E45 RID: 40517 RVA: 0x0040C656 File Offset: 0x0040A856
		// (set) Token: 0x06009E46 RID: 40518 RVA: 0x0040C65E File Offset: 0x0040A85E
		[XmlElement(Order = 0)]
		public ItemResponseShapeType ItemShape
		{
			get
			{
				return this.itemShapeField;
			}
			set
			{
				this.itemShapeField = value;
			}
		}

		// Token: 0x1700306A RID: 12394
		// (get) Token: 0x06009E47 RID: 40519 RVA: 0x0040C667 File Offset: 0x0040A867
		// (set) Token: 0x06009E48 RID: 40520 RVA: 0x0040C66F File Offset: 0x0040A86F
		[XmlElement("FractionalPageItemView", typeof(FractionalPageViewType), Order = 1)]
		[XmlElement("IndexedPageItemView", typeof(IndexedPageViewType), Order = 1)]
		[XmlElement("CalendarView", typeof(CalendarViewType), Order = 1)]
		[XmlElement("ContactsView", typeof(ContactsViewType), Order = 1)]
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

		// Token: 0x1700306B RID: 12395
		// (get) Token: 0x06009E49 RID: 40521 RVA: 0x0040C678 File Offset: 0x0040A878
		// (set) Token: 0x06009E4A RID: 40522 RVA: 0x0040C680 File Offset: 0x0040A880
		[XmlElement("GroupBy", typeof(GroupByType), Order = 2)]
		[XmlElement("DistinguishedGroupBy", typeof(DistinguishedGroupByType), Order = 2)]
		public BaseGroupByType Item1
		{
			get
			{
				return this.item1Field;
			}
			set
			{
				this.item1Field = value;
			}
		}

		// Token: 0x1700306C RID: 12396
		// (get) Token: 0x06009E4B RID: 40523 RVA: 0x0040C689 File Offset: 0x0040A889
		// (set) Token: 0x06009E4C RID: 40524 RVA: 0x0040C691 File Offset: 0x0040A891
		[XmlElement(Order = 3)]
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

		// Token: 0x1700306D RID: 12397
		// (get) Token: 0x06009E4D RID: 40525 RVA: 0x0040C69A File Offset: 0x0040A89A
		// (set) Token: 0x06009E4E RID: 40526 RVA: 0x0040C6A2 File Offset: 0x0040A8A2
		[XmlArray(Order = 4)]
		[XmlArrayItem("FieldOrder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		public FieldOrderType[] SortOrder
		{
			get
			{
				return this.sortOrderField;
			}
			set
			{
				this.sortOrderField = value;
			}
		}

		// Token: 0x1700306E RID: 12398
		// (get) Token: 0x06009E4F RID: 40527 RVA: 0x0040C6AB File Offset: 0x0040A8AB
		// (set) Token: 0x06009E50 RID: 40528 RVA: 0x0040C6B3 File Offset: 0x0040A8B3
		[XmlArrayItem("FolderId", typeof(FolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 5)]
		[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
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

		// Token: 0x1700306F RID: 12399
		// (get) Token: 0x06009E51 RID: 40529 RVA: 0x0040C6BC File Offset: 0x0040A8BC
		// (set) Token: 0x06009E52 RID: 40530 RVA: 0x0040C6C4 File Offset: 0x0040A8C4
		[XmlAttribute]
		public ItemQueryTraversalType Traversal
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

		// Token: 0x04005A79 RID: 23161
		private ItemResponseShapeType itemShapeField;

		// Token: 0x04005A7A RID: 23162
		private BasePagingType itemField;

		// Token: 0x04005A7B RID: 23163
		private BaseGroupByType item1Field;

		// Token: 0x04005A7C RID: 23164
		private RestrictionType restrictionField;

		// Token: 0x04005A7D RID: 23165
		private FieldOrderType[] sortOrderField;

		// Token: 0x04005A7E RID: 23166
		private BaseFolderIdType[] parentFolderIdsField;

		// Token: 0x04005A7F RID: 23167
		private ItemQueryTraversalType traversalField;
	}
}
