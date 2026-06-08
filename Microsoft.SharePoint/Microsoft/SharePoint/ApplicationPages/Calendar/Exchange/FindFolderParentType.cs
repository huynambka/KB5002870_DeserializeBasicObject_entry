using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E7F RID: 3711
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class FindFolderParentType
	{
		// Token: 0x17002FA3 RID: 12195
		// (get) Token: 0x06009C4D RID: 40013 RVA: 0x0040B5C9 File Offset: 0x004097C9
		// (set) Token: 0x06009C4E RID: 40014 RVA: 0x0040B5D1 File Offset: 0x004097D1
		[XmlArrayItem("Folder", typeof(FolderType), IsNullable = false)]
		[XmlArrayItem("CalendarFolder", typeof(CalendarFolderType), IsNullable = false)]
		[XmlArrayItem("SearchFolder", typeof(SearchFolderType), IsNullable = false)]
		[XmlArrayItem("ContactsFolder", typeof(ContactsFolderType), IsNullable = false)]
		[XmlArrayItem("TasksFolder", typeof(TasksFolderType), IsNullable = false)]
		[XmlArray(Order = 0)]
		public BaseFolderType[] Folders
		{
			get
			{
				return this.foldersField;
			}
			set
			{
				this.foldersField = value;
			}
		}

		// Token: 0x17002FA4 RID: 12196
		// (get) Token: 0x06009C4F RID: 40015 RVA: 0x0040B5DA File Offset: 0x004097DA
		// (set) Token: 0x06009C50 RID: 40016 RVA: 0x0040B5E2 File Offset: 0x004097E2
		[XmlAttribute]
		public int IndexedPagingOffset
		{
			get
			{
				return this.indexedPagingOffsetField;
			}
			set
			{
				this.indexedPagingOffsetField = value;
			}
		}

		// Token: 0x17002FA5 RID: 12197
		// (get) Token: 0x06009C51 RID: 40017 RVA: 0x0040B5EB File Offset: 0x004097EB
		// (set) Token: 0x06009C52 RID: 40018 RVA: 0x0040B5F3 File Offset: 0x004097F3
		[XmlIgnore]
		public bool IndexedPagingOffsetSpecified
		{
			get
			{
				return this.indexedPagingOffsetFieldSpecified;
			}
			set
			{
				this.indexedPagingOffsetFieldSpecified = value;
			}
		}

		// Token: 0x17002FA6 RID: 12198
		// (get) Token: 0x06009C53 RID: 40019 RVA: 0x0040B5FC File Offset: 0x004097FC
		// (set) Token: 0x06009C54 RID: 40020 RVA: 0x0040B604 File Offset: 0x00409804
		[XmlAttribute]
		public int NumeratorOffset
		{
			get
			{
				return this.numeratorOffsetField;
			}
			set
			{
				this.numeratorOffsetField = value;
			}
		}

		// Token: 0x17002FA7 RID: 12199
		// (get) Token: 0x06009C55 RID: 40021 RVA: 0x0040B60D File Offset: 0x0040980D
		// (set) Token: 0x06009C56 RID: 40022 RVA: 0x0040B615 File Offset: 0x00409815
		[XmlIgnore]
		public bool NumeratorOffsetSpecified
		{
			get
			{
				return this.numeratorOffsetFieldSpecified;
			}
			set
			{
				this.numeratorOffsetFieldSpecified = value;
			}
		}

		// Token: 0x17002FA8 RID: 12200
		// (get) Token: 0x06009C57 RID: 40023 RVA: 0x0040B61E File Offset: 0x0040981E
		// (set) Token: 0x06009C58 RID: 40024 RVA: 0x0040B626 File Offset: 0x00409826
		[XmlAttribute]
		public int AbsoluteDenominator
		{
			get
			{
				return this.absoluteDenominatorField;
			}
			set
			{
				this.absoluteDenominatorField = value;
			}
		}

		// Token: 0x17002FA9 RID: 12201
		// (get) Token: 0x06009C59 RID: 40025 RVA: 0x0040B62F File Offset: 0x0040982F
		// (set) Token: 0x06009C5A RID: 40026 RVA: 0x0040B637 File Offset: 0x00409837
		[XmlIgnore]
		public bool AbsoluteDenominatorSpecified
		{
			get
			{
				return this.absoluteDenominatorFieldSpecified;
			}
			set
			{
				this.absoluteDenominatorFieldSpecified = value;
			}
		}

		// Token: 0x17002FAA RID: 12202
		// (get) Token: 0x06009C5B RID: 40027 RVA: 0x0040B640 File Offset: 0x00409840
		// (set) Token: 0x06009C5C RID: 40028 RVA: 0x0040B648 File Offset: 0x00409848
		[XmlAttribute]
		public bool IncludesLastItemInRange
		{
			get
			{
				return this.includesLastItemInRangeField;
			}
			set
			{
				this.includesLastItemInRangeField = value;
			}
		}

		// Token: 0x17002FAB RID: 12203
		// (get) Token: 0x06009C5D RID: 40029 RVA: 0x0040B651 File Offset: 0x00409851
		// (set) Token: 0x06009C5E RID: 40030 RVA: 0x0040B659 File Offset: 0x00409859
		[XmlIgnore]
		public bool IncludesLastItemInRangeSpecified
		{
			get
			{
				return this.includesLastItemInRangeFieldSpecified;
			}
			set
			{
				this.includesLastItemInRangeFieldSpecified = value;
			}
		}

		// Token: 0x17002FAC RID: 12204
		// (get) Token: 0x06009C5F RID: 40031 RVA: 0x0040B662 File Offset: 0x00409862
		// (set) Token: 0x06009C60 RID: 40032 RVA: 0x0040B66A File Offset: 0x0040986A
		[XmlAttribute]
		public int TotalItemsInView
		{
			get
			{
				return this.totalItemsInViewField;
			}
			set
			{
				this.totalItemsInViewField = value;
			}
		}

		// Token: 0x17002FAD RID: 12205
		// (get) Token: 0x06009C61 RID: 40033 RVA: 0x0040B673 File Offset: 0x00409873
		// (set) Token: 0x06009C62 RID: 40034 RVA: 0x0040B67B File Offset: 0x0040987B
		[XmlIgnore]
		public bool TotalItemsInViewSpecified
		{
			get
			{
				return this.totalItemsInViewFieldSpecified;
			}
			set
			{
				this.totalItemsInViewFieldSpecified = value;
			}
		}

		// Token: 0x0400595D RID: 22877
		private BaseFolderType[] foldersField;

		// Token: 0x0400595E RID: 22878
		private int indexedPagingOffsetField;

		// Token: 0x0400595F RID: 22879
		private bool indexedPagingOffsetFieldSpecified;

		// Token: 0x04005960 RID: 22880
		private int numeratorOffsetField;

		// Token: 0x04005961 RID: 22881
		private bool numeratorOffsetFieldSpecified;

		// Token: 0x04005962 RID: 22882
		private int absoluteDenominatorField;

		// Token: 0x04005963 RID: 22883
		private bool absoluteDenominatorFieldSpecified;

		// Token: 0x04005964 RID: 22884
		private bool includesLastItemInRangeField;

		// Token: 0x04005965 RID: 22885
		private bool includesLastItemInRangeFieldSpecified;

		// Token: 0x04005966 RID: 22886
		private int totalItemsInViewField;

		// Token: 0x04005967 RID: 22887
		private bool totalItemsInViewFieldSpecified;
	}
}
