using System;
using System.Collections.Specialized;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Cil;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x02001743 RID: 5955
	internal sealed class WnsAsyncWebRequestTaskHandler : ISPWebRequestSendResponseHandler
	{
		// Token: 0x0600F677 RID: 63095 RVA: 0x0060450A File Offset: 0x0060270A
		internal WnsAsyncWebRequestTaskHandler(ISPWnsConfigurationSettingsProvider settingsProvider, ISPWnsSubscriptionManager subscriptionManager)
		{
			this.m_settingsProvider = settingsProvider;
			this.m_WnsSubscriptionManager = subscriptionManager;
		}

		// Token: 0x0600F678 RID: 63096 RVA: 0x00604520 File Offset: 0x00602720
		public void PostProcessResponse(object taskContext, SPWebRequestSendResult taskResult)
		{
			WnsWebRequestTaskContext wnsWebRequestTaskContext = taskContext as WnsWebRequestTaskContext;
			if (wnsWebRequestTaskContext == null)
			{
				throw new ArgumentNullException("taskContext");
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			StringBuilder stringBuilder = new StringBuilder();
			ISPWnsConfigurationSettings settings = this.m_settingsProvider.Settings;
			stringBuilder.AppendFormat("{0};", taskResult.LatencySinceEnqueue.TotalMilliseconds);
			if (wnsWebRequestTaskContext.AuthFailureRetryCount > 0U || wnsWebRequestTaskContext.ConnectionFailureRetryCount > 0U)
			{
				num5++;
			}
			wnsWebRequestTaskContext.Succeeded = taskResult.RequestSucceeded;
			if (!taskResult.RequestSucceeded)
			{
				if (taskResult.WebException != null)
				{
					this.OnHandleWebException(taskResult, wnsWebRequestTaskContext, settings);
				}
				QosErrorType qosErrorType = QosErrorType.UnexpectedFailure;
				string text = string.Empty;
				if (taskResult.ResponseStatus == HttpStatusCode.Gone)
				{
					num4++;
					try
					{
						qosErrorType = QosErrorType.ExpectedFailure;
						text = "ExpiredChannel";
						ULS.SendTraceTag(24932699U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel is gone. Deleting alert. {0}", new object[] { wnsWebRequestTaskContext.ToString() });
						this.m_WnsSubscriptionManager.DeleteSubscription(wnsWebRequestTaskContext.DatabaseId, wnsWebRequestTaskContext.SiteId, wnsWebRequestTaskContext.AlertId, wnsWebRequestTaskContext.UserId);
						goto IL_02F9;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(24932700U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Ignoring error while trying to delete Wns Notification channel. {0} Exception {1}", new object[]
						{
							wnsWebRequestTaskContext.ToString(),
							ex
						});
						goto IL_02F9;
					}
				}
				if (taskResult.ResponseStatus == HttpStatusCode.NotAcceptable && wnsWebRequestTaskContext.ChannelThrottleTimeout > 0U)
				{
					try
					{
						qosErrorType = QosErrorType.ExpectedFailure;
						text = "Throttle";
						ULS.SendTraceTag(24932701U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel has been throttled. Updating channel throttle timeout. {0} Timeout: {1}", new object[]
						{
							wnsWebRequestTaskContext.ToString(),
							wnsWebRequestTaskContext.ChannelThrottleTimeout
						});
						num++;
						string text2 = SPWnsNotifcationMgr.ConvertChannelTimeoutToString(wnsWebRequestTaskContext.ChannelThrottleTimeout);
						this.m_WnsSubscriptionManager.SetChannelTimeout(wnsWebRequestTaskContext.SiteId, wnsWebRequestTaskContext.WebId, wnsWebRequestTaskContext.AlertId, text2);
						goto IL_02F9;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(24932702U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Ignoring error while trying to update Wns Notification channel with channel timeout. {0} Exception {1}", new object[]
						{
							wnsWebRequestTaskContext.ToString(),
							ex2
						});
						goto IL_02F9;
					}
				}
				if (taskResult.ServerResponseTime > TimeSpan.FromMilliseconds(settings.NotificationBatchTimeout))
				{
					num6++;
					ULS.SendTraceTag(24932703U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel timed out. {0}", new object[] { wnsWebRequestTaskContext.ToString() });
					qosErrorType = QosErrorType.UnexpectedFailure;
					text = "Timeout";
				}
				else
				{
					ULS.SendTraceTag(24932704U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Error send wns notification. {0}", new object[] { wnsWebRequestTaskContext.ToString() });
					text = HttpStatusCode.InternalServerError.ToString();
					if (wnsWebRequestTaskContext.AuthFailureRetryCount >= settings.MaxAuthFailureRetries || taskResult.ResponseStatus == HttpStatusCode.Unauthorized)
					{
						text = HttpStatusCode.Unauthorized.ToString();
					}
					else if (wnsWebRequestTaskContext.ConnectionFailureRetryCount >= settings.MaxConnectionFailureRetries)
					{
						text = "ConnectionFailureRetry";
					}
					qosErrorType = QosErrorType.UnexpectedFailure;
					num3++;
				}
				IL_02F9:
				if (WnsAsyncWebRequestTaskHandler.ShouldRetry(taskResult, wnsWebRequestTaskContext, settings))
				{
					ULS.SendTraceTag(24932705U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Expected error getting Wns notification response. Status: {0} Wnr: {1}", new object[]
					{
						taskResult.ResponseStatus,
						wnsWebRequestTaskContext.ToString()
					});
					bool flag;
					this.PrepareForRetry(taskResult, wnsWebRequestTaskContext, settings, out flag);
					if (wnsWebRequestTaskContext.TransientError != null)
					{
						wnsWebRequestTaskContext.TransientError(wnsWebRequestTaskContext, flag);
					}
				}
				else
				{
					ULS.SendTraceTag(24932706U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failure sending Wns notification. [Status: {0}] [Wnr: {1}] [WebException: {2}]", new object[]
					{
						taskResult.ResponseStatus,
						wnsWebRequestTaskContext.ToString(),
						(taskResult.WebException != null) ? taskResult.WebException.ToString() : ""
					});
					SPWnsNotifcationMgr.LogCilSendEvent(qosErrorType, text, wnsWebRequestTaskContext.WnsChannel, wnsWebRequestTaskContext.ToString());
					wnsWebRequestTaskContext.FailedResult = taskResult;
				}
			}
			else
			{
				ULS.SendTraceTag(24932707U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Successfully sent wns notification. {0}", new object[] { wnsWebRequestTaskContext.ToString() });
				num2++;
				SPWnsNotifcationMgr.LogCilSendEvent(QosErrorType.Success, "Success", wnsWebRequestTaskContext.WnsChannel, string.Empty);
			}
			ULS.PerfmonIncrement(PCID.WnsNotificationSuccess, (long)(num2 + num4 + num));
			ULS.PerfmonIncrement(PCID.WnsNotificationFailures, (long)(num3 + num6));
			ULS.SendTraceTag(24932736U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns FlushQueue() completed. Sent: {0} Retried: {1} Expired: {2} TimedOut: {3} Error: {4} [Throttled:{5}][ResponseTimes - {6}]", new object[]
			{
				num2,
				num5,
				num4,
				num6,
				num3,
				num,
				(stringBuilder.Length > 0) ? stringBuilder.ToString(0, stringBuilder.Length - 1) : string.Empty
			});
		}

		// Token: 0x0600F679 RID: 63097 RVA: 0x00604A10 File Offset: 0x00602C10
		private void OnHandleWebException(SPWebRequestSendResult taskResult, WnsWebRequestTaskContext wnr, ISPWnsConfigurationSettings settings)
		{
			WebException webException = taskResult.WebException;
			if (webException.Status == WebExceptionStatus.NameResolutionFailure)
			{
				ULS.SendTraceTag(24932737U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Could not resolve address - {0}", new object[] { webException.ToString() });
			}
			if (webException.InnerException != null)
			{
				SocketException ex = webException.InnerException as SocketException;
				if (ex != null && ex.SocketErrorCode == SocketError.TimedOut)
				{
					string wnsChannel = wnr.WnsChannel;
					ULS.SendTraceTag(24932738U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unable to connect to specified socket - {0}", new object[] { wnsChannel });
				}
			}
			HttpWebResponse httpWebResponse = (HttpWebResponse)webException.Response;
			if (httpWebResponse != null)
			{
				WnsAsyncWebRequestTaskHandler.LogResponseHeaders(httpWebResponse);
				if (httpWebResponse.StatusCode == HttpStatusCode.NotAcceptable)
				{
					this.HandleChannelThrottledError(httpWebResponse, settings, wnr);
				}
			}
		}

		// Token: 0x0600F67A RID: 63098 RVA: 0x00604AD4 File Offset: 0x00602CD4
		private void HandleChannelThrottledError(HttpWebResponse resp, ISPWnsConfigurationSettings settings, WnsWebRequestTaskContext wnr)
		{
			string text = resp.Headers["X-WNS-Status"];
			if (string.Equals(text, "channelthrottled", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = resp.Headers["X-WNS-CONTINUE-AFTER"];
				ULS.SendTraceTag(24932739U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "ContinueAfterValue Header from Wns. {0}", new object[] { text2 ?? "-1" });
				uint num = settings.DefaultContinueAfterSeconds;
				if (text2 != null && uint.TryParse(text2, out num))
				{
					if (num < settings.MinContinueAfterSeconds || num > settings.MaxContinueAfterSeconds)
					{
						ULS.SendTraceTag(24932740U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "ContinueAfterValue Header from Wns is out of supported range. Resorting to default [Original:{0}][Fallback:{1}]", new object[] { num, settings.DefaultContinueAfterSeconds });
						num = settings.DefaultContinueAfterSeconds;
					}
					wnr.ChannelThrottleTimeout = num;
				}
			}
		}

		// Token: 0x0600F67B RID: 63099 RVA: 0x00604BAC File Offset: 0x00602DAC
		internal static void LogResponseHeaders(HttpWebResponse resp)
		{
			if (resp == null)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (SPKillSwitch.IsActivated(WnsAsyncWebRequestTaskHandler.LogAllResponseHeaders, "10/23/2017", "SNAP_LogAllWnsResponseHeaders"))
			{
				stringBuilder.AppendFormat("[StatusCode:{0}]", (int)resp.StatusCode);
				foreach (string text in WnsAsyncWebRequestTaskHandler.c_WnsResponseHeadersToLog)
				{
					string text2 = resp.Headers[text];
					stringBuilder.AppendFormat("[{0}:{1}]", text, text2 ?? string.Empty);
				}
			}
			else
			{
				stringBuilder.AppendFormat("[StatusCode:{0}][StatusDesc:{1}][Headers:{2}]", (int)resp.StatusCode, resp.StatusDescription, resp.Headers.ToString());
			}
			ULS.SendTraceTag(24932741U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Response Headers: " + stringBuilder.ToString());
		}

		// Token: 0x0600F67C RID: 63100 RVA: 0x00604C7C File Offset: 0x00602E7C
		private static bool ShouldRetry(SPWebRequestSendResult taskResult, WnsWebRequestTaskContext wnr, ISPWnsConfigurationSettings settings)
		{
			return (WnsAsyncWebRequestTaskHandler.IsAuthRetryError(taskResult.ResponseStatus) && wnr.AuthFailureRetryCount < settings.MaxAuthFailureRetries) || (WnsAsyncWebRequestTaskHandler.IsConnectionRetryError(taskResult.ResponseStatus, (taskResult.WebException != null) ? taskResult.WebException.Status : WebExceptionStatus.Success, taskResult.ResponseHeaders) && wnr.ConnectionFailureRetryCount < settings.MaxConnectionFailureRetries);
		}

		// Token: 0x0600F67D RID: 63101 RVA: 0x00604CDF File Offset: 0x00602EDF
		private static bool IsAuthRetryError(HttpStatusCode status)
		{
			return status == HttpStatusCode.Unauthorized;
		}

		// Token: 0x0600F67E RID: 63102 RVA: 0x00604CEC File Offset: 0x00602EEC
		private static bool IsConnectionRetryError(HttpStatusCode responseStatus, WebExceptionStatus wexStatus, NameValueCollection responseHeaders)
		{
			bool flag = false;
			if (responseHeaders != null)
			{
				string text = responseHeaders["X-Wns-NotificationStatus"];
				flag = responseStatus == HttpStatusCode.BadRequest && string.Equals(text, "dropped", StringComparison.OrdinalIgnoreCase);
			}
			return flag || wexStatus == WebExceptionStatus.SendFailure || wexStatus == WebExceptionStatus.ReceiveFailure || wexStatus == WebExceptionStatus.ConnectionClosed || wexStatus == WebExceptionStatus.KeepAliveFailure || wexStatus == WebExceptionStatus.Timeout || wexStatus == WebExceptionStatus.RequestCanceled || wexStatus == WebExceptionStatus.NameResolutionFailure;
		}

		// Token: 0x0600F67F RID: 63103 RVA: 0x00604D48 File Offset: 0x00602F48
		private void PrepareForRetry(SPWebRequestSendResult taskResult, WnsWebRequestTaskContext wnr, ISPWnsConfigurationSettings settings, out bool isAuthError)
		{
			wnr.ChannelThrottleTimeout = 0U;
			isAuthError = false;
			if (WnsAsyncWebRequestTaskHandler.IsAuthRetryError(taskResult.ResponseStatus))
			{
				wnr.AuthFailureRetryCount += 1U;
				isAuthError = true;
			}
			if (WnsAsyncWebRequestTaskHandler.IsConnectionRetryError(taskResult.ResponseStatus, (taskResult.WebException != null) ? taskResult.WebException.Status : WebExceptionStatus.Success, taskResult.ResponseHeaders))
			{
				wnr.ConnectionFailureRetryCount += 1U;
			}
		}

		// Token: 0x04009922 RID: 39202
		private const string XWnsStatusHeader = "X-WNS-Status";

		// Token: 0x04009923 RID: 39203
		private const string XWnsStatusChannelThrottled = "channelthrottled";

		// Token: 0x04009924 RID: 39204
		private const string XWnsContinueAfterHeader = "X-WNS-CONTINUE-AFTER";

		// Token: 0x04009925 RID: 39205
		private const string XWnsStatusDropped = "dropped";

		// Token: 0x04009926 RID: 39206
		private const string XWnsNotificationStatusHeader = "X-Wns-NotificationStatus";

		// Token: 0x04009927 RID: 39207
		private static readonly string[] c_WnsResponseHeadersToLog = new string[] { "X-WNS-Status", "X-Wns-Debug-Trace", "X-Wns-DeviceConnection", "X-Wns-Error-Description", "X-Wns-Msg-ID", "X-Wns-NotificationStatus" };

		// Token: 0x04009928 RID: 39208
		private ISPWnsConfigurationSettingsProvider m_settingsProvider;

		// Token: 0x04009929 RID: 39209
		private ISPWnsSubscriptionManager m_WnsSubscriptionManager;

		// Token: 0x0400992A RID: 39210
		private static Guid LogAllResponseHeaders = new Guid("118e1136-4acf-4225-8a1e-da038409d432");
	}
}
