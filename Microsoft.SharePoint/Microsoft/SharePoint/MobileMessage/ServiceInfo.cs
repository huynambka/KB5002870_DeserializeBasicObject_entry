using System;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001577 RID: 5495
	internal class ServiceInfo
	{
		// Token: 0x170044B7 RID: 17591
		// (get) Token: 0x0600E0C1 RID: 57537 RVA: 0x0058B68C File Offset: 0x0058988C
		// (set) Token: 0x0600E0C2 RID: 57538 RVA: 0x0058B694 File Offset: 0x00589894
		public string RawCookies
		{
			get
			{
				return this.m_RawCookies;
			}
			set
			{
				this.m_RawCookies = value;
			}
		}

		// Token: 0x170044B8 RID: 17592
		// (get) Token: 0x0600E0C3 RID: 57539 RVA: 0x0058B69D File Offset: 0x0058989D
		// (set) Token: 0x0600E0C4 RID: 57540 RVA: 0x0058B6A5 File Offset: 0x005898A5
		public string RedirectedUrl
		{
			get
			{
				return this.m_RedirectedUrl;
			}
			set
			{
				this.m_RedirectedUrl = value;
			}
		}

		// Token: 0x0600E0C5 RID: 57541 RVA: 0x0058B6AE File Offset: 0x005898AE
		public ServiceInfo()
		{
		}

		// Token: 0x0600E0C6 RID: 57542 RVA: 0x0058B6CC File Offset: 0x005898CC
		public ServiceInfo(string rawCookies, string redirectedUrl)
		{
			this.m_RawCookies = rawCookies;
			this.m_RedirectedUrl = redirectedUrl;
		}

		// Token: 0x04008D5F RID: 36191
		private string m_RawCookies = string.Empty;

		// Token: 0x04008D60 RID: 36192
		private string m_RedirectedUrl = string.Empty;
	}
}
