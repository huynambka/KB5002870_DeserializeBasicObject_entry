using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E6F RID: 3695
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class ExpandDLResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002F69 RID: 12137
		// (get) Token: 0x06009BC9 RID: 39881 RVA: 0x0040B16F File Offset: 0x0040936F
		// (set) Token: 0x06009BCA RID: 39882 RVA: 0x0040B177 File Offset: 0x00409377
		[XmlElement(Order = 0)]
		public ArrayOfDLExpansionType DLExpansion
		{
			get
			{
				return this.dLExpansionField;
			}
			set
			{
				this.dLExpansionField = value;
			}
		}

		// Token: 0x17002F6A RID: 12138
		// (get) Token: 0x06009BCB RID: 39883 RVA: 0x0040B180 File Offset: 0x00409380
		// (set) Token: 0x06009BCC RID: 39884 RVA: 0x0040B188 File Offset: 0x00409388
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

		// Token: 0x17002F6B RID: 12139
		// (get) Token: 0x06009BCD RID: 39885 RVA: 0x0040B191 File Offset: 0x00409391
		// (set) Token: 0x06009BCE RID: 39886 RVA: 0x0040B199 File Offset: 0x00409399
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

		// Token: 0x17002F6C RID: 12140
		// (get) Token: 0x06009BCF RID: 39887 RVA: 0x0040B1A2 File Offset: 0x004093A2
		// (set) Token: 0x06009BD0 RID: 39888 RVA: 0x0040B1AA File Offset: 0x004093AA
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

		// Token: 0x17002F6D RID: 12141
		// (get) Token: 0x06009BD1 RID: 39889 RVA: 0x0040B1B3 File Offset: 0x004093B3
		// (set) Token: 0x06009BD2 RID: 39890 RVA: 0x0040B1BB File Offset: 0x004093BB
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

		// Token: 0x17002F6E RID: 12142
		// (get) Token: 0x06009BD3 RID: 39891 RVA: 0x0040B1C4 File Offset: 0x004093C4
		// (set) Token: 0x06009BD4 RID: 39892 RVA: 0x0040B1CC File Offset: 0x004093CC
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

		// Token: 0x17002F6F RID: 12143
		// (get) Token: 0x06009BD5 RID: 39893 RVA: 0x0040B1D5 File Offset: 0x004093D5
		// (set) Token: 0x06009BD6 RID: 39894 RVA: 0x0040B1DD File Offset: 0x004093DD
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

		// Token: 0x17002F70 RID: 12144
		// (get) Token: 0x06009BD7 RID: 39895 RVA: 0x0040B1E6 File Offset: 0x004093E6
		// (set) Token: 0x06009BD8 RID: 39896 RVA: 0x0040B1EE File Offset: 0x004093EE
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

		// Token: 0x17002F71 RID: 12145
		// (get) Token: 0x06009BD9 RID: 39897 RVA: 0x0040B1F7 File Offset: 0x004093F7
		// (set) Token: 0x06009BDA RID: 39898 RVA: 0x0040B1FF File Offset: 0x004093FF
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

		// Token: 0x17002F72 RID: 12146
		// (get) Token: 0x06009BDB RID: 39899 RVA: 0x0040B208 File Offset: 0x00409408
		// (set) Token: 0x06009BDC RID: 39900 RVA: 0x0040B210 File Offset: 0x00409410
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

		// Token: 0x17002F73 RID: 12147
		// (get) Token: 0x06009BDD RID: 39901 RVA: 0x0040B219 File Offset: 0x00409419
		// (set) Token: 0x06009BDE RID: 39902 RVA: 0x0040B221 File Offset: 0x00409421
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

		// Token: 0x04005923 RID: 22819
		private ArrayOfDLExpansionType dLExpansionField;

		// Token: 0x04005924 RID: 22820
		private int indexedPagingOffsetField;

		// Token: 0x04005925 RID: 22821
		private bool indexedPagingOffsetFieldSpecified;

		// Token: 0x04005926 RID: 22822
		private int numeratorOffsetField;

		// Token: 0x04005927 RID: 22823
		private bool numeratorOffsetFieldSpecified;

		// Token: 0x04005928 RID: 22824
		private int absoluteDenominatorField;

		// Token: 0x04005929 RID: 22825
		private bool absoluteDenominatorFieldSpecified;

		// Token: 0x0400592A RID: 22826
		private bool includesLastItemInRangeField;

		// Token: 0x0400592B RID: 22827
		private bool includesLastItemInRangeFieldSpecified;

		// Token: 0x0400592C RID: 22828
		private int totalItemsInViewField;

		// Token: 0x0400592D RID: 22829
		private bool totalItemsInViewFieldSpecified;
	}
}
