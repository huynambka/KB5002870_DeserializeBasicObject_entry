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

namespace Microsoft.SharePoint
{
	// Token: 0x02003553 RID: 13651
	internal sealed class SPWebRequestSender
	{
		// Token: 0x0601FC43 RID: 130115 RVA: 0x00B00E5C File Offset: 0x00AFF05C
		internal SPWebRequestSender(ISPWnsConfigurationSettingsProvider settingsProvider)
		{
			this.m_rgwnr = new ConcurrentQueue<SPWebRequestSender.SPWebRequestSenderQueueItem>();
			this.m_settingsProvider = settingsProvider;
		}

		// Token: 0x0601FC44 RID: 130116 RVA: 0x00B00E78 File Offset: 0x00AFF078
		internal void AddToQueue(ISPWebRequestSendResponseHandler task, int delayToSendSeconds, object taskContext, HttpWebRequest webRequest, byte[] requestPayload, bool autoFlush = true)
		{
			if (webRequest == null)
			{
				throw new ArgumentNullException("webRequest");
			}
			ISPWnsConfigurationSettings settings = this.m_settingsProvider.Settings;
			if ((long)this.m_rgwnr.Count >= (long)((ulong)settings.MaxQueueLength))
			{
				ULS.SendTraceTag(24932751U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Reached max queue length. Dropping notifications. {0}", new object[] { (taskContext != null) ? taskContext.ToString() : "" });
				throw new InvalidOperationException("Reached max queue length. Dropping notifications.");
			}
			SPWebRequestSender.SPWebRequestSenderQueueItem spwebRequestSenderQueueItem = new SPWebRequestSender.SPWebRequestSenderQueueItem(webRequest, requestPayload, task, taskContext);
			spwebRequestSenderQueueItem.EnqueueTime = DateTime.UtcNow;
			spwebRequestSenderQueueItem.DelayToSendSeconds = delayToSendSeconds;
			this.m_rgwnr.Enqueue(spwebRequestSenderQueueItem);
			if (autoFlush && (long)this.m_rgwnr.Count >= (long)((ulong)this.m_settingsProvider.Settings.NotificationBatchSize))
			{
				this.FlushQueueInternal();
			}
		}

		// Token: 0x0601FC45 RID: 130117 RVA: 0x00B00F50 File Offset: 0x00AFF150
		internal void FlushQueueAsync()
		{
			ISPWnsConfigurationSettings settings = this.m_settingsProvider.Settings;
			if ((long)this.m_currentFlushThreadsCount < (long)((ulong)settings.MaxConcurrentThreads))
			{
				SPThreadPool.QueueUserWorkItemWithCurrentDiagnosticsState((WaitCallback callback, object state) => SPThreadPool.QueueUserWorkItemWithImpersonation(callback, state), new WaitCallback(SPWebRequestSender.HandleFlushEvent), this);
			}
		}

		// Token: 0x0601FC46 RID: 130118 RVA: 0x00B00FA9 File Offset: 0x00AFF1A9
		internal void FlushQueue()
		{
			this.FlushQueueInternal();
		}

		// Token: 0x0601FC47 RID: 130119 RVA: 0x00B00FC8 File Offset: 0x00AFF1C8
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
				ULS.SendTraceTag(24932752U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Failed to send notifications. Uncaught exception - " + ex.ToString());
			}
			finally
			{
				Interlocked.Decrement(ref wnsMgr.m_currentFlushThreadsCount);
			}
		}

