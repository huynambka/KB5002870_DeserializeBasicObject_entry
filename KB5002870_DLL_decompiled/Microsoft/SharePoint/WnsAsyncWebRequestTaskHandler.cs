using System;
using System.Collections.Specialized;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Cil;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

internal sealed class WnsAsyncWebRequestTaskHandler : ISPWebRequestSendResponseHandler
{
	private const string XWnsStatusHeader = "X-WNS-Status";

	private const string XWnsStatusChannelThrottled = "channelthrottled";

	private const string XWnsContinueAfterHeader = "X-WNS-CONTINUE-AFTER";

	private const string XWnsStatusDropped = "dropped";

	private const string XWnsNotificationStatusHeader = "X-Wns-NotificationStatus";

	private static readonly string[] c_WnsResponseHeadersToLog = new string[6] { "X-WNS-Status", "X-Wns-Debug-Trace", "X-Wns-DeviceConnection", "X-Wns-Error-Description", "X-Wns-Msg-ID", "X-Wns-NotificationStatus" };

	private ISPWnsConfigurationSettingsProvider m_settingsProvider;

	private ISPWnsSubscriptionManager m_WnsSubscriptionManager;

	private static Guid LogAllResponseHeaders = new Guid("118e1136-4acf-4225-8a1e-da038409d432");

	internal WnsAsyncWebRequestTaskHandler(ISPWnsConfigurationSettingsProvider settingsProvider, ISPWnsSubscriptionManager subscriptionManager)
	{
		m_settingsProvider = settingsProvider;
		m_WnsSubscriptionManager = subscriptionManager;
	}

