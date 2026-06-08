using System.Net;

namespace Microsoft.Office.CompliancePolicy;

internal class HttpWebResponseEventArgs : HttpWebRequestEventArgs
{
	public HttpWebResponse Response { get; set; }

	public HttpWebResponseEventArgs(HttpWebRequest request, HttpWebResponse response)
		: base(request)
	{
		Response = response;
	}
}
