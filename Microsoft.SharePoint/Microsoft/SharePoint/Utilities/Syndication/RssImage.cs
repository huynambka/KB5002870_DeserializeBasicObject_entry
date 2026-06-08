using System;

namespace Microsoft.SharePoint.Utilities.Syndication
{
	// Token: 0x02001FF9 RID: 8185
	[Serializable]
	internal class RssImage
	{
		// Token: 0x17006125 RID: 24869
		// (get) Token: 0x06014313 RID: 82707 RVA: 0x007D0338 File Offset: 0x007CE538
		// (set) Token: 0x06014314 RID: 82708 RVA: 0x007D0340 File Offset: 0x007CE540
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

		// Token: 0x17006126 RID: 24870
		// (get) Token: 0x06014315 RID: 82709 RVA: 0x007D0349 File Offset: 0x007CE549
		// (set) Token: 0x06014316 RID: 82710 RVA: 0x007D0351 File Offset: 0x007CE551
		public string Url
		{
			get
			{
				return this.m_Url;
			}
			set
			{
				this.m_Url = value;
			}
		}

		// Token: 0x17006127 RID: 24871
		// (get) Token: 0x06014317 RID: 82711 RVA: 0x007D035A File Offset: 0x007CE55A
		// (set) Token: 0x06014318 RID: 82712 RVA: 0x007D0362 File Offset: 0x007CE562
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

		// Token: 0x0400D39B RID: 54171
		private string m_Title = string.Empty;

		// Token: 0x0400D39C RID: 54172
		private string m_Url = string.Empty;

		// Token: 0x0400D39D RID: 54173
		private Uri m_Link = RssDefault.Uri;
	}
}
