using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E70 RID: 3696
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class ArrayOfDLExpansionType
	{
		// Token: 0x17002F74 RID: 12148
		// (get) Token: 0x06009BE0 RID: 39904 RVA: 0x0040B232 File Offset: 0x00409432
		// (set) Token: 0x06009BE1 RID: 39905 RVA: 0x0040B23A File Offset: 0x0040943A
		[XmlElement("Mailbox", Order = 0)]
		public EmailAddressType[] Mailbox
		{
			get
			{
				return this.mailboxField;
			}
			set
			{
				this.mailboxField = value;
			}
		}

		// Token: 0x17002F75 RID: 12149
		// (get) Token: 0x06009BE2 RID: 39906 RVA: 0x0040B243 File Offset: 0x00409443
		// (set) Token: 0x06009BE3 RID: 39907 RVA: 0x0040B24B File Offset: 0x0040944B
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

		// Token: 0x17002F76 RID: 12150
		// (get) Token: 0x06009BE4 RID: 39908 RVA: 0x0040B254 File Offset: 0x00409454
		// (set) Token: 0x06009BE5 RID: 39909 RVA: 0x0040B25C File Offset: 0x0040945C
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

		// Token: 0x17002F77 RID: 12151
		// (get) Token: 0x06009BE6 RID: 39910 RVA: 0x0040B265 File Offset: 0x00409465
		// (set) Token: 0x06009BE7 RID: 39911 RVA: 0x0040B26D File Offset: 0x0040946D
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

		// Token: 0x17002F78 RID: 12152
		// (get) Token: 0x06009BE8 RID: 39912 RVA: 0x0040B276 File Offset: 0x00409476
		// (set) Token: 0x06009BE9 RID: 39913 RVA: 0x0040B27E File Offset: 0x0040947E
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

		// Token: 0x17002F79 RID: 12153
		// (get) Token: 0x06009BEA RID: 39914 RVA: 0x0040B287 File Offset: 0x00409487
		// (set) Token: 0x06009BEB RID: 39915 RVA: 0x0040B28F File Offset: 0x0040948F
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

		// Token: 0x17002F7A RID: 12154
		// (get) Token: 0x06009BEC RID: 39916 RVA: 0x0040B298 File Offset: 0x00409498
		// (set) Token: 0x06009BED RID: 39917 RVA: 0x0040B2A0 File Offset: 0x004094A0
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

		// Token: 0x17002F7B RID: 12155
		// (get) Token: 0x06009BEE RID: 39918 RVA: 0x0040B2A9 File Offset: 0x004094A9
		// (set) Token: 0x06009BEF RID: 39919 RVA: 0x0040B2B1 File Offset: 0x004094B1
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

		// Token: 0x17002F7C RID: 12156
		// (get) Token: 0x06009BF0 RID: 39920 RVA: 0x0040B2BA File Offset: 0x004094BA
		// (set) Token: 0x06009BF1 RID: 39921 RVA: 0x0040B2C2 File Offset: 0x004094C2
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

		// Token: 0x17002F7D RID: 12157
		// (get) Token: 0x06009BF2 RID: 39922 RVA: 0x0040B2CB File Offset: 0x004094CB
		// (set) Token: 0x06009BF3 RID: 39923 RVA: 0x0040B2D3 File Offset: 0x004094D3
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

		// Token: 0x17002F7E RID: 12158
		// (get) Token: 0x06009BF4 RID: 39924 RVA: 0x0040B2DC File Offset: 0x004094DC
		// (set) Token: 0x06009BF5 RID: 39925 RVA: 0x0040B2E4 File Offset: 0x004094E4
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

		// Token: 0x0400592E RID: 22830
		private EmailAddressType[] mailboxField;

		// Token: 0x0400592F RID: 22831
		private int indexedPagingOffsetField;

		// Token: 0x04005930 RID: 22832
		private bool indexedPagingOffsetFieldSpecified;

		// Token: 0x04005931 RID: 22833
		private int numeratorOffsetField;

		// Token: 0x04005932 RID: 22834
		private bool numeratorOffsetFieldSpecified;

		// Token: 0x04005933 RID: 22835
		private int absoluteDenominatorField;

		// Token: 0x04005934 RID: 22836
		private bool absoluteDenominatorFieldSpecified;

		// Token: 0x04005935 RID: 22837
		private bool includesLastItemInRangeField;

		// Token: 0x04005936 RID: 22838
		private bool includesLastItemInRangeFieldSpecified;

		// Token: 0x04005937 RID: 22839
		private int totalItemsInViewField;

		// Token: 0x04005938 RID: 22840
		private bool totalItemsInViewFieldSpecified;
	}
}
