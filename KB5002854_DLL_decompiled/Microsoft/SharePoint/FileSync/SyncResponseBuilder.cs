using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class SyncResponseBuilder : SyncResponseBuilderBase<string>
{
	protected HttpStatusCode StatusCode { get; set; }

	protected NameValueCollection ResponseHeaders { get; set; }

	internal SyncResponseBuilder()
	{
		StatusCode = HttpStatusCode.OK;
		ResponseHeaders = null;
	}

	internal SyncResponseBuilder(HttpStatusCode statusCode)
	{
		StatusCode = statusCode;
		ResponseHeaders = null;
	}

	internal SyncResponseBuilder(HttpStatusCode statusCode, NameValueCollection responseHeaders)
	{
		StatusCode = statusCode;
		ResponseHeaders = responseHeaders;
	}

	protected override HttpStatusCode GetHttpStatusCode(string responseData)
	{
		return StatusCode;
	}

	protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, string responseData)
	{
		return ResponseHeaders;
	}

	protected override Stream GetResponseContentStream(string responseData)
	{
		Stream result = null;
		if (responseData != null)
		{
			result = SyncUtils.GetMemoryStream(responseData);
		}
		return result;
	}

	protected override string GetContentType()
	{
		return "Text/Plain";
	}
}
