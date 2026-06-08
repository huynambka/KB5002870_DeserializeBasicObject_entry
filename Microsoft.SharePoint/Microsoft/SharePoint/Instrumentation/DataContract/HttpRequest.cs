using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Web;
using Microsoft.SharePoint.Instrumentation.Utilities;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BB3 RID: 7091
	[DataContract(Name = "HttpRequest", Namespace = "System.Web")]
	internal class HttpRequest
	{
		// Token: 0x060119CC RID: 72140 RVA: 0x006D32CC File Offset: 0x006D14CC
		static HttpRequest()
		{
			HttpRequest.filter.Add("Accept", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("Accept-Encoding", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("Accept-Language", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("APPDOMAINID_", HeaderMatchingFlag.Prefix, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("Authorization", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("Connection", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("Content-Length", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("Content-Type", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("Cookie", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("DNT", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("Host", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("If-Modified-Since", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("If-None-Match", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("Referer", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("SPAUTHMODE_", HeaderMatchingFlag.Prefix, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("SPCONTENT_", HeaderMatchingFlag.Prefix, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("SPIisTimeStamp", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("User-Agent", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("VTI_REQUEST_METHOD", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
			HttpRequest.filter.Add("VTI_SCRIPT_NAME", HeaderMatchingFlag.ExactMatch, false, HeaderLoggingLevel.NoLogging);
		}

		// Token: 0x060119CD RID: 72141 RVA: 0x006D344B File Offset: 0x006D164B
		public HttpRequest()
		{
			this.Headers = new List<string[]>();
		}

		// Token: 0x060119CE RID: 72142 RVA: 0x006D345E File Offset: 0x006D165E
		public HttpRequest(HttpRequest httpRequest)
		{
			if (httpRequest != null)
			{
				this.Headers = HttpRequest.filter.InitializeHeaders(httpRequest.Headers);
				return;
			}
			this.Headers = new List<string[]>();
		}

		// Token: 0x1700562A RID: 22058
		// (get) Token: 0x060119CF RID: 72143 RVA: 0x006D348B File Offset: 0x006D168B
		// (set) Token: 0x060119D0 RID: 72144 RVA: 0x006D3493 File Offset: 0x006D1693
		[DataMember(Name = "Headers")]
		public List<string[]> Headers { get; set; }

		// Token: 0x0400B90C RID: 47372
		private static HeaderFilter filter = new HeaderFilter();
	}
}
