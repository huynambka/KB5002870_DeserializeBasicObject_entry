using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPWebRequestSender
{
	private sealed class SPWebRequestSenderQueueItem
	{
		internal Stopwatch m_requestDurationTimer;

		internal ISPWebRequestSendResponseHandler Task { get; private set; }

		internal DateTime EnqueueTime { get; set; }

		internal int DelayToSendSeconds { get; set; }

		internal DateTime ResponseReceivedTime { get; set; }

		internal HttpWebRequest WebRequest { get; set; }

		internal byte[] RequestPayload { get; set; }

		internal object TaskContext { get; set; }

		internal WebException WebException { get; set; }

		internal Exception GenericException { get; set; }

		internal IAsyncResult Result { get; set; }

		internal HttpStatusCode Status { get; set; }

		internal WebExceptionStatus WebExceptionStatus { get; set; }

		internal NameValueCollection WnsResponseHeaders { get; set; }

		internal bool Error { get; set; }

		internal SPWebRequestSendState RequestSendReceiveStatus { get; set; }

		public TimeSpan Latency => ResponseReceivedTime - EnqueueTime;

		public TimeSpan WnsReponseTime
		{
			get
			{
				if (m_requestDurationTimer != null)
				{
					return m_requestDurationTimer.Elapsed;
				}
				return TimeSpan.MinValue;
			}
		}

		public bool CanSendToWnsNow
		{
			get
			{
				if (DelayToSendSeconds > 0)
				{
					return DateTime.UtcNow >= EnqueueTime.AddSeconds(DelayToSendSeconds);
				}
				return true;
			}
		}

		public TimeSpan DurationToSendToWns
		{
			get
			{
				DateTime dateTime = EnqueueTime.AddSeconds(DelayToSendSeconds);
				return dateTime - DateTime.UtcNow;
			}
		}

		internal SPWebRequestSenderQueueItem(HttpWebRequest request, byte[] body, ISPWebRequestSendResponseHandler task, object taskContext)
		{
			Task = task;
			WebRequest = request;
			RequestPayload = body;
			TaskContext = taskContext;
		}

		public void MarkRequestSent()
		{
			m_requestDurationTimer = Stopwatch.StartNew();
		}

		public void MarkResponseReceived()
		{
			if (m_requestDurationTimer != null)
			{
				m_requestDurationTimer.Stop();
			}
			ResponseReceivedTime = DateTime.UtcNow;
		}

		internal void RestartWaitTimer()
		{
			if (m_requestDurationTimer != null)
			{
				m_requestDurationTimer.Restart();
			}
		}

		internal void PostProcessResponse()
		{
			SPWebRequestSendResult sPWebRequestSendResult = new SPWebRequestSendResult();
			sPWebRequestSendResult.RequestSucceeded = !Error;
			sPWebRequestSendResult.ResponseStatus = Status;
			sPWebRequestSendResult.ResponseHeaders = WnsResponseHeaders;
			sPWebRequestSendResult.WebException = WebException;
			sPWebRequestSendResult.GenericException = GenericException;
			sPWebRequestSendResult.ServerResponseTime = WnsReponseTime;
			sPWebRequestSendResult.LatencySinceEnqueue = Latency;
			SPWebRequestSendResult taskResult = sPWebRequestSendResult;
			try
			{
				Task.PostProcessResponse(TaskContext, taskResult);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24932769u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Exception calling Task Handler's PostProcessResponse. [TaskHandlerType:{0}][Exception:{1}]", (Task != null) ? Task.GetType().Name : "", ex.ToString());
			}
		}

		internal void HandleWebException(WebException e)
		{
			Error = true;
			WebException = e;
			WebExceptionStatus = e.Status;
			MarkResponseReceived();
			HttpWebResponse httpWebResponse = (HttpWebResponse)e.Response;
			if (httpWebResponse != null)
			{
				WnsResponseHeaders = new NameValueCollection(httpWebResponse.Headers);
				Status = httpWebResponse.StatusCode;
			}
			else
			{
				Status = HttpStatusCode.InternalServerError;
			}
		}
	}

	internal const int c_SleepMilliSecondsForInstantNotificationsDelay = 100;

	private ConcurrentQueue<SPWebRequestSenderQueueItem> m_rgwnr;

	private int m_currentFlushThreadsCount;

	internal static readonly TimeSpan TicksToMillisecondsRounddownCorrection = TimeSpan.FromMilliseconds(1.0);

	private static volatile bool s_DequeueWnrPerfFixDisabled = false;

	private ISPWnsConfigurationSettingsProvider m_settingsProvider;

	internal SPWebRequestSender(ISPWnsConfigurationSettingsProvider settingsProvider)
	{
		m_rgwnr = new ConcurrentQueue<SPWebRequestSenderQueueItem>();
		m_settingsProvider = settingsProvider;
	}

	internal void AddToQueue(ISPWebRequestSendResponseHandler task, int delayToSendSeconds, object taskContext, HttpWebRequest webRequest, byte[] requestPayload, bool autoFlush = true)
	{
		if (webRequest == null)
		{
			throw new ArgumentNullException("webRequest");
		}
		ISPWnsConfigurationSettings settings = m_settingsProvider.Settings;
		if (m_rgwnr.Count >= settings.MaxQueueLength)
		{
			ULS.SendTraceTag(24932751u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Reached max queue length. Dropping notifications. {0}", (taskContext != null) ? taskContext.ToString() : "");
			throw new InvalidOperationException("Reached max queue length. Dropping notifications.");
		}
		SPWebRequestSenderQueueItem sPWebRequestSenderQueueItem = new SPWebRequestSenderQueueItem(webRequest, requestPayload, task, taskContext);
		sPWebRequestSenderQueueItem.EnqueueTime = DateTime.UtcNow;
		sPWebRequestSenderQueueItem.DelayToSendSeconds = delayToSendSeconds;
		m_rgwnr.Enqueue(sPWebRequestSenderQueueItem);
		if (autoFlush && m_rgwnr.Count >= m_settingsProvider.Settings.NotificationBatchSize)
		{
			FlushQueueInternal();
		}
	}

	internal void FlushQueueAsync()
	{
		ISPWnsConfigurationSettings settings = m_settingsProvider.Settings;
		if (m_currentFlushThreadsCount < settings.MaxConcurrentThreads)
		{
			SPThreadPool.QueueUserWorkItemWithCurrentDiagnosticsState((WaitCallback callback, object state) => SPThreadPool.QueueUserWorkItemWithImpersonation(callback, state), HandleFlushEvent, this);
		}
	}

	internal void FlushQueue()
	{
		FlushQueueInternal();
	}

	private static void HandleFlushEvent(object state)
	{
		SPWebRequestSender wnsMgr = (SPWebRequestSender)state;
		try
		{
			Interlocked.Increment(ref wnsMgr.m_currentFlushThreadsCount);
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				wnsMgr.DoNotifications();
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24932752u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Failed to send notifications. Uncaught exception - " + ex.ToString());
		}
		finally
		{
			Interlocked.Decrement(ref wnsMgr.m_currentFlushThreadsCount);
		}
	}

	private void FlushQueueInternal()
	{
		ULS.SendTraceTag(24932753u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Flushing Wns Notification Queue");
		DoNotifications();
		if (m_rgwnr.Count != 0)
		{
			ULS.SendTraceTag(24932754u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Request queue not empty at end of FlushQueueInternal.");
		}
	}

	private void DoNotifications()
	{
		ULS.SendTraceTag(24932755u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Starting to process Wns notifications.");
		if (m_rgwnr.Count == 0)
		{
			return;
		}
		List<SPWebRequestSenderQueueItem> rgwnrProcessed = new List<SPWebRequestSenderQueueItem>();
		ISPWnsConfigurationSettings settings = m_settingsProvider.Settings;
		List<SPWebRequestSenderQueueItem> list = new List<SPWebRequestSenderQueueItem>();
		while (!m_rgwnr.IsEmpty || list.Count > 0)
		{
			while (list.Count < settings.NotificationBatchSize)
			{
				SPWebRequestSenderQueueItem sPWebRequestSenderQueueItem = DequeueNextWnsRequest();
				if (sPWebRequestSenderQueueItem == null)
				{
					break;
				}
				if (SendRequestAsync(sPWebRequestSenderQueueItem, rgwnrProcessed, settings) && !sPWebRequestSenderQueueItem.Error)
				{
					list.Add(sPWebRequestSenderQueueItem);
				}
			}
			int count = list.Count;
			ProcessSignaledRequests(list, rgwnrProcessed, settings);
			if (!s_DequeueWnrPerfFixDisabled && count == 0)
			{
				SleepTillNextWnrReady();
			}
			else
			{
				if (count > list.Count || list.Count == 0)
				{
					continue;
				}
				SPWebRequestSenderQueueItem maxWaitedRequest = null;
				WaitHandle[] unsignaledRequests = GetUnsignaledRequests(list, out maxWaitedRequest);
				if (unsignaledRequests.Length == 0)
				{
					if (s_DequeueWnrPerfFixDisabled)
					{
						SPWebRequestSenderQueueItem result = null;
						if (!m_rgwnr.IsEmpty && m_rgwnr.TryPeek(out result) && !result.CanSendToWnsNow)
						{
							Thread.Sleep(100);
						}
					}
				}
				else
				{
					int millisecondsTimeout = Math.Max((int)settings.NotificationBatchTimeout - (int)maxWaitedRequest.WnsReponseTime.TotalMilliseconds, 0);
					ULS.SendTraceTag(24932756u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Wns notification - begin wait with wait handles count = " + unsignaledRequests.Length);
					int num = WaitHandle.WaitAny(unsignaledRequests, millisecondsTimeout);
					ULS.SendTraceTag(24932757u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Wns notification - end wait with wait handles result = " + num);
					ProcessSignaledRequests(list, rgwnrProcessed, settings);
				}
			}
		}
	}

	private bool SendRequestAsync(SPWebRequestSenderQueueItem wnr, List<SPWebRequestSenderQueueItem> rgwnrProcessed, ISPWnsConfigurationSettings settings)
	{
		long num = Convert.ToInt64((DateTime.UtcNow - wnr.EnqueueTime).TotalSeconds);
		if (num > 60)
		{
			ULS.SendTraceTag(24932758u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns notification queue wait time - {0} seconds", num);
		}
		try
		{
			wnr.WebRequest.ContentLength = ((wnr.RequestPayload != null) ? wnr.RequestPayload.Length : 0);
			ULS.SendTraceTag(24932759u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotification={0}] Calling BeginGetRequestStream - Channel={1}", wnr.ToString(), wnr.WebRequest.RequestUri.ToString());
			using (new SPMonitoredScope(0u, ULSCat.msoulscat_WSS_Alerts, TraceSeverity.Verbose, "SPWnsNotificationMgr.BeginGetRequestStream"))
			{
				if (wnr.RequestPayload != null && wnr.RequestPayload.Length > 0)
				{
					wnr.Result = wnr.WebRequest.BeginGetRequestStream(null, null);
					wnr.RequestSendReceiveStatus = SPWebRequestSendState.GetRequestStream;
				}
				else
				{
					wnr.Result = wnr.WebRequest.BeginGetResponse(null, null);
					wnr.RequestSendReceiveStatus = SPWebRequestSendState.GetResponse;
				}
				wnr.MarkRequestSent();
			}
		}
		catch (WebException e)
		{
			wnr.HandleWebException(e);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24932760u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failure sending Wns notification. {0} Exception: {1}", wnr.ToString(), ex.ToString());
			wnr.MarkResponseReceived();
			wnr.Error = true;
		}
		if (wnr.Error)
		{
			rgwnrProcessed.Add(wnr);
			return false;
		}
		return true;
	}

	private void ProcessSignaledRequests(List<SPWebRequestSenderQueueItem> workingSet, List<SPWebRequestSenderQueueItem> rgwnrProcessed, ISPWnsConfigurationSettings settings)
	{
		int num = 0;
		while (num < workingSet.Count)
		{
			SPWebRequestSenderQueueItem sPWebRequestSenderQueueItem = workingSet[num];
			if (sPWebRequestSenderQueueItem.RequestSendReceiveStatus == SPWebRequestSendState.GetRequestStream)
			{
				if (sPWebRequestSenderQueueItem.Result == null)
				{
					ULS.SendTraceTag(24932761u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] wnr.RequestStreamResult=null.", sPWebRequestSenderQueueItem.ToString());
					workingSet.RemoveAt(num);
					continue;
				}
				if (sPWebRequestSenderQueueItem.Result.IsCompleted)
				{
					if (!EndSendRequestAsync(sPWebRequestSenderQueueItem, rgwnrProcessed, settings) || sPWebRequestSenderQueueItem.Error)
					{
						workingSet.RemoveAt(num);
					}
					continue;
				}
			}
			else if (sPWebRequestSenderQueueItem.RequestSendReceiveStatus == SPWebRequestSendState.GetResponse)
			{
				if (sPWebRequestSenderQueueItem.Result == null)
				{
					ULS.SendTraceTag(24932762u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] wnr.Result=null.", sPWebRequestSenderQueueItem.ToString());
					workingSet.RemoveAt(num);
					continue;
				}
				if (sPWebRequestSenderQueueItem.Result.IsCompleted)
				{
					ProcessResponse(sPWebRequestSenderQueueItem, rgwnrProcessed, settings);
					workingSet.RemoveAt(num);
					continue;
				}
			}
			if (sPWebRequestSenderQueueItem.WnsReponseTime.TotalMilliseconds > (double)settings.NotificationBatchTimeout)
			{
				sPWebRequestSenderQueueItem.MarkResponseReceived();
				sPWebRequestSenderQueueItem.WebRequest.Abort();
				sPWebRequestSenderQueueItem.HandleWebException(new WebException("Request timedout", WebExceptionStatus.Timeout));
				rgwnrProcessed.Add(sPWebRequestSenderQueueItem);
				workingSet.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
		PostProcessWnsResponses(rgwnrProcessed);
	}

	private bool EndSendRequestAsync(SPWebRequestSenderQueueItem wnr, List<SPWebRequestSenderQueueItem> rgwnrProcessed, ISPWnsConfigurationSettings settings)
	{
		try
		{
			ULS.SendTraceTag(24932763u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotification={0}] Calling EndGetRequestStream", wnr.ToString());
			using (Stream stream = wnr.WebRequest.EndGetRequestStream(wnr.Result))
			{
				if (wnr.RequestPayload != null && wnr.RequestPayload.Length > 0)
				{
					stream.Write(wnr.RequestPayload, 0, wnr.RequestPayload.Length);
				}
			}
			ULS.SendTraceTag(24932764u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotification={0}] Calling BeginGetResponse", wnr.ToString());
			wnr.Result = wnr.WebRequest.BeginGetResponse(null, null);
			wnr.RequestSendReceiveStatus = SPWebRequestSendState.GetResponse;
			wnr.RestartWaitTimer();
		}
		catch (WebException e)
		{
			wnr.HandleWebException(e);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24932765u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}]Failure sending Wns notification. Exception: {1}", wnr.ToString(), ex.ToString());
			wnr.MarkResponseReceived();
			wnr.Error = true;
		}
		if (wnr.Error)
		{
			rgwnrProcessed.Add(wnr);
			return false;
		}
		return true;
	}

	private void PostProcessWnsResponses(List<SPWebRequestSenderQueueItem> rgwnrProcessed)
	{
		if (rgwnrProcessed == null || rgwnrProcessed.Count == 0)
		{
			return;
		}
		foreach (SPWebRequestSenderQueueItem item in rgwnrProcessed)
		{
			item.PostProcessResponse();
		}
		rgwnrProcessed.Clear();
	}

	private void ProcessResponse(SPWebRequestSenderQueueItem wnr, List<SPWebRequestSenderQueueItem> rgwnrProcessed, ISPWnsConfigurationSettings settings)
	{
		try
		{
			ULS.SendTraceTag(24932766u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotification={0}] Calling EndGetResponse", wnr.ToString());
			HttpWebResponse httpWebResponse = wnr.WebRequest.EndGetResponse(wnr.Result) as HttpWebResponse;
			wnr.Status = httpWebResponse.StatusCode;
			httpWebResponse.Close();
			wnr.MarkResponseReceived();
		}
		catch (WebException e)
		{
			wnr.HandleWebException(e);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24932767u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] Failure getting Wns notification response. Exception: {1}", wnr.ToString(), ex.ToString());
			wnr.MarkResponseReceived();
			wnr.Error = true;
		}
		rgwnrProcessed.Add(wnr);
	}

	private WaitHandle[] GetUnsignaledRequests(List<SPWebRequestSenderQueueItem> workingSet, out SPWebRequestSenderQueueItem maxWaitedRequest)
	{
		List<WaitHandle> list = new List<WaitHandle>();
		TimeSpan timeSpan = TimeSpan.MinValue;
		maxWaitedRequest = null;
		for (int i = 0; i < workingSet.Count; i++)
		{
			SPWebRequestSenderQueueItem sPWebRequestSenderQueueItem = workingSet[i];
			IAsyncResult result = sPWebRequestSenderQueueItem.Result;
			if (result != null)
			{
				TimeSpan wnsReponseTime = sPWebRequestSenderQueueItem.WnsReponseTime;
				list.Add(result.AsyncWaitHandle);
				if (maxWaitedRequest == null || wnsReponseTime > timeSpan)
				{
					timeSpan = wnsReponseTime;
					maxWaitedRequest = sPWebRequestSenderQueueItem;
				}
			}
			else
			{
				ULS.SendTraceTag(24932768u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "[WnsNotificationId={0}] - WaitHandle not found. State={1}", sPWebRequestSenderQueueItem.ToString(), sPWebRequestSenderQueueItem.RequestSendReceiveStatus.ToString());
			}
		}
		return list.ToArray();
	}

	private SPWebRequestSenderQueueItem DequeueNextWnsRequest()
	{
		ConcurrentQueue<SPWebRequestSenderQueueItem> rgwnr = m_rgwnr;
		SPWebRequestSenderQueueItem result = null;
		if (rgwnr != null)
		{
			lock (this)
			{
				if (rgwnr.TryPeek(out result) && result.CanSendToWnsNow && rgwnr.TryDequeue(out result))
				{
					return result;
				}
			}
		}
		return null;
	}

	private void SleepTillNextWnrReady()
	{
		SPWebRequestSenderQueueItem result = null;
		TimeSpan zero = TimeSpan.Zero;
		if (!m_rgwnr.IsEmpty && m_rgwnr.TryPeek(out result) && (zero = result.DurationToSendToWns) > TimeSpan.Zero)
		{
			Thread.Sleep(zero.Add(TicksToMillisecondsRounddownCorrection));
		}
	}
}
