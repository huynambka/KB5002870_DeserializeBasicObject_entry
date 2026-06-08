using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class SyncResponseContext
{
	public SyncApiTelemetry ApiTelemetry { get; set; }

	public HttpStatusCode StatusCode { get; private set; }

	public NameValueCollection Headers { get; private set; }

	public string ContentType { get; private set; }

	public Stream ContentStream { get; private set; }

	public SyncResponseContext(HttpStatusCode statusCode, NameValueCollection headers = null, string contentType = null, Stream contentStream = null)
	{
		StatusCode = statusCode;
		Headers = ((headers == null) ? new NameValueCollection() : headers);
		ContentType = contentType;
		ContentStream = contentStream;
	}
}
