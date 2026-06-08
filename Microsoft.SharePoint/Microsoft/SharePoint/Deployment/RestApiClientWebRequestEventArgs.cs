using System;
using System.Net;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017C1 RID: 6081
	internal class RestApiClientWebRequestEventArgs : EventArgs
	{
		// Token: 0x0600FCC0 RID: 64704 RVA: 0x00637FEC File Offset: 0x006361EC
		public RestApiClientWebRequestEventArgs(WebRequest webRequest)
		{
			if (webRequest == null)
			{
				throw new ArgumentNullException("webRequest");
			}
			this.WebRequest = webRequest;
		}

		// Token: 0x17004DAA RID: 19882
		// (get) Token: 0x0600FCC1 RID: 64705 RVA: 0x00638009 File Offset: 0x00636209
		// (set) Token: 0x0600FCC2 RID: 64706 RVA: 0x00638011 File Offset: 0x00636211
		public WebRequest WebRequest { get; set; }
	}
}
