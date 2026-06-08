using System;
using System.Collections.Specialized;
using System.Net;

namespace Microsoft.Office.Web.Common;

public class HttpRequestAsyncResult
{
	public NameValueCollection ResponseHeaders;

	public int BytesRead;

	public int BytesWritten;

	public HttpStatusCode StatusCode;

	public string Url;

	public HttpRequestAsyncLogPrefix LogPrefix;

	public bool TimedOut;

	public IPAddress RemoteAddress;

	public DateTime StartedUtc;

	public long StartedStopwatchTick;

	public long RequestDurationMs;

	public readonly string RequestId;

	internal HttpRequestAsyncResult(string url, HttpRequestAsyncLogPrefix logPrefix)
	{
		RequestId = Guid.NewGuid().ToString("D");
		ResponseHeaders = new NameValueCollection();
		BytesRead = 0;
		BytesWritten = 0;
		StatusCode = HttpStatusCode.Unused;
		Url = url;
		LogPrefix = logPrefix;
		TimedOut = false;
		StartedUtc = DateTime.MinValue;
		StartedStopwatchTick = 0L;
		RequestDurationMs = -1L;
	}
}
