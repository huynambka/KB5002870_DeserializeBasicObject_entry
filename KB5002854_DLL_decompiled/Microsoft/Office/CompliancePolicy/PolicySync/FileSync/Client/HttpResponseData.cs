using System;
using System.Net;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

public class HttpResponseData : IHttpResponseData
{
	public DateTime StartTimeUtc { get; set; }

	public DateTime EndTimeUtc { get; set; }

	public HttpStatusCode Status { get; set; }

	public Uri SyncSvcUrl { get; set; }

	public string ResponseHeaders { get; set; }

	public string ReasonPhrase { get; set; }

	public string ResponseContent { get; set; }

	public Exception FileSyncException { get; set; }

	public static bool ShouldRetry(HttpResponseData fileSyncWSResponse)
	{
		if (fileSyncWSResponse.FileSyncException != null && fileSyncWSResponse.FileSyncException is WebException)
		{
			return true;
		}
		if (fileSyncWSResponse.FileSyncException == null)
		{
			switch (fileSyncWSResponse.Status)
			{
			case HttpStatusCode.NoContent:
			case HttpStatusCode.BadRequest:
			case HttpStatusCode.Unauthorized:
			case HttpStatusCode.Forbidden:
			case HttpStatusCode.NotFound:
			case HttpStatusCode.InternalServerError:
				return true;
			}
		}
		return false;
	}
}