	public void PostProcessResponse(object taskContext, SPWebRequestSendResult taskResult)
	{
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		if (!(taskContext is WnsWebRequestTaskContext wnsWebRequestTaskContext))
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
		ISPWnsConfigurationSettings settings = m_settingsProvider.Settings;
		stringBuilder.AppendFormat("{0};", taskResult.LatencySinceEnqueue.TotalMilliseconds);
		if (wnsWebRequestTaskContext.AuthFailureRetryCount != 0 || wnsWebRequestTaskContext.ConnectionFailureRetryCount != 0)
		{
			num5++;
		}
		wnsWebRequestTaskContext.Succeeded = taskResult.RequestSucceeded;
		if (!taskResult.RequestSucceeded)
		{
			if (taskResult.WebException != null)
			{
				OnHandleWebException(taskResult, wnsWebRequestTaskContext, settings);
			}
			QosErrorType errorType = (QosErrorType)2;
			string errorCode = string.Empty;
			if (taskResult.ResponseStatus == HttpStatusCode.Gone)
			{
				num4++;
				try
				{
					errorType = (QosErrorType)1;
					errorCode = "ExpiredChannel";
					ULS.SendTraceTag(24932699u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel is gone. Deleting alert. {0}", wnsWebRequestTaskContext.ToString());
					m_WnsSubscriptionManager.DeleteSubscription(wnsWebRequestTaskContext.DatabaseId, wnsWebRequestTaskContext.SiteId, wnsWebRequestTaskContext.AlertId, wnsWebRequestTaskContext.UserId);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24932700u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Ignoring error while trying to delete Wns Notification channel. {0} Exception {1}", wnsWebRequestTaskContext.ToString(), ex);
				}
			}
			else if (taskResult.ResponseStatus == HttpStatusCode.NotAcceptable && wnsWebRequestTaskContext.ChannelThrottleTimeout != 0)
			{
				try
				{
					errorType = (QosErrorType)1;
					errorCode = "Throttle";
					ULS.SendTraceTag(24932701u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel has been throttled. Updating channel throttle timeout. {0} Timeout: {1}", wnsWebRequestTaskContext.ToString(), wnsWebRequestTaskContext.ChannelThrottleTimeout);
					num++;
					string channelTimeout = SPWnsNotifcationMgr.ConvertChannelTimeoutToString(wnsWebRequestTaskContext.ChannelThrottleTimeout);
					m_WnsSubscriptionManager.SetChannelTimeout(wnsWebRequestTaskContext.SiteId, wnsWebRequestTaskContext.WebId, wnsWebRequestTaskContext.AlertId, channelTimeout);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(24932702u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Ignoring error while trying to update Wns Notification channel with channel timeout. {0} Exception {1}", wnsWebRequestTaskContext.ToString(), ex2);
				}
			}
			else if (taskResult.ServerResponseTime > TimeSpan.FromMilliseconds(settings.NotificationBatchTimeout))
			{
				num6++;
				ULS.SendTraceTag(24932703u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel timed out. {0}", wnsWebRequestTaskContext.ToString());
				errorType = (QosErrorType)2;
				errorCode = "Timeout";
			}
			else
			{
				ULS.SendTraceTag(24932704u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Error send wns notification. {0}", wnsWebRequestTaskContext.ToString());
				errorCode = HttpStatusCode.InternalServerError.ToString();
				if (wnsWebRequestTaskContext.AuthFailureRetryCount >= settings.MaxAuthFailureRetries || taskResult.ResponseStatus == HttpStatusCode.Unauthorized)
				{
					errorCode = HttpStatusCode.Unauthorized.ToString();
				}
				else if (wnsWebRequestTaskContext.ConnectionFailureRetryCount >= settings.MaxConnectionFailureRetries)
				{
					errorCode = "ConnectionFailureRetry";
				}
				errorType = (QosErrorType)2;
				num3++;
			}
			if (ShouldRetry(taskResult, wnsWebRequestTaskContext, settings))
			{
				ULS.SendTraceTag(24932705u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Expected error getting Wns notification response. Status: {0} Wnr: {1}", taskResult.ResponseStatus, wnsWebRequestTaskContext.ToString());
				PrepareForRetry(taskResult, wnsWebRequestTaskContext, settings, out var isAuthError);
				if (wnsWebRequestTaskContext.TransientError != null)
				{
					wnsWebRequestTaskContext.TransientError(wnsWebRequestTaskContext, isAuthError);
				}
			}
			else
			{
				ULS.SendTraceTag(24932706u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failure sending Wns notification. [Status: {0}] [Wnr: {1}] [WebException: {2}]", taskResult.ResponseStatus, wnsWebRequestTaskContext.ToString(), (taskResult.WebException != null) ? taskResult.WebException.ToString() : "");
				SPWnsNotifcationMgr.LogCilSendEvent(errorType, errorCode, wnsWebRequestTaskContext.WnsChannel, wnsWebRequestTaskContext.ToString());
				wnsWebRequestTaskContext.FailedResult = taskResult;
			}
		}
		else
		{
			ULS.SendTraceTag(24932707u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Successfully sent wns notification. {0}", wnsWebRequestTaskContext.ToString());
			num2++;
			SPWnsNotifcationMgr.LogCilSendEvent((QosErrorType)0, "Success", wnsWebRequestTaskContext.WnsChannel, string.Empty);
		}
		ULS.PerfmonIncrement(PCID.WnsNotificationSuccess, num2 + num4 + num);
		ULS.PerfmonIncrement(PCID.WnsNotificationFailures, num3 + num6);
		ULS.SendTraceTag(24932736u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns FlushQueue() completed. Sent: {0} Retried: {1} Expired: {2} TimedOut: {3} Error: {4} [Throttled:{5}][ResponseTimes - {6}]", num2, num5, num4, num6, num3, num, (stringBuilder.Length > 0) ? stringBuilder.ToString(0, stringBuilder.Length - 1) : string.Empty);
	}

	private void OnHandleWebException(SPWebRequestSendResult taskResult, WnsWebRequestTaskContext wnr, ISPWnsConfigurationSettings settings)
	{
		WebException webException = taskResult.WebException;
		if (webException.Status == WebExceptionStatus.NameResolutionFailure)
		{
			ULS.SendTraceTag(24932737u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Could not resolve address - {0}", webException.ToString());
		}
		if (webException.InnerException != null && webException.InnerException is SocketException { SocketErrorCode: SocketError.TimedOut })
		{
			string wnsChannel = wnr.WnsChannel;
			ULS.SendTraceTag(24932738u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unable to connect to specified socket - {0}", wnsChannel);
		}
		HttpWebResponse httpWebResponse = (HttpWebResponse)webException.Response;
		if (httpWebResponse != null)
		{
			LogResponseHeaders(httpWebResponse);
			if (httpWebResponse.StatusCode == HttpStatusCode.NotAcceptable)
			{
				HandleChannelThrottledError(httpWebResponse, settings, wnr);
			}
		}
	}

	private void HandleChannelThrottledError(HttpWebResponse resp, ISPWnsConfigurationSettings settings, WnsWebRequestTaskContext wnr)
	{
		string a = resp.Headers["X-WNS-Status"];
		if (!string.Equals(a, "channelthrottled", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string text = resp.Headers["X-WNS-CONTINUE-AFTER"];
		ULS.SendTraceTag(24932739u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "ContinueAfterValue Header from Wns. {0}", text ?? "-1");
		uint result = settings.DefaultContinueAfterSeconds;
		if (text != null && uint.TryParse(text, out result))
		{
			if (result < settings.MinContinueAfterSeconds || result > settings.MaxContinueAfterSeconds)
			{
				ULS.SendTraceTag(24932740u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "ContinueAfterValue Header from Wns is out of supported range. Resorting to default [Original:{0}][Fallback:{1}]", result, settings.DefaultContinueAfterSeconds);
				result = settings.DefaultContinueAfterSeconds;
			}
			wnr.ChannelThrottleTimeout = result;
		}
	}

	internal static void LogResponseHeaders(HttpWebResponse resp)
	{
		if (resp == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (SPKillSwitch.IsActivated(LogAllResponseHeaders, "10/23/2017", "SNAP_LogAllWnsResponseHeaders"))
		{
			stringBuilder.AppendFormat("[StatusCode:{0}]", (int)resp.StatusCode);
			string[] array = c_WnsResponseHeadersToLog;
			foreach (string text in array)
			{
				string text2 = resp.Headers[text];
				stringBuilder.AppendFormat("[{0}:{1}]", text, text2 ?? string.Empty);
			}
		}
		else
		{
			stringBuilder.AppendFormat("[StatusCode:{0}][StatusDesc:{1}][Headers:{2}]", (int)resp.StatusCode, resp.StatusDescription, resp.Headers.ToString());
		}
		ULS.SendTraceTag(24932741u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Response Headers: " + stringBuilder.ToString());
	}

	private static bool ShouldRetry(SPWebRequestSendResult taskResult, WnsWebRequestTaskContext wnr, ISPWnsConfigurationSettings settings)
	{
		if (!IsAuthRetryError(taskResult.ResponseStatus) || wnr.AuthFailureRetryCount >= settings.MaxAuthFailureRetries)
		{
			if (IsConnectionRetryError(taskResult.ResponseStatus, (taskResult.WebException != null) ? taskResult.WebException.Status : WebExceptionStatus.Success, taskResult.ResponseHeaders))
			{
				return wnr.ConnectionFailureRetryCount < settings.MaxConnectionFailureRetries;
			}
			return false;
		}
		return true;
	}

	private static bool IsAuthRetryError(HttpStatusCode status)
	{
		return status == HttpStatusCode.Unauthorized;
	}

	private static bool IsConnectionRetryError(HttpStatusCode responseStatus, WebExceptionStatus wexStatus, NameValueCollection responseHeaders)
	{
		bool flag = false;
		if (responseHeaders != null)
		{
			string a = responseHeaders["X-Wns-NotificationStatus"];
			flag = responseStatus == HttpStatusCode.BadRequest && string.Equals(a, "dropped", StringComparison.OrdinalIgnoreCase);
		}
		if (!flag && wexStatus != WebExceptionStatus.SendFailure && wexStatus != WebExceptionStatus.ReceiveFailure && wexStatus != WebExceptionStatus.ConnectionClosed && wexStatus != WebExceptionStatus.KeepAliveFailure && wexStatus != WebExceptionStatus.Timeout && wexStatus != WebExceptionStatus.RequestCanceled)
		{
			return wexStatus == WebExceptionStatus.NameResolutionFailure;
		}
		return true;
	}

	private void PrepareForRetry(SPWebRequestSendResult taskResult, WnsWebRequestTaskContext wnr, ISPWnsConfigurationSettings settings, out bool isAuthError)
	{
		wnr.ChannelThrottleTimeout = 0u;
		isAuthError = false;
		if (IsAuthRetryError(taskResult.ResponseStatus))
		{
			wnr.AuthFailureRetryCount++;
			isAuthError = true;
		}
		if (IsConnectionRetryError(taskResult.ResponseStatus, (taskResult.WebException != null) ? taskResult.WebException.Status : WebExceptionStatus.Success, taskResult.ResponseHeaders))
		{
			wnr.ConnectionFailureRetryCount++;
		}
	}
}
