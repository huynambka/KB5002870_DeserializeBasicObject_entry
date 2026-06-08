using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class HttpRequestLogger : ARequestLogger
{
	private static Lazy<HttpRequestLogger> _instance = new Lazy<HttpRequestLogger>(() => new HttpRequestLogger());

	protected override string Protocol => "Host-Http";

	public static HttpRequestLogger Instance => _instance.Value;

	private HttpRequestLogger()
	{
	}

	public void LogRequestIfNeeded(string extraInfo, string requestData, NameValueCollection requestHeaders, DateTime startedUtc, string url, string httpMethod, string sessionId, ref Guid token)
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			using StreamWriter streamWriter = new StreamWriter(memoryStream);
			if (requestData != null)
			{
				streamWriter.Write(requestData);
			}
			streamWriter.Flush();
			LogRequestIfNeeded(extraInfo, memoryStream, requestHeaders, startedUtc, url, httpMethod, sessionId, ref token);
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			ExceptionReporting.ReportExceptionTag(4034625u, (LogCategory)670, ex, "");
		}
	}

	public void LogRequestIfNeeded(string extraInfo, Stream requestStream, NameValueCollection requestHeaders, DateTime startedUtc, string url, string httpMethod, string sessionId, ref Guid token)
	{
		if (!CanLog(isRequest: true, extraInfo, sessionId, ref token))
		{
			return;
		}
		try
		{
			if (GetPaths(extraInfo, startedUtc, sessionId, token, out var _, out var requestFilename, out var _))
			{
				List<string> preHeaders = PreHeadersRequest(httpMethod, url);
				LogToDisk(requestStream, requestHeaders, requestFilename, preHeaders, requestStream?.Length ?? 0, requestStream != null);
			}
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			ExceptionReporting.ReportExceptionTag(4034626u, (LogCategory)670, ex, "");
		}
	}

	public void LogResponseIfNeeded(string extraInfo, string responseData, NameValueCollection responseHeaders, DateTime startedUtc, HttpStatusCode status, string sessionId, Guid token)
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			using StreamWriter streamWriter = new StreamWriter(memoryStream);
			if (responseData != null)
			{
				streamWriter.Write(responseData);
			}
			streamWriter.Flush();
			LogResponseIfNeeded(extraInfo, memoryStream, responseHeaders, startedUtc, status, sessionId, token);
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			ExceptionReporting.ReportExceptionTag(4034627u, (LogCategory)670, ex, "");
		}
	}

	public void LogResponseIfNeeded(string extraInfo, Stream responseStream, NameValueCollection responseHeaders, DateTime startedUtc, HttpStatusCode status, string sessionId, Guid token)
	{
		if (!CanLog(isRequest: false, extraInfo, sessionId, ref token))
		{
			return;
		}
		try
		{
			if (GetPaths(extraInfo, startedUtc, sessionId, token, out var directory, out var requestFilename, out var responseFilename))
			{
				List<string> preHeaders = PreHeadersResponse(status);
				LogToDisk(responseStream, responseHeaders, responseFilename, preHeaders, 0L);
				CreateSazFile(directory, requestFilename, responseFilename, startedUtc, status);
			}
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			ExceptionReporting.ReportExceptionTag(4034628u, (LogCategory)670, ex, "");
		}
	}
}
