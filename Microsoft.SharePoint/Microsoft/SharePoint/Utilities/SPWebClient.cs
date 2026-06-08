using System;
using System.Net;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002145 RID: 8517
	internal class SPWebClient : WebClient
	{
		// Token: 0x1700640E RID: 25614
		// (get) Token: 0x06014D9F RID: 85407 RVA: 0x0080955B File Offset: 0x0080775B
		// (set) Token: 0x06014DA0 RID: 85408 RVA: 0x00809563 File Offset: 0x00807763
		public int Timeout
		{
			get
			{
				return this.m_timeout;
			}
			set
			{
				this.m_timeout = value;
			}
		}

		// Token: 0x06014DA2 RID: 85410 RVA: 0x0080957C File Offset: 0x0080777C
		protected override WebRequest GetWebRequest(Uri uri)
		{
			WebRequest webRequest = base.GetWebRequest(uri);
			webRequest.Timeout = this.m_timeout;
			return webRequest;
		}

		// Token: 0x0400D93C RID: 55612
		private int m_timeout = -1;
	}
}
