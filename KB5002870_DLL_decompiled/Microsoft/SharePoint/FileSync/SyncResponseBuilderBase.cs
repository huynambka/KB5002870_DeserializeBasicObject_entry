using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal abstract class SyncResponseBuilderBase<T> : ISyncResponseBuilder<T>
{
	protected T ResponseData { get; private set; }

	public SyncResponseContext BuildResponse(T responseData)
	{
		ResponseData = responseData;
		HttpStatusCode httpStatusCode = GetHttpStatusCode(responseData);
		NameValueCollection responseHeaders = GetResponseHeaders(httpStatusCode, responseData);
		Stream responseContentStream = GetResponseContentStream(responseData);
		string contentType = GetContentType();
		return new SyncResponseContext(httpStatusCode, responseHeaders, contentType, responseContentStream);
	}

	protected abstract Stream GetResponseContentStream(T responseData);

	protected abstract string GetContentType();

	protected virtual HttpStatusCode GetHttpStatusCode(T responseData)
	{
		return HttpStatusCode.OK;
	}

	protected virtual NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, T responseData)
	{
		return null;
	}
}
