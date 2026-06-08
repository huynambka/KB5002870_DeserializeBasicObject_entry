using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class TemplateServiceHttpRequestor : BaseTemplateServiceRequestor
{
	private static string ProxyUrl => Config.GetClusterSpecificValueWithFallback<string>("OpenFromUrlProxy", null);

	private static int MaxResponseSizeInBytes => checked(1024 * Config.GetValue("TemplateServiceMaxResponseSizeInKB", 8192));

	public TemplateServiceHttpRequestor()
		: base(null)
	{
	}

	public TemplateServiceHttpRequestor(HttpContextBase context)
		: base(context)
	{
		base.BlankTemplateRootPath = ((context != null) ? context.Server.MapPath("") : HttpRuntime.AppDomainAppPath);
	}

	public TemplateServiceHttpRequestor(bool enableRequestLogging, string sessionId, string blankTemplateRootPath = null)
		: base(enableRequestLogging, sessionId)
	{
		base.BlankTemplateRootPath = blankTemplateRootPath ?? HttpRuntime.AppDomainAppPath;
	}

	public override string GetTemplateServiceBaseUrl()
	{
		return Config.GetClusterSpecificValueWithFallback<string>("OmexTemplateServiceBaseUrl", null);
	}

	public override string GetAddinTemplateServiceBaseUrl()
	{
		return Config.GetClusterSpecificValueWithFallback<string>("OmexBaseHost", null);
	}

	public override async Task<MemoryStream> OpenResponseStreamFromUrlAsync(string url, string accept, string userAgent, int timeoutInMs, HttpRequestPerfTrackers perfTrackers, string operationName, Guid correlationGuid)
	{
		if (string.IsNullOrEmpty(accept))
		{
			accept = "*/*";
		}
		if (string.IsNullOrEmpty(url) || !Uri.TryCreate(url, UriKind.RelativeOrAbsolute, out var _))
		{
			Log.TraceTag(4028372u, (LogCategory)438, Log.Level.Error, "TemplateServiceHttpRequestor.OpenResponseStreamFromUrlAsync: Invalid URL passed [Url: {0}, Accept: {1}, TimeoutInMs: {2}, OperationName: {3}]", url, accept, timeoutInMs, operationName);
			return null;
		}
		Log.TraceTag(4028373u, (LogCategory)438, Log.Level.Info, "TemplateServiceHttpRequestor.OpenResponseStreamFromUrlAsync called [Url: {0}, Accept: {1}, TimeoutInMs: {2}, OperationName: {3}]", url, accept, timeoutInMs, operationName);
		MemoryStream memoryStream = TemplateServiceCache.Open(url, accept);
		if (memoryStream != null)
		{
			return memoryStream;
		}
		DateTime startTime = DateTime.UtcNow;
		Stopwatch sw = Stopwatch.StartNew();
		int maxTries = 2;
		checked
		{
			for (int currentTry = 1; currentTry <= maxTries; currentTry++)
			{
				int iterationTimeoutInMs = timeoutInMs * currentTry;
				try
				{
					MemoryStream responseStream;
					using HttpRequestAsync httpAsync = CreateHttpRequestAsync(url, accept, userAgent, iterationTimeoutInMs, perfTrackers, operationName, correlationGuid, out responseStream);
					HttpRequestAsyncResult httpRequestAsyncResult = await httpAsync.StartAsTask(null);
					PerfLogger.TraceOperation(Log.Level.Info, operationName, httpRequestAsyncResult.StatusCode == HttpStatusCode.OK, null, startTime, sw.ElapsedMilliseconds, httpRequestAsyncResult.BytesRead, string.Format(CultureInfo.InvariantCulture, "StatusCode: {0}, Url: {1}, Accept: {2}", new object[3] { httpRequestAsyncResult.StatusCode, url, accept }));
					if (httpRequestAsyncResult.StatusCode != HttpStatusCode.OK)
					{
						Log.TraceTag(3764879u, (LogCategory)438, Log.Level.Error, "TemplateServiceHttpRequestor.OpenResponseStreamFromUrlAsync: HTTP request failed [result.StatusCode: {0}, Url: {1}, OperationName: {2}]", httpRequestAsyncResult.StatusCode, url, operationName);
						throw new FileUnknownException("TemplateServiceHttpRequestor.OpenResponseStreamFromUrlAsync: HTTP request failed");
					}
					if (httpRequestAsyncResult.BytesRead >= MaxResponseSizeInBytes)
					{
						Log.TraceTag(3764880u, (LogCategory)438, Log.Level.Error, "TemplateServiceHttpRequestor.OpenResponseStreamFromUrlAsync: HTTP response size too large [MaxResponseSizeInBytes: {0}, result.BytesRead: {1}, Url: {2}, OperationName: {3}]", MaxResponseSizeInBytes, httpRequestAsyncResult.BytesRead, url, operationName);
						throw new FileUnknownException("TemplateServiceHttpRequestor.OpenResponseStreamFromUrlAsync: HTTP response too large");
					}
					responseStream.Seek(0L, SeekOrigin.Begin);
					responseStream.SetLength(httpRequestAsyncResult.BytesRead);
					if (accept == "application/xml" || accept == "application/json")
					{
						TemplateServiceCache.Set(responseStream.ToArray(), url, accept);
					}
					else
					{
						Log.TraceTag(4028374u, (LogCategory)438, Log.Level.Info, "TemplateServiceHttpRequestor.OpenResponseStreamFromUrlAsync: Not caching result because it is not XML or JSON [Url: {0}, Accept: {1}, OperationName: {2}]", url, accept, operationName);
					}
					return responseStream;
				}
				catch (HttpRequestAsyncException ex)
				{
					bool flag = currentTry == maxTries;
					Log.TraceTag(4772617u, (LogCategory)438, flag ? Log.Level.Error : Log.Level.Warning, "TemplateServiceHttpRequestor.OpenResponseStreamFromUrlAsync: HTTP request async exception [Attempt {0} of {1}, IterationTimeoutInMs: {2}, Url: {3}, OperationName: {4}, Exception: {5}]", currentTry, maxTries, iterationTimeoutInMs, url, operationName, ex.ToString());
					if (flag)
					{
						throw;
					}
				}
			}
			return null;
		}
	}

	private static HttpRequestAsync CreateHttpRequestAsync(string requestUrl, string accept, string userAgent, int timeoutInMs, HttpRequestPerfTrackers perfTrackers, string operationName, Guid correlationGuid, out MemoryStream responseStream)
	{
		byte[] buffer = new byte[MaxResponseSizeInBytes];
		responseStream = new MemoryStream(buffer);
		HttpRequestAsync httpRequestAsync = null;
		try
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection["X-CorrelationId"] = correlationGuid.ToString();
			nameValueCollection["X-UserSessionId"] = perfTrackers.UserSessionId;
			httpRequestAsync = new HttpRequestAsync(requestUrl, "GET", new HttpRequestAsyncLogPrefix(HttpRequestCaller.TemplateService, operationName), perfTrackers, null, null, null, nameValueCollection, userAgent, null, 0, responseStream, MaxResponseSizeInBytes, timeoutInMs);
			httpRequestAsync.Accept = accept;
			if (!string.IsNullOrEmpty(ProxyUrl))
			{
				httpRequestAsync.Proxy = new WebProxy(ProxyUrl);
				Log.TraceTag(3764881u, (LogCategory)438, Log.Level.Info, "TemplateServiceHttpRequestor.CreateHttpRequestAsync: Template request is using proxy [ProxyUrl: {0}]", ProxyUrl);
			}
		}
		catch (Exception ex)
		{
			if (httpRequestAsync != null)
			{
				httpRequestAsync.Dispose();
				httpRequestAsync = null;
			}
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			Log.TraceTag(3764882u, (LogCategory)438, Log.Level.Error, "TemplateServiceHttpRequestor.CreateHttpRequestAsync: Exception creating HttpRequestAsync object [Exception: {0}]", ex.ToString());
		}
		return httpRequestAsync;
	}
}
