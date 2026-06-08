using System;

namespace Microsoft.SharePoint.Utilities.Syndication
{
	// Token: 0x02001FFA RID: 8186
	[Serializable]
	internal class RssItem
	{
		// Token: 0x17006128 RID: 24872
		// (get) Token: 0x0601431A RID: 82714 RVA: 0x007D03C1 File Offset: 0x007CE5C1
		// (set) Token: 0x0601431B RID: 82715 RVA: 0x007D03C9 File Offset: 0x007CE5C9
		public string Title
		{
			get
			{
				return this.m_Title;
			}
			set
			{
				this.m_Title = value;
			}
		}

		// Token: 0x17006129 RID: 24873
		// (get) Token: 0x0601431C RID: 82716 RVA: 0x007D03D2 File Offset: 0x007CE5D2
		// (set) Token: 0x0601431D RID: 82717 RVA: 0x007D03DA File Offset: 0x007CE5DA
		public Uri Link
		{
			get
			{
				return this.m_Link;
			}
			set
			{
				this.m_Link = value;
			}
		}

		// Token: 0x1700612A RID: 24874
		// (get) Token: 0x0601431E RID: 82718 RVA: 0x007D03E3 File Offset: 0x007CE5E3
		// (set) Token: 0x0601431F RID: 82719 RVA: 0x007D03EB File Offset: 0x007CE5EB
		public string Description
		{
			get
			{
				return this.m_Description;
			}
			set
			{
				this.m_Description = value;
			}
		}

		// Token: 0x1700612B RID: 24875
		// (get) Token: 0x06014320 RID: 82720 RVA: 0x007D03F4 File Offset: 0x007CE5F4
		// (set) Token: 0x06014321 RID: 82721 RVA: 0x007D03FC File Offset: 0x007CE5FC
		public string Author
		{
			get
			{
				return this.m_Author;
			}
			set
			{
				this.m_Author = value;
			}
		}

		// Token: 0x1700612C RID: 24876
		// (get) Token: 0x06014322 RID: 82722 RVA: 0x007D0405 File Offset: 0x007CE605
		// (set) Token: 0x06014323 RID: 82723 RVA: 0x007D040D File Offset: 0x007CE60D
		public RssEnclosure Enclosure
		{
			get
			{
				return this.m_Enclosure;
			}
			set
			{
				this.m_Enclosure = value;
			}
		}

		// Token: 0x1700612D RID: 24877
		// (get) Token: 0x06014324 RID: 82724 RVA: 0x007D0416 File Offset: 0x007CE616
		// (set) Token: 0x06014325 RID: 82725 RVA: 0x007D041E File Offset: 0x007CE61E
		public DateTime PubDate
		{
			get
			{
				return this.m_PubDate;
			}
			set
			{
				this.m_PubDate = value;
			}
		}

		// Token: 0x1700612E RID: 24878
		// (get) Token: 0x06014326 RID: 82726 RVA: 0x007D0427 File Offset: 0x007CE627
		// (set) Token: 0x06014327 RID: 82727 RVA: 0x007D042F File Offset: 0x007CE62F
		public string Category
		{
			get
			{
				return this.m_Category;
			}
			set
			{
				this.m_Category = value;
			}
		}

		// Token: 0x0400D39E RID: 54174
		private string m_Title = string.Empty;

		// Token: 0x0400D39F RID: 54175
		private Uri m_Link = RssDefault.Uri;

		// Token: 0x0400D3A0 RID: 54176
		private string m_Description = string.Empty;

		// Token: 0x0400D3A1 RID: 54177
		private string m_Author = string.Empty;

		// Token: 0x0400D3A2 RID: 54178
		private DateTime m_PubDate = DateTime.Now;

		// Token: 0x0400D3A3 RID: 54179
		private string m_Category = string.Empty;

		// Token: 0x0400D3A4 RID: 54180
		private RssEnclosure m_Enclosure;
	}
}
