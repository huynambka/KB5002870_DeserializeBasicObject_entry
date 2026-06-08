using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001621 RID: 5665
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSearchResult
	{
		// Token: 0x0600E6EB RID: 59115 RVA: 0x005A99F8 File Offset: 0x005A7BF8
		internal SPSearchResult(string strTitle, string strUrl, string strListTitle, string strListIconUrl, string strModifiedByTitle, string strModifiedByUrl, DateTime dateLastModified, int cbSize)
		{
			this.m_strTitle = strTitle;
			this.m_strUrl = strUrl;
			this.m_strListTitle = strListTitle;
			this.m_strListIconUrl = strListIconUrl;
			this.m_strModifiedBy = strModifiedByTitle;
			this.m_strModifiedByUrl = strModifiedByUrl;
			this.m_dateLastModified = dateLastModified;
			this.m_cbSize = cbSize;
			if (this.m_strTitle == null || this.m_strTitle.Length == 0)
			{
				this.m_strTitle = " ";
			}
			if (this.m_strUrl == null || this.m_strUrl.Length == 0)
			{
				this.m_strUrl = " ";
			}
			if (this.m_strListTitle == null || this.m_strListTitle.Length == 0)
			{
				this.m_strListTitle = " ";
			}
			if (this.m_strModifiedBy == null || this.m_strModifiedBy.Length == 0)
			{
				this.m_strModifiedBy = " ";
			}
			if (this.m_strModifiedByUrl == null || this.m_strModifiedByUrl.Length == 0)
			{
				this.m_strModifiedByUrl = " ";
			}
		}

		// Token: 0x17004684 RID: 18052
		// (get) Token: 0x0600E6EC RID: 59116 RVA: 0x005A9AE8 File Offset: 0x005A7CE8
		public string Title
		{
			get
			{
				return this.m_strTitle;
			}
		}

		// Token: 0x17004685 RID: 18053
		// (get) Token: 0x0600E6ED RID: 59117 RVA: 0x005A9AF0 File Offset: 0x005A7CF0
		public string ListName
		{
			get
			{
				return this.m_strListTitle;
			}
		}

		// Token: 0x17004686 RID: 18054
		// (get) Token: 0x0600E6EE RID: 59118 RVA: 0x005A9AF8 File Offset: 0x005A7CF8
		public string IconUrl
		{
			get
			{
				return this.m_strListIconUrl;
			}
		}

		// Token: 0x17004687 RID: 18055
		// (get) Token: 0x0600E6EF RID: 59119 RVA: 0x005A9B00 File Offset: 0x005A7D00
		public string Url
		{
			get
			{
				return this.m_strUrl;
			}
		}

		// Token: 0x17004688 RID: 18056
		// (get) Token: 0x0600E6F0 RID: 59120 RVA: 0x005A9B08 File Offset: 0x005A7D08
		public string ModifiedBy
		{
			get
			{
				return this.m_strModifiedBy;
			}
		}

		// Token: 0x17004689 RID: 18057
		// (get) Token: 0x0600E6F1 RID: 59121 RVA: 0x005A9B10 File Offset: 0x005A7D10
		public string ModifiedByUrl
		{
			get
			{
				return this.m_strModifiedByUrl;
			}
		}

		// Token: 0x1700468A RID: 18058
		// (get) Token: 0x0600E6F2 RID: 59122 RVA: 0x005A9B18 File Offset: 0x005A7D18
		public DateTime DateLastModified
		{
			get
			{
				return this.m_dateLastModified;
			}
		}

		// Token: 0x1700468B RID: 18059
		// (get) Token: 0x0600E6F3 RID: 59123 RVA: 0x005A9B20 File Offset: 0x005A7D20
		public int Size
		{
			get
			{
				return this.m_cbSize;
			}
		}

		// Token: 0x04009125 RID: 37157
		private string m_strTitle;

		// Token: 0x04009126 RID: 37158
		private string m_strUrl;

		// Token: 0x04009127 RID: 37159
		private string m_strListTitle;

		// Token: 0x04009128 RID: 37160
		private string m_strListIconUrl;

		// Token: 0x04009129 RID: 37161
		private string m_strModifiedBy;

		// Token: 0x0400912A RID: 37162
		private string m_strModifiedByUrl;

		// Token: 0x0400912B RID: 37163
		private DateTime m_dateLastModified;

		// Token: 0x0400912C RID: 37164
		private int m_cbSize;
	}
}
