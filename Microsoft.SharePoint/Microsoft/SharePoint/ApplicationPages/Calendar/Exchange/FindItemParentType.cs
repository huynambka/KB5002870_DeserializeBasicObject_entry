using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E75 RID: 3701
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class FindItemParentType
	{
		// Token: 0x17002F8E RID: 12174
		// (get) Token: 0x06009C19 RID: 39961 RVA: 0x0040B414 File Offset: 0x00409614
		// (set) Token: 0x06009C1A RID: 39962 RVA: 0x0040B41C File Offset: 0x0040961C
		[XmlElement("Groups", typeof(ArrayOfGroupedItemsType), Order = 0)]
		[XmlElement("Items", typeof(ArrayOfRealItemsType), Order = 0)]
		public object Item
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

		// Token: 0x17002F8F RID: 12175
		// (get) Token: 0x06009C1B RID: 39963 RVA: 0x0040B425 File Offset: 0x00409625
		// (set) Token: 0x06009C1C RID: 39964 RVA: 0x0040B42D File Offset: 0x0040962D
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

		// Token: 0x17002F90 RID: 12176
		// (get) Token: 0x06009C1D RID: 39965 RVA: 0x0040B436 File Offset: 0x00409636
		// (set) Token: 0x06009C1E RID: 39966 RVA: 0x0040B43E File Offset: 0x0040963E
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

		// Token: 0x17002F91 RID: 12177
		// (get) Token: 0x06009C1F RID: 39967 RVA: 0x0040B447 File Offset: 0x00409647
		// (set) Token: 0x06009C20 RID: 39968 RVA: 0x0040B44F File Offset: 0x0040964F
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

		// Token: 0x17002F92 RID: 12178
		// (get) Token: 0x06009C21 RID: 39969 RVA: 0x0040B458 File Offset: 0x00409658
		// (set) Token: 0x06009C22 RID: 39970 RVA: 0x0040B460 File Offset: 0x00409660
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

		// Token: 0x17002F93 RID: 12179
		// (get) Token: 0x06009C23 RID: 39971 RVA: 0x0040B469 File Offset: 0x00409669
		// (set) Token: 0x06009C24 RID: 39972 RVA: 0x0040B471 File Offset: 0x00409671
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

		// Token: 0x17002F94 RID: 12180
		// (get) Token: 0x06009C25 RID: 39973 RVA: 0x0040B47A File Offset: 0x0040967A
		// (set) Token: 0x06009C26 RID: 39974 RVA: 0x0040B482 File Offset: 0x00409682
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

		// Token: 0x17002F95 RID: 12181
		// (get) Token: 0x06009C27 RID: 39975 RVA: 0x0040B48B File Offset: 0x0040968B
		// (set) Token: 0x06009C28 RID: 39976 RVA: 0x0040B493 File Offset: 0x00409693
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

		// Token: 0x17002F96 RID: 12182
		// (get) Token: 0x06009C29 RID: 39977 RVA: 0x0040B49C File Offset: 0x0040969C
		// (set) Token: 0x06009C2A RID: 39978 RVA: 0x0040B4A4 File Offset: 0x004096A4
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

		// Token: 0x17002F97 RID: 12183
		// (get) Token: 0x06009C2B RID: 39979 RVA: 0x0040B4AD File Offset: 0x004096AD
		// (set) Token: 0x06009C2C RID: 39980 RVA: 0x0040B4B5 File Offset: 0x004096B5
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

		// Token: 0x17002F98 RID: 12184
		// (get) Token: 0x06009C2D RID: 39981 RVA: 0x0040B4BE File Offset: 0x004096BE
		// (set) Token: 0x06009C2E RID: 39982 RVA: 0x0040B4C6 File Offset: 0x004096C6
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

		// Token: 0x04005948 RID: 22856
		private object itemField;

		// Token: 0x04005949 RID: 22857
		private int indexedPagingOffsetField;

		// Token: 0x0400594A RID: 22858
		private bool indexedPagingOffsetFieldSpecified;

		// Token: 0x0400594B RID: 22859
		private int numeratorOffsetField;

		// Token: 0x0400594C RID: 22860
		private bool numeratorOffsetFieldSpecified;

		// Token: 0x0400594D RID: 22861
		private int absoluteDenominatorField;

		// Token: 0x0400594E RID: 22862
		private bool absoluteDenominatorFieldSpecified;

		// Token: 0x0400594F RID: 22863
		private bool includesLastItemInRangeField;

		// Token: 0x04005950 RID: 22864
		private bool includesLastItemInRangeFieldSpecified;

		// Token: 0x04005951 RID: 22865
		private int totalItemsInViewField;

		// Token: 0x04005952 RID: 22866
		private bool totalItemsInViewFieldSpecified;
	}
}
