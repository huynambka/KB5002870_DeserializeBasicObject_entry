using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MicroService.Internal;

internal static class MediaTAServiceManager
{
	private const string DefaultServiceHostUrl = "https://media.cloudapp.net";

	internal const string MediaTAServiceName = "media";

	private const int MAX_WorkItemInAnalysisQueue = 100;

	private const int MAX_AllowedOutgoingRequests = 10;

	private const int MAX_SendingWebRequestRetries = 3;

	private static int s_outgoingRequestCount = 0;

	private static ConcurrentQueue<SPMediaAnalysisRequestItem> s_mediaAnalysisQueue = new ConcurrentQueue<SPMediaAnalysisRequestItem>();

	private static readonly List<HttpStatusCode> SuccessStatusCodes = new List<HttpStatusCode>
	{
		HttpStatusCode.OK,
		HttpStatusCode.NoContent,
		HttpStatusCode.Accepted
	};

	internal static string MediaTAServiceHostUrl => GetMediaTAServiceHostUrl();

	internal static string MediaTAServiceHostUrlSecondary => GetMediaTAServiceHostUrl(primary: false);

	internal static string GetMediaTAServiceHostUrl(bool primary = true)
	{
		try
		{
			List<string> serviceEndpointUrlWithCookie = MicroServiceUtilities.GetServiceEndpointUrlWithCookie("media");
			if (serviceEndpointUrlWithCookie == null || serviceEndpointUrlWithCookie.Count == 0)
			{
				ULS.SendTraceTag(19949317u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "No media service host url was returned, use the default one");
				return "https://media.cloudapp.net";
			}
			string text = serviceEndpointUrlWithCookie[0];
			if (!primary)
			{
				text = ((serviceEndpointUrlWithCookie.Count > 1) ? serviceEndpointUrlWithCookie[1] : string.Empty);
			}
			ULS.SendTraceTag(21837007u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTA service host url [primary: {0}] : {1}", primary, text);
			return text;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18425478u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Failed to get media service host Url: {0}", ex);
			return "https://media.cloudapp.net";
		}
	}

	internal static void SendAnalysisRequest(SPMediaAnalysisDataContract dataContract, ICredentials credential, int retryCount = 3)
	{
		SPMediaAnalysisRequestItem sPMediaAnalysisRequestItem = new SPMediaAnalysisRequestItem(dataContract, credential);
		int num = 1;
		do
		{
			try
			{
				ULS.SendTraceTag(22595286u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTAServiceManager_SendAnalysisRequest: Creating web request to mediaTA service [CurrentRetry={0}]", num);
				WebRequest request = sPMediaAnalysisRequestItem.CreateMediaAnalysisWebRequest(isTimerJob: true);
				SendWebRequest(request);
				ULS.SendTraceTag(22595287u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTAServiceManager_SendAnalysisRequest: Suceeded in sending the current media analysis request.[CurrentRetry={0}])", num);
				break;
			}
			catch (WebException ex)
			{
				if (!ShouldRetrySendingRequest(ex) || num >= retryCount)
				{
					ULS.SendTraceTag(22595288u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendAnalysisRequest: WebException occurred when sending media analysis request [CurrentRetry={0}]: {1}", num, ex.ToString());
					throw;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22595289u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendAnalysisRequest: Unexpected exception occurred when sending media analysis request [CurrentRetry={0}]: {1}", num, ex2.ToString());
				throw;
			}
		}
		while (num++ < retryCount);
	}

	internal static void AddAnalysisRequestToQueue(SPMediaAnalysisDataContract dataContract, ICredentials credential)
	{
		int count = s_mediaAnalysisQueue.Count;
		if (s_mediaAnalysisQueue.Count >= 100)
		{
			ULS.SendTraceTag(20714642u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_AddRequestQueue: analysis queue has reached the Max count, dropping the current item: {0}", count);
		}
		else
		{
			s_mediaAnalysisQueue.Enqueue(new SPMediaAnalysisRequestItem(dataContract, credential));
			TrySendMediaAnalysisRequest();
		}
	}

	private static void TrySendMediaAnalysisRequest()
	{
		if (s_outgoingRequestCount < 10)
		{
			if (!s_mediaAnalysisQueue.TryDequeue(out var requestItem) || requestItem == null)
			{
				return;
			}
			ULS.SendTraceTag(20714643u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTAServiceManager_TrySendRequest: Creating web request: queue.count = {0}, outgoing request.count={1}", s_mediaAnalysisQueue.Count, s_outgoingRequestCount);
			Guid _correlationId = ULS.CorrelationGet();
			Task.Run(delegate
			{
				try
				{
					ULS.CorrelationStart(_correlationId);
					ULS.SendTraceTag(20714644u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "MediaTAServiceManager_TrySendRequest_TaskRun: start to create media analysis request");
					Interlocked.Increment(ref s_outgoingRequestCount);
					WebRequest request = requestItem.CreateMediaAnalysisWebRequest();
					SendWebRequest(request);
					ULS.SendTraceTag(20714645u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "MediaTAServiceManager_TrySendRequest_TaskRun: End of sending the current media analysis request successfully");
					if (s_outgoingRequestCount < 10)
					{
						TrySendMediaAnalysisRequest();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20714646u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_TrySendRequest_TaskRun: Failed to send media analysis request: {0}", ex.ToString());
				}
				finally
				{
					Interlocked.Decrement(ref s_outgoingRequestCount);
					ULS.CorrelationEnd();
				}
			});
		}
		else
		{
			ULS.SendTraceTag(20714647u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "MediaTAServiceManager_TrySendRequest: Outgoing request has reached the maximum");
		}
	}

	private static void SendWebRequest(WebRequest request)
	{
		if (request == null)
		{
			ULS.SendTraceTag(20714648u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest: request is null");
			return;
		}
		string text = string.Empty;
		_ = string.Empty;
		using (new SPMonitoredScope("MediaTAServiceManager_SendWebRequest", TraceSeverity.Medium))
		{
			try
			{
				using HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse();
				HttpStatusCode statusCode = httpWebResponse.StatusCode;
				statusCode.ToString();
				if (!SuccessStatusCodes.Contains(statusCode))
				{
					using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
					{
						text = streamReader.ReadToEnd().Trim();
						ULS.SendTraceTag(20714649u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest failed: Status={0}; Message={1}", statusCode, text);
						return;
					}
				}
				text = "Success";
				ULS.SendTraceTag(20714650u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTAServiceManager_SendWebRequest succeeded: Status={0}", statusCode);
			}
			catch (Exception ex)
			{
				if (ex is WebException ex2)
				{
					if (ex2.Response != null)
					{
						if (ex2.Response is HttpWebResponse { StatusCode: var statusCode2 } httpWebResponse2)
						{
							statusCode2.ToString();
							using StreamReader streamReader2 = new StreamReader(httpWebResponse2.GetResponseStream());
							text = streamReader2.ReadToEnd().Trim();
							WebHeaderCollection headers = httpWebResponse2.Headers;
							StringBuilder stringBuilder = new StringBuilder("[Response Headers] ");
							string[] allKeys = headers.AllKeys;
							foreach (string text2 in allKeys)
							{
								stringBuilder.AppendFormat("{0}: {1}", text2, headers[text2]);
							}
							text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
							{
								text,
								stringBuilder.ToString()
							});
							ULS.SendTraceTag(20714651u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest: WebException was thrown: Status={0}; StatusCode={1}; Message={2}; ", statusCode2, (int)statusCode2, text);
						}
						else
						{
							text = "WebException.Response is not an HttpWebResponse";
							ULS.SendTraceTag(20714652u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest: {0}", text);
						}
					}
					else
					{
						ex2.Status.ToString();
						text = ex2.ToString();
						ULS.SendTraceTag(20714653u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest WebException with no response was thrown: Status={0}; Message={1}", ex2.Status, text);
					}
				}
				else
				{
					_ = ex.GetType().Name;
					text = ex.ToString();
					ULS.SendTraceTag(20714654u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest Exception was thrown: {0}", text);
				}
				text = string.Format(CultureInfo.InvariantCulture, "Request: {0}. ErrorInfo: {1}", new object[2]
				{
					request.RequestUri.OriginalString,
					text
				});
				throw;
			}
		}
	}

	private static bool ShouldRetrySendingRequest(WebException webEx)
	{
		if (webEx == null)
		{
			return true;
		}
		if (webEx.Response != null)
		{
			HttpStatusCode statusCode = ((HttpWebResponse)webEx.Response).StatusCode;
			if (statusCode == HttpStatusCode.RequestTimeout || statusCode == HttpStatusCode.ServiceUnavailable)
			{
				return true;
			}
		}
		else if (webEx.Status == WebExceptionStatus.Timeout || webEx.Status == WebExceptionStatus.KeepAliveFailure || webEx.Status == WebExceptionStatus.ConnectFailure || webEx.Status == WebExceptionStatus.ReceiveFailure || webEx.Status == WebExceptionStatus.SendFailure)
		{
			return true;
		}
		return false;
	}
}
