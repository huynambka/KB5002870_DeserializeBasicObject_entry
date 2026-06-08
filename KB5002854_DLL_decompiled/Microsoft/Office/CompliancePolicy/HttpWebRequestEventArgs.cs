using System;
using System.Net;

namespace Microsoft.Office.CompliancePolicy;

internal class HttpWebRequestEventArgs : EventArgs
{
	public HttpWebRequest Request { get; private set; }

	public HttpWebRequestEventArgs(HttpWebRequest request)
	{
		Request = request;
	}
}
