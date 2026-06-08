using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Web;
using Microsoft.SharePoint.Instrumentation.Utilities;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "HttpResponse", Namespace = "System.Web")]
internal class HttpResponse
{
	private static HeaderFilter filter;

	[DataMember(Name = "Headers")]
	public List<string[]> Headers { get; set; }

	static HttpResponse()
	{
		filter = new HeaderFilter();
		filter.Add("Accept-Ranges", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Cache-Control", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Content-Encoding", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Content-Length", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Content-Type", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Expires", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Last-Modified", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Location", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("MicrosoftSharePointTeamServices", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Public-Extension", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("request-id", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Server", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("SPClientServiceRequestDuration", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("SPRequestGuid", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Transfer-Encoding", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Vary", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("X-AspNet-Version", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("X-Content-Type-Options", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("X-FRAME-OPTIONS", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("X-MS-InvokeApp", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("X-Powered-By", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("X-SharePointHealthScore", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("X-SP-SERVERSTATE", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
	}

	public HttpResponse()
	{
		Headers = new List<string[]>();
	}

	public HttpResponse(System.Web.HttpResponse httpResponse)
	{
		if (httpResponse != null)
		{
			Headers = filter.InitializeHeaders(httpResponse.Headers);
		}
		else
		{
			Headers = new List<string[]>();
		}
	}
}
