using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E72 RID: 3698
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[Serializable]
	public class ArrayOfResolutionType
	{
		// Token: 0x17002F80 RID: 12160
		// (get) Token: 0x06009BFA RID: 39930 RVA: 0x0040B30E File Offset: 0x0040950E
		// (set) Token: 0x06009BFB RID: 39931 RVA: 0x0040B316 File Offset: 0x00409516
		[XmlElement("Resolution", Order = 0)]
		public ResolutionType[] Resolution
		{
			get
			{
				return this.resolutionField;
			}
			set
			{
				this.resolutionField = value;
			}
		}

		// Token: 0x17002F81 RID: 12161
		// (get) Token: 0x06009BFC RID: 39932 RVA: 0x0040B31F File Offset: 0x0040951F
		// (set) Token: 0x06009BFD RID: 39933 RVA: 0x0040B327 File Offset: 0x00409527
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

		// Token: 0x17002F82 RID: 12162
		// (get) Token: 0x06009BFE RID: 39934 RVA: 0x0040B330 File Offset: 0x00409530
		// (set) Token: 0x06009BFF RID: 39935 RVA: 0x0040B338 File Offset: 0x00409538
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

		// Token: 0x17002F83 RID: 12163
		// (get) Token: 0x06009C00 RID: 39936 RVA: 0x0040B341 File Offset: 0x00409541
		// (set) Token: 0x06009C01 RID: 39937 RVA: 0x0040B349 File Offset: 0x00409549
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

		// Token: 0x17002F84 RID: 12164
		// (get) Token: 0x06009C02 RID: 39938 RVA: 0x0040B352 File Offset: 0x00409552
		// (set) Token: 0x06009C03 RID: 39939 RVA: 0x0040B35A File Offset: 0x0040955A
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

		// Token: 0x17002F85 RID: 12165
		// (get) Token: 0x06009C04 RID: 39940 RVA: 0x0040B363 File Offset: 0x00409563
		// (set) Token: 0x06009C05 RID: 39941 RVA: 0x0040B36B File Offset: 0x0040956B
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

		// Token: 0x17002F86 RID: 12166
		// (get) Token: 0x06009C06 RID: 39942 RVA: 0x0040B374 File Offset: 0x00409574
		// (set) Token: 0x06009C07 RID: 39943 RVA: 0x0040B37C File Offset: 0x0040957C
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

		// Token: 0x17002F87 RID: 12167
		// (get) Token: 0x06009C08 RID: 39944 RVA: 0x0040B385 File Offset: 0x00409585
		// (set) Token: 0x06009C09 RID: 39945 RVA: 0x0040B38D File Offset: 0x0040958D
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

		// Token: 0x17002F88 RID: 12168
		// (get) Token: 0x06009C0A RID: 39946 RVA: 0x0040B396 File Offset: 0x00409596
		// (set) Token: 0x06009C0B RID: 39947 RVA: 0x0040B39E File Offset: 0x0040959E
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

		// Token: 0x17002F89 RID: 12169
		// (get) Token: 0x06009C0C RID: 39948 RVA: 0x0040B3A7 File Offset: 0x004095A7
		// (set) Token: 0x06009C0D RID: 39949 RVA: 0x0040B3AF File Offset: 0x004095AF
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

		// Token: 0x17002F8A RID: 12170
		// (get) Token: 0x06009C0E RID: 39950 RVA: 0x0040B3B8 File Offset: 0x004095B8
		// (set) Token: 0x06009C0F RID: 39951 RVA: 0x0040B3C0 File Offset: 0x004095C0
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

		// Token: 0x0400593A RID: 22842
		private ResolutionType[] resolutionField;

		// Token: 0x0400593B RID: 22843
		private int indexedPagingOffsetField;

		// Token: 0x0400593C RID: 22844
		private bool indexedPagingOffsetFieldSpecified;

		// Token: 0x0400593D RID: 22845
		private int numeratorOffsetField;

		// Token: 0x0400593E RID: 22846
		private bool numeratorOffsetFieldSpecified;

		// Token: 0x0400593F RID: 22847
		private int absoluteDenominatorField;

		// Token: 0x04005940 RID: 22848
		private bool absoluteDenominatorFieldSpecified;

		// Token: 0x04005941 RID: 22849
		private bool includesLastItemInRangeField;

		// Token: 0x04005942 RID: 22850
		private bool includesLastItemInRangeFieldSpecified;

		// Token: 0x04005943 RID: 22851
		private int totalItemsInViewField;

		// Token: 0x04005944 RID: 22852
		private bool totalItemsInViewFieldSpecified;
	}
}
