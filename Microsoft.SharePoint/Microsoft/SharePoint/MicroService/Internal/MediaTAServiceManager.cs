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

namespace Microsoft.SharePoint.MicroService.Internal
{
	// Token: 0x02001D0F RID: 7439
	internal static class MediaTAServiceManager
	{
		// Token: 0x17005950 RID: 22864
		// (get) Token: 0x06012643 RID: 75331 RVA: 0x0070E758 File Offset: 0x0070C958
		internal static string MediaTAServiceHostUrl
		{
			get
			{
				return MediaTAServiceManager.GetMediaTAServiceHostUrl(true);
			}
		}

		// Token: 0x17005951 RID: 22865
		// (get) Token: 0x06012644 RID: 75332 RVA: 0x0070E760 File Offset: 0x0070C960
		internal static string MediaTAServiceHostUrlSecondary
		{
			get
			{
				return MediaTAServiceManager.GetMediaTAServiceHostUrl(false);
			}
		}

		// Token: 0x06012645 RID: 75333 RVA: 0x0070E768 File Offset: 0x0070C968
		internal static string GetMediaTAServiceHostUrl(bool primary = true)
		{
			string text;
			try
			{
				List<string> serviceEndpointUrlWithCookie = MicroServiceUtilities.GetServiceEndpointUrlWithCookie("media");
				if (serviceEndpointUrlWithCookie == null || serviceEndpointUrlWithCookie.Count == 0)
				{
					ULS.SendTraceTag(19949317U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "No media service host url was returned, use the default one");
					text = "https://media.cloudapp.net";
				}
				else
				{
					string text2 = serviceEndpointUrlWithCookie[0];
					if (!primary)
					{
						text2 = ((serviceEndpointUrlWithCookie.Count > 1) ? serviceEndpointUrlWithCookie[1] : string.Empty);
					}
					ULS.SendTraceTag(21837007U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTA service host url [primary: {0}] : {1}", new object[] { primary, text2 });
					text = text2;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18425478U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Failed to get media service host Url: {0}", new object[] { ex });
				text = "https://media.cloudapp.net";
			}
			return text;
		}

		// Token: 0x06012646 RID: 75334 RVA: 0x0070E844 File Offset: 0x0070CA44
		internal static void SendAnalysisRequest(SPMediaAnalysisDataContract dataContract, ICredentials credential, int retryCount = 3)
		{
			SPMediaAnalysisRequestItem spmediaAnalysisRequestItem = new SPMediaAnalysisRequestItem(dataContract, credential);
			int num = 1;
			do
			{
				try
				{
					ULS.SendTraceTag(22595286U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTAServiceManager_SendAnalysisRequest: Creating web request to mediaTA service [CurrentRetry={0}]", new object[] { num });
					WebRequest webRequest = spmediaAnalysisRequestItem.CreateMediaAnalysisWebRequest(true);
					MediaTAServiceManager.SendWebRequest(webRequest);
					ULS.SendTraceTag(22595287U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTAServiceManager_SendAnalysisRequest: Suceeded in sending the current media analysis request.[CurrentRetry={0}])", new object[] { num });
					break;
				}
				catch (WebException ex)
				{
					if (!MediaTAServiceManager.ShouldRetrySendingRequest(ex) || num >= retryCount)
					{
						ULS.SendTraceTag(22595288U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendAnalysisRequest: WebException occurred when sending media analysis request [CurrentRetry={0}]: {1}", new object[]
						{
							num,
							ex.ToString()
						});
						throw;
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(22595289U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendAnalysisRequest: Unexpected exception occurred when sending media analysis request [CurrentRetry={0}]: {1}", new object[]
					{
						num,
						ex2.ToString()
					});
					throw;
				}
			}
			while (num++ < retryCount);
		}

		// Token: 0x06012647 RID: 75335 RVA: 0x0070E968 File Offset: 0x0070CB68
		internal static void AddAnalysisRequestToQueue(SPMediaAnalysisDataContract dataContract, ICredentials credential)
		{
			int count = MediaTAServiceManager.s_mediaAnalysisQueue.Count;
			if (MediaTAServiceManager.s_mediaAnalysisQueue.Count >= 100)
			{
				ULS.SendTraceTag(20714642U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_AddRequestQueue: analysis queue has reached the Max count, dropping the current item: {0}", new object[] { count });
				return;
			}
			MediaTAServiceManager.s_mediaAnalysisQueue.Enqueue(new SPMediaAnalysisRequestItem(dataContract, credential));
			MediaTAServiceManager.TrySendMediaAnalysisRequest();
		}

		// Token: 0x06012648 RID: 75336 RVA: 0x0070EAAC File Offset: 0x0070CCAC
		private static void TrySendMediaAnalysisRequest()
		{
			if (MediaTAServiceManager.s_outgoingRequestCount < 10)
			{
				SPMediaAnalysisRequestItem requestItem;
				if (MediaTAServiceManager.s_mediaAnalysisQueue.TryDequeue(out requestItem) && requestItem != null)
				{
					ULS.SendTraceTag(20714643U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTAServiceManager_TrySendRequest: Creating web request: queue.count = {0}, outgoing request.count={1}", new object[]
					{
						MediaTAServiceManager.s_mediaAnalysisQueue.Count,
						MediaTAServiceManager.s_outgoingRequestCount
					});
					Guid _correlationId = ULS.CorrelationGet();
					Task.Run(delegate
					{
						try
						{
							ULS.CorrelationStart(_correlationId);
							ULS.SendTraceTag(20714644U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "MediaTAServiceManager_TrySendRequest_TaskRun: start to create media analysis request");
							Interlocked.Increment(ref MediaTAServiceManager.s_outgoingRequestCount);
							WebRequest webRequest = requestItem.CreateMediaAnalysisWebRequest(false);
							MediaTAServiceManager.SendWebRequest(webRequest);
							ULS.SendTraceTag(20714645U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "MediaTAServiceManager_TrySendRequest_TaskRun: End of sending the current media analysis request successfully");
							if (MediaTAServiceManager.s_outgoingRequestCount < 10)
							{
								MediaTAServiceManager.TrySendMediaAnalysisRequest();
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(20714646U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_TrySendRequest_TaskRun: Failed to send media analysis request: {0}", new object[] { ex.ToString() });
						}
						finally
						{
							Interlocked.Decrement(ref MediaTAServiceManager.s_outgoingRequestCount);
							ULS.CorrelationEnd();
						}
					});
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(20714647U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "MediaTAServiceManager_TrySendRequest: Outgoing request has reached the maximum");
			}
		}

		// Token: 0x06012649 RID: 75337 RVA: 0x0070EB68 File Offset: 0x0070CD68
		private static void SendWebRequest(WebRequest request)
		{
			if (request == null)
			{
				ULS.SendTraceTag(20714648U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest: request is null");
				return;
			}
			string text = string.Empty;
			string empty = string.Empty;
			using (new SPMonitoredScope("MediaTAServiceManager_SendWebRequest", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				try
				{
					using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
					{
						HttpStatusCode statusCode = httpWebResponse.StatusCode;
						statusCode.ToString();
						if (!MediaTAServiceManager.SuccessStatusCodes.Contains(statusCode))
						{
							using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
							{
								text = streamReader.ReadToEnd().Trim();
								ULS.SendTraceTag(20714649U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest failed: Status={0}; Message={1}", new object[] { statusCode, text });
								goto IL_00EC;
							}
						}
						text = "Success";
						ULS.SendTraceTag(20714650U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTAServiceManager_SendWebRequest succeeded: Status={0}", new object[] { statusCode });
						IL_00EC:;
					}
				}
				catch (Exception ex)
				{
					WebException ex2 = ex as WebException;
					if (ex2 != null)
					{
						if (ex2.Response != null)
						{
							HttpWebResponse httpWebResponse2 = ex2.Response as HttpWebResponse;
							if (httpWebResponse2 != null)
							{
								HttpStatusCode statusCode2 = httpWebResponse2.StatusCode;
								statusCode2.ToString();
								using (StreamReader streamReader2 = new StreamReader(httpWebResponse2.GetResponseStream()))
								{
									text = streamReader2.ReadToEnd().Trim();
									WebHeaderCollection headers = httpWebResponse2.Headers;
									StringBuilder stringBuilder = new StringBuilder("[Response Headers] ");
									foreach (string text2 in headers.AllKeys)
									{
										stringBuilder.AppendFormat("{0}: {1}", text2, headers[text2]);
									}
									text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
									{
										text,
										stringBuilder.ToString()
									});
									ULS.SendTraceTag(20714651U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest: WebException was thrown: Status={0}; StatusCode={1}; Message={2}; ", new object[]
									{
										statusCode2,
										(int)statusCode2,
										text
									});
									goto IL_02E2;
								}
							}
							text = "WebException.Response is not an HttpWebResponse";
							ULS.SendTraceTag(20714652U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest: {0}", new object[] { text });
						}
						else
						{
							ex2.Status.ToString();
							text = ex2.ToString();
							ULS.SendTraceTag(20714653U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest WebException with no response was thrown: Status={0}; Message={1}", new object[] { ex2.Status, text });
						}
					}
					else
					{
						string name = ex.GetType().Name;
						text = ex.ToString();
						ULS.SendTraceTag(20714654U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "MediaTAServiceManager_SendWebRequest Exception was thrown: {0}", new object[] { text });
					}
					IL_02E2:
					text = string.Format(CultureInfo.InvariantCulture, "Request: {0}. ErrorInfo: {1}", new object[]
					{
						request.RequestUri.OriginalString,
						text
					});
					throw;
				}
			}
		}

		// Token: 0x0601264A RID: 75338 RVA: 0x0070EF10 File Offset: 0x0070D110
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

		// Token: 0x0400C1DE RID: 49630
		private const string DefaultServiceHostUrl = "https://media.cloudapp.net";

		// Token: 0x0400C1DF RID: 49631
		internal const string MediaTAServiceName = "media";

		// Token: 0x0400C1E0 RID: 49632
		private const int MAX_WorkItemInAnalysisQueue = 100;

		// Token: 0x0400C1E1 RID: 49633
		private const int MAX_AllowedOutgoingRequests = 10;

		// Token: 0x0400C1E2 RID: 49634
		private const int MAX_SendingWebRequestRetries = 3;

		// Token: 0x0400C1E3 RID: 49635
		private static int s_outgoingRequestCount = 0;

		// Token: 0x0400C1E4 RID: 49636
		private static ConcurrentQueue<SPMediaAnalysisRequestItem> s_mediaAnalysisQueue = new ConcurrentQueue<SPMediaAnalysisRequestItem>();

		// Token: 0x0400C1E5 RID: 49637
		private static readonly List<HttpStatusCode> SuccessStatusCodes = new List<HttpStatusCode>
		{
			HttpStatusCode.OK,
			HttpStatusCode.NoContent,
			HttpStatusCode.Accepted
		};
	}
}
