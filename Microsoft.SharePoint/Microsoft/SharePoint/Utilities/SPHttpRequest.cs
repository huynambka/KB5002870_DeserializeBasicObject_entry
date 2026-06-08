using System;
using System.Collections.Specialized;
using System.Web;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020BF RID: 8383
	internal class SPHttpRequest : ISPHttpRequest
	{
		// Token: 0x17006286 RID: 25222
		// (get) Token: 0x06014951 RID: 84305 RVA: 0x007F65EE File Offset: 0x007F47EE
		public string HttpMethod
		{
			get
			{
				return this.m_Request.HttpMethod;
			}
		}

		// Token: 0x17006287 RID: 25223
		// (get) Token: 0x06014952 RID: 84306 RVA: 0x007F65FB File Offset: 0x007F47FB
		public string UserAgent
		{
			get
			{
				return this.m_Request.UserAgent;
			}
		}

		// Token: 0x17006288 RID: 25224
		// (get) Token: 0x06014953 RID: 84307 RVA: 0x007F6608 File Offset: 0x007F4808
		public string Url
		{
			get
			{
				string text = string.Empty;
				if (this.m_Request.Url != null)
				{
					text = this.m_Request.Url.OriginalString;
				}
				return text;
			}
		}

		// Token: 0x17006289 RID: 25225
		// (get) Token: 0x06014954 RID: 84308 RVA: 0x007F6640 File Offset: 0x007F4840
		public NameValueCollection Headers
		{
			get
			{
				return this.m_Request.Headers;
			}
		}

		// Token: 0x1700628A RID: 25226
		// (get) Token: 0x06014955 RID: 84309 RVA: 0x007F664D File Offset: 0x007F484D
		public string FilePath
		{
			get
			{
				return this.m_Request.FilePath;
			}
		}

		// Token: 0x06014956 RID: 84310 RVA: 0x007F665A File Offset: 0x007F485A
		public SPHttpRequest(HttpRequest request)
		{
			this.m_Request = request;
		}

		// Token: 0x0400D6F3 RID: 55027
		private HttpRequest m_Request;
	}
}
