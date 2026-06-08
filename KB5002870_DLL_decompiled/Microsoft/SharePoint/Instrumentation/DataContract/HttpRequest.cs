using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Web;
using Microsoft.SharePoint.Instrumentation.Utilities;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "HttpRequest", Namespace = "System.Web")]
internal class HttpRequest
{
	private static HeaderFilter filter;

	[DataMember(Name = "Headers")]
	public List<string[]> Headers { get; set; }

	static HttpRequest()
	{
		filter = new HeaderFilter();
		filter.Add("Accept", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Accept-Encoding", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Accept-Language", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("APPDOMAINID_", HeaderMatchingFlag.Prefix, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Authorization", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Connection", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Content-Length", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Content-Type", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Cookie", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("DNT", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Host", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("If-Modified-Since", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("If-None-Match", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("Referer", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("SPAUTHMODE_", HeaderMatchingFlag.Prefix, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("SPCONTENT_", HeaderMatchingFlag.Prefix, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("SPIisTimeStamp", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("User-Agent", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("VTI_REQUEST_METHOD", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
		filter.Add("VTI_SCRIPT_NAME", HeaderMatchingFlag.ExactMatch, isPii: false, HeaderLoggingLevel.NoLogging);
	}

	public HttpRequest()
	{
		Headers = new List<string[]>();
	}

	public HttpRequest(System.Web.HttpRequest httpRequest)
	{
		if (httpRequest != null)
		{
			Headers = filter.InitializeHeaders(httpRequest.Headers);
		}
		else
		{
			Headers = new List<string[]>();
		}
	}
}
