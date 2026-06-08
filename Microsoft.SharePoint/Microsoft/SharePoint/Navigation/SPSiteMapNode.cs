using System;
using System.Web;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D37 RID: 7479
	internal class SPSiteMapNode : SiteMapNode
	{
		// Token: 0x06012827 RID: 75815 RVA: 0x00719427 File Offset: 0x00717627
		internal SPSiteMapNode(SiteMapProvider provider, string key, string url, string title, int numberOfChildren, int id, int parentId, bool isDocLib, SPListTemplateType listTemplateType, SPSiteMapNodeType type)
			: base(provider, key, url, title, title)
		{
			this.NumberOfChildren = numberOfChildren;
			this.Id = id;
			this.ParentId = parentId;
			this.Type = type;
			this.IsDocLib = isDocLib;
			this.ListTemplateType = listTemplateType;
		}

		// Token: 0x06012828 RID: 75816 RVA: 0x00719468 File Offset: 0x00717668
		internal SPSiteMapNode(SiteMapProvider provider, string key, string url, string title, int numberOfChildren, int id, int parentId, bool isDocLib, SPListTemplateType listTemplateType)
			: this(provider, key, url, title, numberOfChildren, id, parentId, isDocLib, listTemplateType, SPSiteMapNodeType.NavNode)
		{
		}

		// Token: 0x06012829 RID: 75817 RVA: 0x0071948C File Offset: 0x0071768C
		internal SPSiteMapNode(SiteMapProvider provider, string key, string url, string title, string strRootFolder, SPSiteMapNodeType type)
			: this(provider, key, url, title, 0, 0, 0, false, SPListTemplateType.NoListTemplate, type)
		{
			this.RootFolder = strRootFolder;
		}

		// Token: 0x170059EA RID: 23018
		// (get) Token: 0x0601282A RID: 75818 RVA: 0x007194B3 File Offset: 0x007176B3
		// (set) Token: 0x0601282B RID: 75819 RVA: 0x007194BB File Offset: 0x007176BB
		public int NumberOfChildren
		{
			get
			{
				return this.m_iNumChildren;
			}
			private set
			{
				this.m_iNumChildren = value;
			}
		}

		// Token: 0x170059EB RID: 23019
		// (get) Token: 0x0601282C RID: 75820 RVA: 0x007194C4 File Offset: 0x007176C4
		// (set) Token: 0x0601282D RID: 75821 RVA: 0x007194CC File Offset: 0x007176CC
		public int Id
		{
			get
			{
				return this.m_iId;
			}
			private set
			{
				this.m_iId = value;
			}
		}

		// Token: 0x170059EC RID: 23020
		// (get) Token: 0x0601282E RID: 75822 RVA: 0x007194D5 File Offset: 0x007176D5
		// (set) Token: 0x0601282F RID: 75823 RVA: 0x007194DD File Offset: 0x007176DD
		public int ParentId
		{
			get
			{
				return this.m_iParentId;
			}
			private set
			{
				this.m_iParentId = value;
			}
		}

		// Token: 0x170059ED RID: 23021
		// (get) Token: 0x06012830 RID: 75824 RVA: 0x007194E6 File Offset: 0x007176E6
		// (set) Token: 0x06012831 RID: 75825 RVA: 0x007194EE File Offset: 0x007176EE
		internal SPSiteMapNodeType Type
		{
			get
			{
				return this.m_type;
			}
			private set
			{
				this.m_type = value;
			}
		}

		// Token: 0x170059EE RID: 23022
		// (get) Token: 0x06012832 RID: 75826 RVA: 0x007194F7 File Offset: 0x007176F7
		// (set) Token: 0x06012833 RID: 75827 RVA: 0x007194FF File Offset: 0x007176FF
		internal string RootFolder
		{
			get
			{
				return this.m_strRootFolder;
			}
			set
			{
				this.m_strRootFolder = value;
			}
		}

		// Token: 0x170059EF RID: 23023
		// (get) Token: 0x06012834 RID: 75828 RVA: 0x00719508 File Offset: 0x00717708
		// (set) Token: 0x06012835 RID: 75829 RVA: 0x00719510 File Offset: 0x00717710
		internal bool IsDocLib
		{
			get
			{
				return this.m_isDocLib;
			}
			set
			{
				this.m_isDocLib = value;
			}
		}

		// Token: 0x170059F0 RID: 23024
		// (get) Token: 0x06012836 RID: 75830 RVA: 0x00719519 File Offset: 0x00717719
		// (set) Token: 0x06012837 RID: 75831 RVA: 0x00719521 File Offset: 0x00717721
		internal SPListTemplateType ListTemplateType { get; private set; }

		// Token: 0x0400C350 RID: 50000
		private int m_iNumChildren;

		// Token: 0x0400C351 RID: 50001
		private int m_iId;

		// Token: 0x0400C352 RID: 50002
		private int m_iParentId;

		// Token: 0x0400C353 RID: 50003
		private SPSiteMapNodeType m_type;

		// Token: 0x0400C354 RID: 50004
		private string m_strRootFolder;

		// Token: 0x0400C355 RID: 50005
		private bool m_isDocLib;
	}
}
