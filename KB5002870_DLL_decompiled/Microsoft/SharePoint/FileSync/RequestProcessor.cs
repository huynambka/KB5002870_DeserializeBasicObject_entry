using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class RequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.None;

	private HttpStatusCode StatusCode { get; set; }

	private NameValueCollection ResponseHeaders { get; set; }

	private string Message { get; set; }

	internal RequestProcessor(HttpStatusCode statusCode)
	{
		StatusCode = statusCode;
		ResponseHeaders = null;
		Message = null;
	}

	internal RequestProcessor(HttpStatusCode statusCode, string message)
	{
		StatusCode = statusCode;
		ResponseHeaders = null;
		Message = message;
	}

	internal RequestProcessor(HttpStatusCode statusCode, NameValueCollection responseHeaders)
	{
		StatusCode = statusCode;
		ResponseHeaders = responseHeaders;
		Message = null;
	}

	internal RequestProcessor(HttpStatusCode statusCode, NameValueCollection responseHeaders, string message)
	{
		StatusCode = statusCode;
		ResponseHeaders = responseHeaders;
		Message = message;
	}

	protected override SyncContext GetSyncDataRetriever()
	{
		return null;
	}

	protected override SyncResponseContext ProcessSyncRequest()
	{
		SyncResponseBuilder syncResponseBuilder = new SyncResponseBuilder(StatusCode, ResponseHeaders);
		return syncResponseBuilder.BuildResponse(Message);
	}
}
