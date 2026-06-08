using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Web;
using Microsoft.SharePoint.Instrumentation.Utilities;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BB4 RID: 7092
	[DataContract(Name = "HttpResponse", Namespace = "System.Web")]
	internal class HttpResponse
	{
		// Token: 0x060119D1 RID: 72145 RVA: 0x006D349C File Offset: 0x006D169C
		static HttpResponse()
		{
			HttpResponse.filter.Add("Accept-Ranges", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("Cache-Control", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("Content-Encoding", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("Content-Length", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("Content-Type", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("Expires", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("Last-Modified", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("Location", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("MicrosoftSharePointTeamServices", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("Public-Extension", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("request-id", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("Server", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("SPClientServiceRequestDuration", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("SPRequestGuid", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("Transfer-Encoding", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("Vary", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("X-AspNet-Version", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("X-Content-Type-Options", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("X-FRAME-OPTIONS", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("X-MS-InvokeApp", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("X-Powered-By", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("X-SharePointHealthScore", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpResponse.filter.Add("X-SP-SERVERSTATE", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
		}

		// Token: 0x060119D2 RID: 72146 RVA: 0x006D3651 File Offset: 0x006D1851
		public HttpResponse()
		{
			this.Headers = new List<string[]>();
		}

		// Token: 0x060119D3 RID: 72147 RVA: 0x006D3664 File Offset: 0x006D1864
		public HttpResponse(HttpResponse httpResponse)
		{
			if (httpResponse != null)
			{
				this.Headers = HttpResponse.filter.InitializeHeaders(httpResponse.Headers);
				return;
			}
			this.Headers = new List<string[]>();
		}

		// Token: 0x1700562B RID: 22059
		// (get) Token: 0x060119D4 RID: 72148 RVA: 0x006D3691 File Offset: 0x006D1891
		// (set) Token: 0x060119D5 RID: 72149 RVA: 0x006D3699 File Offset: 0x006D1899
		[DataMember(Name = "Headers")]
		public List<string[]> Headers { get; set; }

		// Token: 0x0400B90E RID: 47374
		private static HeaderFilter filter = new HeaderFilter();
	}
}