		// Token: 0x0601FC48 RID: 130120 RVA: 0x00B01068 File Offset: 0x00AFF268
		private void FlushQueueInternal()
		{
			ULS.SendTraceTag(24932753U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Flushing Wns Notification Queue");
			this.DoNotifications();
			if (this.m_rgwnr.Count != 0)
			{
				ULS.SendTraceTag(24932754U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Request queue not empty at end of FlushQueueInternal.");
			}
		}

		// Token: 0x0601FC49 RID: 130121 RVA: 0x00B010B4 File Offset: 0x00AFF2B4
		private void DoNotifications()
		{
			ULS.SendTraceTag(24932755U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Starting to process Wns notifications.");
			if (this.m_rgwnr.Count == 0)
			{
				return;
			}
			List<SPWebRequestSender.SPWebRequestSenderQueueItem> list = new List<SPWebRequestSender.SPWebRequestSenderQueueItem>();
			ISPWnsConfigurationSettings settings = this.m_settingsProvider.Settings;
			List<SPWebRequestSender.SPWebRequestSenderQueueItem> list2 = new List<SPWebRequestSender.SPWebRequestSenderQueueItem>();
			while (!this.m_rgwnr.IsEmpty || list2.Count > 0)
			{
				while ((long)list2.Count < (long)((ulong)settings.NotificationBatchSize))
				{
					SPWebRequestSender.SPWebRequestSenderQueueItem spwebRequestSenderQueueItem = this.DequeueNextWnsRequest();
					if (spwebRequestSenderQueueItem == null)
					{
						break;
					}
					if (this.SendRequestAsync(spwebRequestSenderQueueItem, list, settings) && !spwebRequestSenderQueueItem.Error)
					{
						list2.Add(spwebRequestSenderQueueItem);
					}
				}
				int count = list2.Count;
				this.ProcessSignaledRequests(list2, list, settings);
				if (!SPWebRequestSender.s_DequeueWnrPerfFixDisabled && count == 0)
				{
					this.SleepTillNextWnrReady();
				}
				else if (count <= list2.Count && list2.Count != 0)
				{
					SPWebRequestSender.SPWebRequestSenderQueueItem spwebRequestSenderQueueItem2 = null;
					WaitHandle[] unsignaledRequests = this.GetUnsignaledRequests(list2, out spwebRequestSenderQueueItem2);
					if (unsignaledRequests.Length == 0)
					{
						if (SPWebRequestSender.s_DequeueWnrPerfFixDisabled)
						{
							SPWebRequestSender.SPWebRequestSenderQueueItem spwebRequestSenderQueueItem3 = null;
							if (!this.m_rgwnr.IsEmpty && this.m_rgwnr.TryPeek(out spwebRequestSenderQueueItem3) && !spwebRequestSenderQueueItem3.CanSendToWnsNow)
							{
								Thread.Sleep(100);
							}
						}
					}
					else
					{
						int num = Math.Max((int)(settings.NotificationBatchTimeout - (uint)((int)spwebRequestSenderQueueItem2.WnsReponseTime.TotalMilliseconds)), 0);
						ULS.SendTraceTag(24932756U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Wns notification - begin wait with wait handles count = " + unsignaledRequests.Length);
						int num2 = WaitHandle.WaitAny(unsignaledRequests, num);
						ULS.SendTraceTag(24932757U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Wns notification - end wait with wait handles result = " + num2);
						this.ProcessSignaledRequests(list2, list, settings);
					}
				}
			}
		}

		// Token: 0x0601FC4A RID: 130122 RVA: 0x00B01268 File Offset: 0x00AFF468
		private bool SendRequestAsync(SPWebRequestSender.SPWebRequestSenderQueueItem wnr, List<SPWebRequestSender.SPWebRequestSenderQueueItem> rgwnrProcessed, ISPWnsConfigurationSettings settings)
		{
			long num = Convert.ToInt64((DateTime.UtcNow - wnr.EnqueueTime).TotalSeconds);
			if (num > 60L)
			{
				ULS.SendTraceTag(24932758U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns notification queue wait time - {0} seconds", new object[] { num });
			}
			try
			{
				wnr.WebRequest.ContentLength = (long)((wnr.RequestPayload != null) ? wnr.RequestPayload.Length : 0);
				ULS.SendTraceTag(24932759U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotification={0}] Calling BeginGetRequestStream - Channel={1}", new object[]
				{
					wnr.ToString(),
					wnr.WebRequest.RequestUri.ToString()
				});
				using (new SPMonitoredScope(0U, ULSCat.msoulscat_WSS_Alerts, TraceSeverity.Verbose, "SPWnsNotificationMgr.BeginGetRequestStream", new ISPScopedPerformanceMonitor[0]))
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
			catch (WebException ex)
			{
				wnr.HandleWebException(ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(24932760U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failure sending Wns notification. {0} Exception: {1}", new object[]
				{
					wnr.ToString(),
					ex2.ToString()
				});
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

		// Token: 0x0601FC4B RID: 130123 RVA: 0x00B01424 File Offset: 0x00AFF624
		private void ProcessSignaledRequests(List<SPWebRequestSender.SPWebRequestSenderQueueItem> workingSet, List<SPWebRequestSender.SPWebRequestSenderQueueItem> rgwnrProcessed, ISPWnsConfigurationSettings settings)
		{
			int i = 0;
			while (i < workingSet.Count)
			{
				SPWebRequestSender.SPWebRequestSenderQueueItem spwebRequestSenderQueueItem = workingSet[i];
				if (spwebRequestSenderQueueItem.RequestSendReceiveStatus == SPWebRequestSendState.GetRequestStream)
				{
					if (spwebRequestSenderQueueItem.Result == null)
					{
						ULS.SendTraceTag(24932761U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] wnr.RequestStreamResult=null.", new object[] { spwebRequestSenderQueueItem.ToString() });
						workingSet.RemoveAt(i);
						continue;
					}
					if (spwebRequestSenderQueueItem.Result.IsCompleted)
					{
						if (!this.EndSendRequestAsync(spwebRequestSenderQueueItem, rgwnrProcessed, settings) || spwebRequestSenderQueueItem.Error)
						{
							workingSet.RemoveAt(i);
							continue;
						}
						continue;
					}
				}
				else if (spwebRequestSenderQueueItem.RequestSendReceiveStatus == SPWebRequestSendState.GetResponse)
				{
					if (spwebRequestSenderQueueItem.Result == null)
					{
						ULS.SendTraceTag(24932762U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] wnr.Result=null.", new object[] { spwebRequestSenderQueueItem.ToString() });
						workingSet.RemoveAt(i);
						continue;
					}
					if (spwebRequestSenderQueueItem.Result.IsCompleted)
					{
						this.ProcessResponse(spwebRequestSenderQueueItem, rgwnrProcessed, settings);
						workingSet.RemoveAt(i);
						continue;
					}
				}
				if (spwebRequestSenderQueueItem.WnsReponseTime.TotalMilliseconds > settings.NotificationBatchTimeout)
				{
					spwebRequestSenderQueueItem.MarkResponseReceived();
					spwebRequestSenderQueueItem.WebRequest.Abort();
					spwebRequestSenderQueueItem.HandleWebException(new WebException("Request timedout", WebExceptionStatus.Timeout));
					rgwnrProcessed.Add(spwebRequestSenderQueueItem);
					workingSet.RemoveAt(i);
				}
				else
				{
					i++;
				}
			}
			this.PostProcessWnsResponses(rgwnrProcessed);
		}

		// Token: 0x0601FC4C RID: 130124 RVA: 0x00B0157C File Offset: 0x00AFF77C
		private bool EndSendRequestAsync(SPWebRequestSender.SPWebRequestSenderQueueItem wnr, List<SPWebRequestSender.SPWebRequestSenderQueueItem> rgwnrProcessed, ISPWnsConfigurationSettings settings)
		{
			try
			{
				ULS.SendTraceTag(24932763U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotification={0}] Calling EndGetRequestStream", new object[] { wnr.ToString() });
				using (Stream stream = wnr.WebRequest.EndGetRequestStream(wnr.Result))
				{
					if (wnr.RequestPayload != null && wnr.RequestPayload.Length > 0)
					{
						stream.Write(wnr.RequestPayload, 0, wnr.RequestPayload.Length);
					}
				}
				ULS.SendTraceTag(24932764U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotification={0}] Calling BeginGetResponse", new object[] { wnr.ToString() });
				wnr.Result = wnr.WebRequest.BeginGetResponse(null, null);
				wnr.RequestSendReceiveStatus = SPWebRequestSendState.GetResponse;
				wnr.RestartWaitTimer();
			}
			catch (WebException ex)
			{
				wnr.HandleWebException(ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(24932765U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}]Failure sending Wns notification. Exception: {1}", new object[]
				{
					wnr.ToString(),
					ex2.ToString()
				});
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

		// Token: 0x0601FC4D RID: 130125 RVA: 0x00B016CC File Offset: 0x00AFF8CC
		private void PostProcessWnsResponses(List<SPWebRequestSender.SPWebRequestSenderQueueItem> rgwnrProcessed)
		{
			if (rgwnrProcessed == null || rgwnrProcessed.Count == 0)
			{
				return;
			}
			foreach (SPWebRequestSender.SPWebRequestSenderQueueItem spwebRequestSenderQueueItem in rgwnrProcessed)
			{
				spwebRequestSenderQueueItem.PostProcessResponse();
			}
			rgwnrProcessed.Clear();
		}

		// Token: 0x0601FC4E RID: 130126 RVA: 0x00B0172C File Offset: 0x00AFF92C
		private void ProcessResponse(SPWebRequestSender.SPWebRequestSenderQueueItem wnr, List<SPWebRequestSender.SPWebRequestSenderQueueItem> rgwnrProcessed, ISPWnsConfigurationSettings settings)
		{
			try
			{
				ULS.SendTraceTag(24932766U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotification={0}] Calling EndGetResponse", new object[] { wnr.ToString() });
				HttpWebResponse httpWebResponse = wnr.WebRequest.EndGetResponse(wnr.Result) as HttpWebResponse;
				wnr.Status = httpWebResponse.StatusCode;
				httpWebResponse.Close();
				wnr.MarkResponseReceived();
			}
			catch (WebException ex)
			{
				wnr.HandleWebException(ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(24932767U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] Failure getting Wns notification response. Exception: {1}", new object[]
				{
					wnr.ToString(),
					ex2.ToString()
				});
				wnr.MarkResponseReceived();
				wnr.Error = true;
			}
			rgwnrProcessed.Add(wnr);
		}

		// Token: 0x0601FC4F RID: 130127 RVA: 0x00B01804 File Offset: 0x00AFFA04
		private WaitHandle[] GetUnsignaledRequests(List<SPWebRequestSender.SPWebRequestSenderQueueItem> workingSet, out SPWebRequestSender.SPWebRequestSenderQueueItem maxWaitedRequest)
		{
			List<WaitHandle> list = new List<WaitHandle>();
			TimeSpan timeSpan = TimeSpan.MinValue;
			maxWaitedRequest = null;
			for (int i = 0; i < workingSet.Count; i++)
			{
				SPWebRequestSender.SPWebRequestSenderQueueItem spwebRequestSenderQueueItem = workingSet[i];
				IAsyncResult result = spwebRequestSenderQueueItem.Result;
				if (result != null)
				{
					TimeSpan wnsReponseTime = spwebRequestSenderQueueItem.WnsReponseTime;
					list.Add(result.AsyncWaitHandle);
					if (maxWaitedRequest == null || wnsReponseTime > timeSpan)
					{
						timeSpan = wnsReponseTime;
						maxWaitedRequest = spwebRequestSenderQueueItem;
					}
				}
				else
				{
					ULS.SendTraceTag(24932768U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "[WnsNotificationId={0}] - WaitHandle not found. State={1}", new object[]
					{
						spwebRequestSenderQueueItem.ToString(),
						spwebRequestSenderQueueItem.RequestSendReceiveStatus.ToString()
					});
				}
			}
			return list.ToArray();
		}

		// Token: 0x0601FC50 RID: 130128 RVA: 0x00B018BC File Offset: 0x00AFFABC
		private SPWebRequestSender.SPWebRequestSenderQueueItem DequeueNextWnsRequest()
		{
			ConcurrentQueue<SPWebRequestSender.SPWebRequestSenderQueueItem> rgwnr = this.m_rgwnr;
			SPWebRequestSender.SPWebRequestSenderQueueItem spwebRequestSenderQueueItem = null;
			if (rgwnr != null)
			{
				lock (this)
				{
					if (rgwnr.TryPeek(out spwebRequestSenderQueueItem) && spwebRequestSenderQueueItem.CanSendToWnsNow && rgwnr.TryDequeue(out spwebRequestSenderQueueItem))
					{
						return spwebRequestSenderQueueItem;
					}
				}
			}
			return null;
		}

		// Token: 0x0601FC51 RID: 130129 RVA: 0x00B01924 File Offset: 0x00AFFB24
		private void SleepTillNextWnrReady()
		{
			SPWebRequestSender.SPWebRequestSenderQueueItem spwebRequestSenderQueueItem = null;
			TimeSpan timeSpan = TimeSpan.Zero;
			if (!this.m_rgwnr.IsEmpty && this.m_rgwnr.TryPeek(out spwebRequestSenderQueueItem) && (timeSpan = spwebRequestSenderQueueItem.DurationToSendToWns) > TimeSpan.Zero)
			{
				Thread.Sleep(timeSpan.Add(SPWebRequestSender.TicksToMillisecondsRounddownCorrection));
			}
		}

		// Token: 0x04019F3E RID: 106302
		internal const int c_SleepMilliSecondsForInstantNotificationsDelay = 100;

		// Token: 0x04019F3F RID: 106303
		private ConcurrentQueue<SPWebRequestSender.SPWebRequestSenderQueueItem> m_rgwnr;

		// Token: 0x04019F40 RID: 106304
		private int m_currentFlushThreadsCount;

		// Token: 0x04019F41 RID: 106305
		internal static readonly TimeSpan TicksToMillisecondsRounddownCorrection = TimeSpan.FromMilliseconds(1.0);

		// Token: 0x04019F42 RID: 106306
		private static volatile bool s_DequeueWnrPerfFixDisabled = false;

		// Token: 0x04019F43 RID: 106307
		private ISPWnsConfigurationSettingsProvider m_settingsProvider;

		// Token: 0x02003554 RID: 13652
		private sealed class SPWebRequestSenderQueueItem
		{
			// Token: 0x0601FC54 RID: 130132 RVA: 0x00B01997 File Offset: 0x00AFFB97
			internal SPWebRequestSenderQueueItem(HttpWebRequest request, byte[] body, ISPWebRequestSendResponseHandler task, object taskContext)
			{
				this.Task = task;
				this.WebRequest = request;
				this.RequestPayload = body;
				this.TaskContext = taskContext;
			}

			// Token: 0x1700A333 RID: 41779
			// (get) Token: 0x0601FC55 RID: 130133 RVA: 0x00B019BC File Offset: 0x00AFFBBC
			// (set) Token: 0x0601FC56 RID: 130134 RVA: 0x00B019C4 File Offset: 0x00AFFBC4
			internal ISPWebRequestSendResponseHandler Task { get; private set; }

			// Token: 0x1700A334 RID: 41780
			// (get) Token: 0x0601FC57 RID: 130135 RVA: 0x00B019CD File Offset: 0x00AFFBCD
			// (set) Token: 0x0601FC58 RID: 130136 RVA: 0x00B019D5 File Offset: 0x00AFFBD5
			internal DateTime EnqueueTime { get; set; }

			// Token: 0x1700A335 RID: 41781
			// (get) Token: 0x0601FC59 RID: 130137 RVA: 0x00B019DE File Offset: 0x00AFFBDE
			// (set) Token: 0x0601FC5A RID: 130138 RVA: 0x00B019E6 File Offset: 0x00AFFBE6
			internal int DelayToSendSeconds { get; set; }

			// Token: 0x1700A336 RID: 41782
			// (get) Token: 0x0601FC5B RID: 130139 RVA: 0x00B019EF File Offset: 0x00AFFBEF
			// (set) Token: 0x0601FC5C RID: 130140 RVA: 0x00B019F7 File Offset: 0x00AFFBF7
			internal DateTime ResponseReceivedTime { get; set; }

			// Token: 0x1700A337 RID: 41783
			// (get) Token: 0x0601FC5D RID: 130141 RVA: 0x00B01A00 File Offset: 0x00AFFC00
			// (set) Token: 0x0601FC5E RID: 130142 RVA: 0x00B01A08 File Offset: 0x00AFFC08
			internal HttpWebRequest WebRequest { get; set; }

			// Token: 0x1700A338 RID: 41784
			// (get) Token: 0x0601FC5F RID: 130143 RVA: 0x00B01A11 File Offset: 0x00AFFC11
			// (set) Token: 0x0601FC60 RID: 130144 RVA: 0x00B01A19 File Offset: 0x00AFFC19
			internal byte[] RequestPayload { get; set; }

			// Token: 0x1700A339 RID: 41785
			// (get) Token: 0x0601FC61 RID: 130145 RVA: 0x00B01A22 File Offset: 0x00AFFC22
			// (set) Token: 0x0601FC62 RID: 130146 RVA: 0x00B01A2A File Offset: 0x00AFFC2A
			internal object TaskContext { get; set; }

			// Token: 0x1700A33A RID: 41786
			// (get) Token: 0x0601FC63 RID: 130147 RVA: 0x00B01A33 File Offset: 0x00AFFC33
			// (set) Token: 0x0601FC64 RID: 130148 RVA: 0x00B01A3B File Offset: 0x00AFFC3B
			internal WebException WebException { get; set; }

			// Token: 0x1700A33B RID: 41787
			// (get) Token: 0x0601FC65 RID: 130149 RVA: 0x00B01A44 File Offset: 0x00AFFC44
			// (set) Token: 0x0601FC66 RID: 130150 RVA: 0x00B01A4C File Offset: 0x00AFFC4C
			internal Exception GenericException { get; set; }

			// Token: 0x1700A33C RID: 41788
			// (get) Token: 0x0601FC67 RID: 130151 RVA: 0x00B01A55 File Offset: 0x00AFFC55
			// (set) Token: 0x0601FC68 RID: 130152 RVA: 0x00B01A5D File Offset: 0x00AFFC5D
			internal IAsyncResult Result { get; set; }

			// Token: 0x1700A33D RID: 41789
			// (get) Token: 0x0601FC69 RID: 130153 RVA: 0x00B01A66 File Offset: 0x00AFFC66
			// (set) Token: 0x0601FC6A RID: 130154 RVA: 0x00B01A6E File Offset: 0x00AFFC6E
			internal HttpStatusCode Status { get; set; }

			// Token: 0x1700A33E RID: 41790
			// (get) Token: 0x0601FC6B RID: 130155 RVA: 0x00B01A77 File Offset: 0x00AFFC77
			// (set) Token: 0x0601FC6C RID: 130156 RVA: 0x00B01A7F File Offset: 0x00AFFC7F
			internal WebExceptionStatus WebExceptionStatus { get; set; }

			// Token: 0x1700A33F RID: 41791
			// (get) Token: 0x0601FC6D RID: 130157 RVA: 0x00B01A88 File Offset: 0x00AFFC88
			// (set) Token: 0x0601FC6E RID: 130158 RVA: 0x00B01A90 File Offset: 0x00AFFC90
			internal NameValueCollection WnsResponseHeaders { get; set; }

			// Token: 0x1700A340 RID: 41792
			// (get) Token: 0x0601FC6F RID: 130159 RVA: 0x00B01A99 File Offset: 0x00AFFC99
			// (set) Token: 0x0601FC70 RID: 130160 RVA: 0x00B01AA1 File Offset: 0x00AFFCA1
			internal bool Error { get; set; }

			// Token: 0x1700A341 RID: 41793
			// (get) Token: 0x0601FC71 RID: 130161 RVA: 0x00B01AAA File Offset: 0x00AFFCAA
			// (set) Token: 0x0601FC72 RID: 130162 RVA: 0x00B01AB2 File Offset: 0x00AFFCB2
			internal SPWebRequestSendState RequestSendReceiveStatus { get; set; }

			// Token: 0x1700A342 RID: 41794
			// (get) Token: 0x0601FC73 RID: 130163 RVA: 0x00B01ABB File Offset: 0x00AFFCBB
			public TimeSpan Latency
			{
				get
				{
					return this.ResponseReceivedTime - this.EnqueueTime;
				}
			}

			// Token: 0x1700A343 RID: 41795
			// (get) Token: 0x0601FC74 RID: 130164 RVA: 0x00B01ACE File Offset: 0x00AFFCCE
			public TimeSpan WnsReponseTime
			{
				get
				{
					if (this.m_requestDurationTimer != null)
					{
						return this.m_requestDurationTimer.Elapsed;
					}
					return TimeSpan.MinValue;
				}
			}

			// Token: 0x1700A344 RID: 41796
			// (get) Token: 0x0601FC75 RID: 130165 RVA: 0x00B01AEC File Offset: 0x00AFFCEC
			public bool CanSendToWnsNow
			{
				get
				{
					return this.DelayToSendSeconds <= 0 || DateTime.UtcNow >= this.EnqueueTime.AddSeconds((double)this.DelayToSendSeconds);
				}
			}

			// Token: 0x1700A345 RID: 41797
			// (get) Token: 0x0601FC76 RID: 130166 RVA: 0x00B01B24 File Offset: 0x00AFFD24
			public TimeSpan DurationToSendToWns
			{
				get
				{
					DateTime dateTime = this.EnqueueTime.AddSeconds((double)this.DelayToSendSeconds);
					return dateTime - DateTime.UtcNow;
				}
			}

			// Token: 0x0601FC77 RID: 130167 RVA: 0x00B01B52 File Offset: 0x00AFFD52
			public void MarkRequestSent()
			{
				this.m_requestDurationTimer = Stopwatch.StartNew();
			}

			// Token: 0x0601FC78 RID: 130168 RVA: 0x00B01B5F File Offset: 0x00AFFD5F
			public void MarkResponseReceived()
			{
				if (this.m_requestDurationTimer != null)
				{
					this.m_requestDurationTimer.Stop();
				}
				this.ResponseReceivedTime = DateTime.UtcNow;
			}

			// Token: 0x0601FC79 RID: 130169 RVA: 0x00B01B7F File Offset: 0x00AFFD7F
			internal void RestartWaitTimer()
			{
				if (this.m_requestDurationTimer != null)
				{
					this.m_requestDurationTimer.Restart();
				}
			}

			// Token: 0x0601FC7A RID: 130170 RVA: 0x00B01B94 File Offset: 0x00AFFD94
			internal void PostProcessResponse()
			{
				SPWebRequestSendResult spwebRequestSendResult = new SPWebRequestSendResult
				{
					RequestSucceeded = !this.Error,
					ResponseStatus = this.Status,
					ResponseHeaders = this.WnsResponseHeaders,
					WebException = this.WebException,
					GenericException = this.GenericException,
					ServerResponseTime = this.WnsReponseTime,
					LatencySinceEnqueue = this.Latency
				};
				try
				{
					this.Task.PostProcessResponse(this.TaskContext, spwebRequestSendResult);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24932769U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Exception calling Task Handler's PostProcessResponse. [TaskHandlerType:{0}][Exception:{1}]", new object[]
					{
						(this.Task != null) ? this.Task.GetType().Name : "",
						ex.ToString()
					});
				}
			}

			// Token: 0x0601FC7B RID: 130171 RVA: 0x00B01C70 File Offset: 0x00AFFE70
			internal void HandleWebException(WebException e)
			{
				this.Error = true;
				this.WebException = e;
				this.WebExceptionStatus = e.Status;
				this.MarkResponseReceived();
				HttpWebResponse httpWebResponse = (HttpWebResponse)e.Response;
				if (httpWebResponse != null)
				{
					this.WnsResponseHeaders = new NameValueCollection(httpWebResponse.Headers);
					this.Status = httpWebResponse.StatusCode;
					return;
				}
				this.Status = HttpStatusCode.InternalServerError;
			}

			// Token: 0x04019F45 RID: 106309
			internal Stopwatch m_requestDurationTimer;
		}
	}
}
