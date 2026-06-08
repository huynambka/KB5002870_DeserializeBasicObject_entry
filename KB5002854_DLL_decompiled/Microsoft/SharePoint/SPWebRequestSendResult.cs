using System;
using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint;

internal class SPWebRequestSendResult
{
	public bool RequestSucceeded { get; set; }

	public HttpStatusCode ResponseStatus { get; set; }

	public NameValueCollection ResponseHeaders { get; set; }

	public WebException WebException { get; set; }

	public Exception GenericException { get; set; }

	public TimeSpan ServerResponseTime { get; set; }

	public TimeSpan LatencySinceEnqueue { get; set; }
}
