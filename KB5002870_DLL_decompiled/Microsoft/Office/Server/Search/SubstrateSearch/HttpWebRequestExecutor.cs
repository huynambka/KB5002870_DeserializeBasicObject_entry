using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class HttpWebRequestExecutor
{
	private LogContext logContext = new LogContext("HttpWebRequestExecutor");

	internal HttpWebResponse ExecuteRequestWithHttpMonitor(AbstractSubstrateSearchRequest request, IAuthProvider authProvider, ScenarioContext context, LogEvent telemetry)
	{
		Exception ex = null;
		AbstractReliabilityMonitor monitor = MonitorFactory.GetMonitor(ScenarioType.HttpWebRequestMonitor, context);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			HttpWebResponse httpWebResponse = ExecuteRequestWithRetry(request, authProvider, context, telemetry);
			if (httpWebResponse != null)
			{
				telemetry.HttpResponseCode = httpWebResponse.StatusCode.ToString();
			}
			HttpUtilities.ExtractCommonHeadersAndUpdateTelemetry(httpWebResponse, telemetry);
			return httpWebResponse;
		}
		catch (Exception ex2)
		{
			ex = ex2;
			throw ExceptionHelper.GetSubstrateSearchExceptionAndUpdateTelemetry(ex2, telemetry);
		}
		finally
		{
			stopwatch.Stop();
			telemetry.HttpLatency = stopwatch.ElapsedMilliseconds;
			if (ex == null)
			{
				monitor.Success(telemetry);
			}
			else
			{
				monitor.Failure(telemetry, ex);
			}
			monitor.LogEvent();
		}
	}

	internal HttpWebResponse ExecuteRequest(AbstractSubstrateSearchRequest request, IAuthProvider authProvider, ScenarioContext context, LogEvent telemetry)
	{
		HttpWebRequest httpWebRequest = request.CreateHttpWebRequest();
		try
		{
			authProvider?.SetAuthorizationTokens(httpWebRequest, telemetry);
			return ExecuteRequestInternal(httpWebRequest, request.GetContentPayload(), telemetry);
		}
		finally
		{
			authProvider.GetAuthenticationTime(httpWebRequest, context, telemetry);
		}
	}

	internal HttpWebResponse ExecuteRequest(HttpWebRequest httpWebRequest, byte[] content, LogEvent telemetry)
	{
		return ExecuteRequestInternal(httpWebRequest, content, telemetry);
	}

	private HttpWebResponse ExecuteRequestInternal(HttpWebRequest httpWebRequest, byte[] content, LogEvent telemetry)
	{
		if (httpWebRequest.Method != "GET")
		{
			ULS.SendTraceTag(25041052u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Writing HttpWebRequest.", new object[0]));
			WriteRequest(httpWebRequest, content, telemetry);
		}
		ULS.SendTraceTag(25041053u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Getting HttpWebResponse.", new object[0]));
		return GetResponse(httpWebRequest, telemetry);
	}

	private HttpWebResponse ExecuteRequestWithRetry(AbstractSubstrateSearchRequest request, IAuthProvider authProvider, ScenarioContext context, LogEvent telemetry)
	{
		Exception ex = null;
		int num = 3;
		long num2 = 0L;
		bool flag = false;
		int num3 = 0;
		Stopwatch stopwatch = new Stopwatch();
		do
		{
			num3++;
			flag = false;
			stopwatch.Start();
			try
			{
				ULS.SendTraceTag(25041054u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Attempt : {0}, Invoking ExecuteRequest().", new object[1] { num3 }));
				return ExecuteRequest(request, authProvider, context, telemetry);
			}
			catch (Exception ex2)
			{
				ex = ex2;
				if (ex2 is SocketException || ex2 is IOException)
				{
					ULS.SendTraceTag(25041055u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, logContext.Format("Attempt : {0}, {1} occurred on ExecuteRequest. Message : {2}, Stack : {3}.", new object[4]
					{
						num3,
						ex2.GetType(),
						ex2.Message,
						ex2.ToString()
					}));
					flag = true;
					continue;
				}
				if (ex2 is WebException)
				{
					WebException ex3 = ex2 as WebException;
					ULS.SendTraceTag(25041056u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, logContext.Format("Attempt : {0}, WebException occurred on ExecuteRequest. Code : {1}, Message : {2}, Stack : {3}.", new object[4]
					{
						num3,
						ex3.Status,
						ex3.Message,
						ex3.ToString()
					}));
					flag = IsRetriableWebException(ex3.Status);
					continue;
				}
				throw Extensions.PreserveStackTrace(ex);
			}
			finally
			{
				stopwatch.Stop();
				num2 += stopwatch.ElapsedMilliseconds;
				telemetry.HttpLatency = stopwatch.ElapsedMilliseconds;
				telemetry.HttpRetryIntervals = stopwatch.ElapsedMilliseconds.ToString();
				telemetry.HttpRetryCount = num3;
				telemetry.HttpLatencyIncludingRetries = num2;
				stopwatch.Reset();
			}
		}
		while (flag && num3 <= num && num2 < 6000);
		throw Extensions.PreserveStackTrace(ex);
	}

	private HttpWebResponse GetResponse(HttpWebRequest httpWebRequest, LogEvent telemetry)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			WebResponse response = httpWebRequest.GetResponse();
			HttpWebResponse httpWebResponse = TryGetHttpWebResponseOrThrow(response);
			telemetry.HttpResponseSize = httpWebResponse.ContentLength;
			return httpWebResponse;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25041057u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, logContext.Format("Exception occurred when getting the HttpWebResponse. Type : {0}, Exception : {1}", new object[2]
			{
				ex.GetType(),
				ex.ToString()
			}));
			telemetry.HttpExceptionType = ex.GetType().ToString();
			if (ex is WebException)
			{
				WebException ex2 = ex as WebException;
				telemetry.HttpWebExceptionErrorDetail = ex2.Status.ToString();
			}
			throw Extensions.PreserveStackTrace(ex);
		}
		finally
		{
			stopwatch.Stop();
			telemetry.HttpResponseLatency = stopwatch.ElapsedMilliseconds;
		}
	}

	private void WriteRequest(HttpWebRequest httpWebRequest, byte[] content, LogEvent telemetry)
	{
		httpWebRequest.ContentLength = content.Length;
		telemetry.HttpRequestSize = content.Length;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			using Stream stream = httpWebRequest.GetRequestStream();
			stream.Write(content, 0, content.Length);
		}
		catch (Exception ex)
		{
			telemetry.HttpExceptionType = ex.GetType().ToString();
			ULS.SendTraceTag(25041058u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, logContext.Format("Exception occurred when writing request. Uri : {0}, Exception : {1}", new object[2]
			{
				httpWebRequest.RequestUri,
				ex.ToString()
			}));
			throw Extensions.PreserveStackTrace(ex);
		}
		finally
		{
			stopwatch.Stop();
			telemetry.HttpRequestWriteLatency = stopwatch.ElapsedMilliseconds;
		}
	}

	private HttpWebResponse TryGetHttpWebResponseOrThrow(WebResponse webResponse)
	{
		if (!(webResponse is HttpWebResponse result))
		{
			ULS.SendTraceTag(25041059u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, logContext.Format("The WebResponse is not a HttpWebResponse.", new object[0]));
			throw new InvalidOperationException("The WebResponse is not a HttpWebResponse.");
		}
		return result;
	}

	private static bool IsRetriableWebException(WebExceptionStatus status)
	{
		switch (status)
		{
		case WebExceptionStatus.NameResolutionFailure:
		case WebExceptionStatus.ConnectFailure:
		case WebExceptionStatus.ReceiveFailure:
		case WebExceptionStatus.SendFailure:
		case WebExceptionStatus.PipelineFailure:
		case WebExceptionStatus.RequestCanceled:
		case WebExceptionStatus.ConnectionClosed:
		case WebExceptionStatus.ServerProtocolViolation:
		case WebExceptionStatus.KeepAliveFailure:
		case WebExceptionStatus.UnknownError:
			return true;
		default:
			return false;
		}
	}
}
