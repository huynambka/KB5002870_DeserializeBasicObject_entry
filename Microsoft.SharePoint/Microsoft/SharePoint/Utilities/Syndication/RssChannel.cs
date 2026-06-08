using System;
using System.Collections;

namespace Microsoft.SharePoint.Utilities.Syndication
{
	// Token: 0x02001FF6 RID: 8182
	[Serializable]
	internal class RssChannel
	{
		// Token: 0x17006112 RID: 24850
		// (get) Token: 0x060142EA RID: 82666 RVA: 0x007D0187 File Offset: 0x007CE387
		// (set) Token: 0x060142EB RID: 82667 RVA: 0x007D018F File Offset: 0x007CE38F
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

		// Token: 0x17006113 RID: 24851
		// (get) Token: 0x060142EC RID: 82668 RVA: 0x007D0198 File Offset: 0x007CE398
		// (set) Token: 0x060142ED RID: 82669 RVA: 0x007D01A0 File Offset: 0x007CE3A0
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

		// Token: 0x17006114 RID: 24852
		// (get) Token: 0x060142EE RID: 82670 RVA: 0x007D01A9 File Offset: 0x007CE3A9
		// (set) Token: 0x060142EF RID: 82671 RVA: 0x007D01B1 File Offset: 0x007CE3B1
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

		// Token: 0x17006115 RID: 24853
		// (get) Token: 0x060142F0 RID: 82672 RVA: 0x007D01BA File Offset: 0x007CE3BA
		// (set) Token: 0x060142F1 RID: 82673 RVA: 0x007D01C2 File Offset: 0x007CE3C2
		public string Copyright
		{
			get
			{
				return this.m_Copyright;
			}
			set
			{
				this.m_Copyright = value;
			}
		}

		// Token: 0x17006116 RID: 24854
		// (get) Token: 0x060142F2 RID: 82674 RVA: 0x007D01CB File Offset: 0x007CE3CB
		// (set) Token: 0x060142F3 RID: 82675 RVA: 0x007D01D3 File Offset: 0x007CE3D3
		public string ManagingEditor
		{
			get
			{
				return this.m_ManagingEditor;
			}
			set
			{
				this.m_ManagingEditor = value;
			}
		}

		// Token: 0x17006117 RID: 24855
		// (get) Token: 0x060142F4 RID: 82676 RVA: 0x007D01DC File Offset: 0x007CE3DC
		// (set) Token: 0x060142F5 RID: 82677 RVA: 0x007D01E4 File Offset: 0x007CE3E4
		public string WebMaster
		{
			get
			{
				return this.m_WebMaster;
			}
			set
			{
				this.m_WebMaster = value;
			}
		}

		// Token: 0x17006118 RID: 24856
		// (get) Token: 0x060142F6 RID: 82678 RVA: 0x007D01ED File Offset: 0x007CE3ED
		// (set) Token: 0x060142F7 RID: 82679 RVA: 0x007D01F5 File Offset: 0x007CE3F5
		public DateTime LastBuildDate
		{
			get
			{
				return this.m_LastBuildDate;
			}
			set
			{
				this.m_LastBuildDate = value;
			}
		}

		// Token: 0x17006119 RID: 24857
		// (get) Token: 0x060142F8 RID: 82680 RVA: 0x007D01FE File Offset: 0x007CE3FE
		// (set) Token: 0x060142F9 RID: 82681 RVA: 0x007D0206 File Offset: 0x007CE406
		public string Generator
		{
			get
			{
				return this.m_Generator;
			}
			set
			{
				this.m_Generator = value;
			}
		}

		// Token: 0x1700611A RID: 24858
		// (get) Token: 0x060142FA RID: 82682 RVA: 0x007D020F File Offset: 0x007CE40F
		// (set) Token: 0x060142FB RID: 82683 RVA: 0x007D0217 File Offset: 0x007CE417
		public Uri Docs
		{
			get
			{
				return this.m_Docs;
			}
			set
			{
				this.m_Docs = value;
			}
		}

		// Token: 0x1700611B RID: 24859
		// (get) Token: 0x060142FC RID: 82684 RVA: 0x007D0220 File Offset: 0x007CE420
		// (set) Token: 0x060142FD RID: 82685 RVA: 0x007D0228 File Offset: 0x007CE428
		public int TimeToLive
		{
			get
			{
				return this.m_TimeToLive;
			}
			set
			{
				this.m_TimeToLive = value;
			}
		}

		// Token: 0x1700611C RID: 24860
		// (get) Token: 0x060142FE RID: 82686 RVA: 0x007D0231 File Offset: 0x007CE431
		// (set) Token: 0x060142FF RID: 82687 RVA: 0x007D0239 File Offset: 0x007CE439
		public string Language
		{
			get
			{
				return this.m_Language;
			}
			set
			{
				this.m_Language = value;
			}
		}

		// Token: 0x1700611D RID: 24861
		// (get) Token: 0x06014300 RID: 82688 RVA: 0x007D0242 File Offset: 0x007CE442
		// (set) Token: 0x06014301 RID: 82689 RVA: 0x007D024A File Offset: 0x007CE44A
		public RssImage Image
		{
			get
			{
				return this.m_Image;
			}
			set
			{
				this.m_Image = value;
			}
		}

		// Token: 0x1700611E RID: 24862
		// (get) Token: 0x06014302 RID: 82690 RVA: 0x007D0253 File Offset: 0x007CE453
		public ArrayList Items
		{
			get
			{
				return this.m_Items;
			}
		}

		// Token: 0x06014303 RID: 82691 RVA: 0x007D025B File Offset: 0x007CE45B
		public void AddItem(RssItem item)
		{
			this.Items.Add(item);
		}

		// Token: 0x1700611F RID: 24863
		// (get) Token: 0x06014304 RID: 82692 RVA: 0x007D026A File Offset: 0x007CE46A
		// (set) Token: 0x06014305 RID: 82693 RVA: 0x007D0272 File Offset: 0x007CE472
		public bool TreatAsList
		{
			get
			{
				return this.m_TreatAsList;
			}
			set
			{
				this.m_TreatAsList = value;
			}
		}

		// Token: 0x0400D388 RID: 54152
		private string m_Title = string.Empty;

		// Token: 0x0400D389 RID: 54153
		private Uri m_Link = RssDefault.Uri;

		// Token: 0x0400D38A RID: 54154
		private string m_Description = string.Empty;

		// Token: 0x0400D38B RID: 54155
		private string m_Copyright = string.Empty;

		// Token: 0x0400D38C RID: 54156
		private string m_ManagingEditor = string.Empty;

		// Token: 0x0400D38D RID: 54157
		private string m_WebMaster = string.Empty;

		// Token: 0x0400D38E RID: 54158
		private DateTime m_LastBuildDate = DateTime.MinValue;

		// Token: 0x0400D38F RID: 54159
		private string m_Generator = string.Empty;

		// Token: 0x0400D390 RID: 54160
		private Uri m_Docs = RssDefault.Uri;

		// Token: 0x0400D391 RID: 54161
		private int m_TimeToLive = -1;

		// Token: 0x0400D392 RID: 54162
		private RssImage m_Image;

		// Token: 0x0400D393 RID: 54163
		private ArrayList m_Items = new ArrayList();

		// Token: 0x0400D394 RID: 54164
		private bool m_TreatAsList;

		// Token: 0x0400D395 RID: 54165
		private string m_Language = string.Empty;
	}
}
