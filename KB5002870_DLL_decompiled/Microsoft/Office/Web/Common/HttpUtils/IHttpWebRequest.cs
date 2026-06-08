using System;
using System.Net;

namespace Microsoft.Office.Web.Common.HttpUtils;

public interface IHttpWebRequest : IWebRequest
{
	bool AllowAutoRedirect { get; set; }

	bool AllowWriteStreamBuffering { get; set; }

	bool AllowReadStreamBuffering { get; set; }

	bool KeepAlive { get; set; }

	bool Pipelined { get; set; }

	bool SendChunked { get; set; }

	int MaximumResponseHeadersLength { get; set; }

	int ReadWriteTimeout { get; set; }

	int ContinueTimeout { get; set; }

	string Host { get; set; }

	int MaximumAutomaticRedirections { get; set; }

	Version ProtocolVersion { get; set; }

	string MediaType { get; set; }

	string TransferEncoding { get; set; }

	string Connection { get; set; }

	string Accept { get; set; }

	string Referer { get; set; }

	string UserAgent { get; set; }

	string Expect { get; set; }

	DateTime IfModifiedSince { get; set; }

	DateTime Date { get; set; }

	ServicePoint ServicePoint { get; }
}
