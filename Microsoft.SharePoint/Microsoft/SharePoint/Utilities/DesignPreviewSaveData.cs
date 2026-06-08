using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021E9 RID: 8681
	public class DesignPreviewSaveData
	{
		// Token: 0x17006530 RID: 25904
		// (get) Token: 0x060154D0 RID: 87248 RVA: 0x00835074 File Offset: 0x00833274
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x17006531 RID: 25905
		// (get) Token: 0x060154D1 RID: 87249 RVA: 0x0083507C File Offset: 0x0083327C
		public string LayoutUrl
		{
			get
			{
				return this.m_layoutUrl;
			}
		}

		// Token: 0x17006532 RID: 25906
		// (get) Token: 0x060154D2 RID: 87250 RVA: 0x00835084 File Offset: 0x00833284
		public bool ShouldSetMasterUrl
		{
			get
			{
				return this.m_shouldSetMasterUrl;
			}
		}

		// Token: 0x17006533 RID: 25907
		// (get) Token: 0x060154D3 RID: 87251 RVA: 0x0083508C File Offset: 0x0083328C
		public string ThemedCssFolderUrl
		{
			get
			{
				return this.m_themedCssFolderUrl;
			}
		}

		// Token: 0x17006534 RID: 25908
		// (get) Token: 0x060154D4 RID: 87252 RVA: 0x00835094 File Offset: 0x00833294
		// (set) Token: 0x060154D5 RID: 87253 RVA: 0x0083509C File Offset: 0x0083329C
		public bool PropertiesAppliedToWeb
		{
			get
			{
				return this.m_propertiesAppliedToWeb;
			}
			set
			{
				this.m_propertiesAppliedToWeb = value;
			}
		}

		// Token: 0x060154D6 RID: 87254 RVA: 0x008350A5 File Offset: 0x008332A5
		public DesignPreviewSaveData(SPWeb web, string layoutUrl, bool shouldSetMasterUrl, string themedCssFolderUrl)
		{
			this.m_web = web;
			this.m_layoutUrl = layoutUrl;
			this.m_shouldSetMasterUrl = shouldSetMasterUrl;
			this.m_themedCssFolderUrl = themedCssFolderUrl;
		}

		// Token: 0x0400DD57 RID: 56663
		private SPWeb m_web;

		// Token: 0x0400DD58 RID: 56664
		private string m_layoutUrl;

		// Token: 0x0400DD59 RID: 56665
		private bool m_shouldSetMasterUrl;

		// Token: 0x0400DD5A RID: 56666
		private string m_themedCssFolderUrl;

		// Token: 0x0400DD5B RID: 56667
		private bool m_propertiesAppliedToWeb;
	}
}
