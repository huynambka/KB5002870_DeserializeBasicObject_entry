using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FE0 RID: 4064
	internal sealed class SPRequestsProfiler
	{
		// Token: 0x0600A515 RID: 42261 RVA: 0x00433027 File Offset: 0x00431227
		private SPRequestsProfiler()
		{
		}

		// Token: 0x17003221 RID: 12833
		// (get) Token: 0x0600A516 RID: 42262 RVA: 0x0043303A File Offset: 0x0043123A
		public static SPRequestsProfiler Local
		{
			get
			{
				return SPRequestsProfiler.m_Instance;
			}
		}

		// Token: 0x17003222 RID: 12834
		// (get) Token: 0x0600A517 RID: 42263 RVA: 0x00433041 File Offset: 0x00431241
		public int ResponseTime
		{
			get
			{
				if (this.m_TotalNumberOfResponsedReqeust != 0)
				{
					return this.m_TotalResponseTime / this.m_TotalNumberOfResponsedReqeust;
				}
				return 0;
			}
		}

		// Token: 0x17003223 RID: 12835
		// (get) Token: 0x0600A518 RID: 42264 RVA: 0x0043305A File Offset: 0x0043125A
		public int ResponsedRate
		{
			get
			{
				return this.m_ResponseRate;
			}
		}

		// Token: 0x17003224 RID: 12836
		// (get) Token: 0x0600A519 RID: 42265 RVA: 0x00433062 File Offset: 0x00431262
		public int IncomingRate
		{
			get
			{
				return this.m_IncomingRate;
			}
		}

		// Token: 0x17003225 RID: 12837
		// (get) Token: 0x0600A51A RID: 42266 RVA: 0x0043306A File Offset: 0x0043126A
		public int RejectRate
		{
			get
			{
				return this.m_RejectRate;
			}
		}

		// Token: 0x17003226 RID: 12838
		// (get) Token: 0x0600A51B RID: 42267 RVA: 0x00433072 File Offset: 0x00431272
		public int NumOfConcurrentRequest
		{
			get
			{
				return this.m_NumOfConcurrentRequest;
			}
		}

		// Token: 0x17003227 RID: 12839
		// (get) Token: 0x0600A51C RID: 42268 RVA: 0x0043307A File Offset: 0x0043127A
		public int NumOfThrottledRequest
		{
			get
			{
				return this.m_CumulativeRejectRequests;
			}
		}

		// Token: 0x17003228 RID: 12840
		// (get) Token: 0x0600A51D RID: 42269 RVA: 0x00433082 File Offset: 0x00431282
		public int NumOfThrottledRequestsInCurrentPeriod
		{
			get
			{
				return this.m_CumulativeRejectRequestsInCurrentPeriod;
			}
		}

		// Token: 0x17003229 RID: 12841
		// (get) Token: 0x0600A51E RID: 42270 RVA: 0x0043308A File Offset: 0x0043128A
		public int RequestUsageCount
		{
			get
			{
				return this.m_RequestUsageCount;
			}
		}

		// Token: 0x1700322A RID: 12842
		// (get) Token: 0x0600A51F RID: 42271 RVA: 0x00433092 File Offset: 0x00431292
		public int UserEngagementUsageCount
		{
			get
			{
				return this.m_UserEngagementUsageCount;
			}
		}

		// Token: 0x1700322B RID: 12843
		// (get) Token: 0x0600A520 RID: 42272 RVA: 0x0043309A File Offset: 0x0043129A
		public int AuditingEventRecordCount
		{
			get
			{
				return this.m_AuditingEventRecordCount;
			}
		}

		// Token: 0x0600A521 RID: 42273 RVA: 0x004330A2 File Offset: 0x004312A2
		public void RequestBegin()
		{
			Interlocked.Increment(ref this.m_IncomingRate);
		}

		// Token: 0x0600A522 RID: 42274 RVA: 0x004330B0 File Offset: 0x004312B0
		public void RequestUsageLogged()
		{
			Interlocked.Increment(ref this.m_RequestUsageCount);
		}

		// Token: 0x0600A523 RID: 42275 RVA: 0x004330BE File Offset: 0x004312BE
		public void UserEngagementUsageLogged()
		{
			Interlocked.Increment(ref this.m_UserEngagementUsageCount);
		}

		// Token: 0x0600A524 RID: 42276 RVA: 0x004330D1 File Offset: 0x004312D1
		public void AuditingEventRecordLogged(string eventOperation)
		{
			this.m_AuditingEventsRecordCounts.AddOrUpdate(eventOperation, 1, (string k, int v) => v + 1);
			Interlocked.Increment(ref this.m_AuditingEventRecordCount);
		}

		// Token: 0x0600A525 RID: 42277 RVA: 0x00433298 File Offset: 0x00431498
		public IEnumerable<KeyValuePair<string, int>> GetAuditingEventRecordCounts()
		{
			foreach (KeyValuePair<string, int> eventCount in this.m_AuditingEventsRecordCounts)
			{
				yield return eventCount;
			}
			yield break;
		}

		// Token: 0x0600A526 RID: 42278 RVA: 0x004332B5 File Offset: 0x004314B5
		public void ResetCumulativeRejectRequestsInCurrentPeriod()
		{
			Interlocked.Exchange(ref this.m_CumulativeRejectRequestsInCurrentPeriod, 0);
		}

		// Token: 0x0600A527 RID: 42279 RVA: 0x004332C4 File Offset: 0x004314C4
		public void RequestReject()
		{
			Interlocked.Increment(ref this.m_RejectRate);
			Interlocked.Increment(ref this.m_CumulativeRejectRequests);
			Interlocked.Increment(ref this.m_CumulativeRejectRequestsInCurrentPeriod);
			string text = string.Empty;
			for (SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current; spmonitoredScope != null; spmonitoredScope = spmonitoredScope.Parent)
			{
				SPCurrentOperationCounter monitor = spmonitoredScope.GetMonitor<SPCurrentOperationCounter>();
				if (monitor != null)
				{
					this.m_NumOfConcurrentRequest = (int)monitor.Value - 1;
					break;
				}
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && httpContext.Request != null)
			{
				text = SPAlternateUrl.ContextUri.OriginalString;
			}
			ULS.SendTraceTag(892744306U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "The request {0} has been throttled", new object[] { text });
		}

		// Token: 0x0600A528 RID: 42280 RVA: 0x00433370 File Offset: 0x00431570
		public void RequestEnd()
		{
			Interlocked.Increment(ref this.m_ResponseRate);
			SPMonitoredScope withoutCreating = SPThreadContext.GetWithoutCreating<SPMonitoredScope>();
			if (withoutCreating != null)
			{
				SPExecutionTimeCounter monitor = withoutCreating.GetMonitor<SPExecutionTimeCounter>();
				if (monitor != null)
				{
					int num = 0;
					try
					{
						num = Convert.ToInt32(monitor.ElapsedTime.TotalMilliseconds);
					}
					catch (OverflowException ex)
					{
						num = int.MaxValue;
						ULS.SendTraceTag(892744307U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Over flow happens {0}", new object[] { ex.Message });
					}
					Interlocked.Add(ref this.m_TotalResponseTime, num);
					Interlocked.Increment(ref this.m_TotalNumberOfResponsedReqeust);
				}
				SPCurrentOperationCounter monitor2 = withoutCreating.GetMonitor<SPCurrentOperationCounter>();
				if (monitor2 != null)
				{
					Interlocked.Exchange(ref this.m_NumOfConcurrentRequest, (int)monitor2.Value - 1);
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(892744308U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot get the SPMonitoredScope for the request ");
			}
		}

		// Token: 0x0600A529 RID: 42281 RVA: 0x00433454 File Offset: 0x00431654
		public void Reset()
		{
			Interlocked.Exchange(ref this.m_IncomingRate, 0);
			Interlocked.Exchange(ref this.m_ResponseRate, 0);
			Interlocked.Exchange(ref this.m_RejectRate, 0);
			Interlocked.Exchange(ref this.m_TotalResponseTime, 0);
			Interlocked.Exchange(ref this.m_TotalNumberOfResponsedReqeust, 0);
		}

		// Token: 0x0600A52A RID: 42282 RVA: 0x004334A4 File Offset: 0x004316A4
		public string DumpInfo()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Incoming Rate:");
			stringBuilder.Append(this.m_IncomingRate);
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("Responsed Rate:");
			stringBuilder.Append(this.m_ResponseRate);
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("Response Time");
			stringBuilder.Append(this.ResponseTime);
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x04005F35 RID: 24373
		private static SPRequestsProfiler m_Instance = new SPRequestsProfiler();

		// Token: 0x04005F36 RID: 24374
		private int m_TotalResponseTime;

		// Token: 0x04005F37 RID: 24375
		private int m_TotalNumberOfResponsedReqeust;

		// Token: 0x04005F38 RID: 24376
		private int m_IncomingRate;

		// Token: 0x04005F39 RID: 24377
		private int m_ResponseRate;

		// Token: 0x04005F3A RID: 24378
		private int m_RejectRate;

		// Token: 0x04005F3B RID: 24379
		private int m_NumOfConcurrentRequest;

		// Token: 0x04005F3C RID: 24380
		private int m_CumulativeRejectRequests;

		// Token: 0x04005F3D RID: 24381
		private int m_CumulativeRejectRequestsInCurrentPeriod;

		// Token: 0x04005F3E RID: 24382
		private int m_RequestUsageCount;

		// Token: 0x04005F3F RID: 24383
		private int m_UserEngagementUsageCount;

		// Token: 0x04005F40 RID: 24384
		private int m_AuditingEventRecordCount;

		// Token: 0x04005F41 RID: 24385
		private ConcurrentDictionary<string, int> m_AuditingEventsRecordCounts = new ConcurrentDictionary<string, int>();
	}
}
