using System;
using System.Collections;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Syndication
{
	// Token: 0x02001FF5 RID: 8181
	[Serializable]
	internal class RssFeed
	{
		// Token: 0x17006110 RID: 24848
		// (get) Token: 0x060142E3 RID: 82659 RVA: 0x007D007C File Offset: 0x007CE27C
		// (set) Token: 0x060142E4 RID: 82660 RVA: 0x007D0084 File Offset: 0x007CE284
		public string StyleSheetUrl
		{
			get
			{
				return this.m_StyleSheetUrl;
			}
			set
			{
				this.m_StyleSheetUrl = value;
			}
		}

		// Token: 0x17006111 RID: 24849
		// (get) Token: 0x060142E5 RID: 82661 RVA: 0x007D008D File Offset: 0x007CE28D
		public ArrayList Channels
		{
			get
			{
				return this.m_Channels;
			}
		}

		// Token: 0x060142E7 RID: 82663 RVA: 0x007D00A8 File Offset: 0x007CE2A8
		public void Write(Stream s)
		{
			using (RssWriter rssWriter = new RssWriter(s, Encoding.UTF8))
			{
				rssWriter.WriteFeed(this);
			}
		}

		// Token: 0x060142E8 RID: 82664 RVA: 0x007D00E4 File Offset: 0x007CE2E4
		public void AddChannel(RssChannel channel)
		{
			this.Channels.Add(channel);
		}

		// Token: 0x0400D386 RID: 54150
		private ArrayList m_Channels = new ArrayList();

		// Token: 0x0400D387 RID: 54151
		private string m_StyleSheetUrl;
	}
}
