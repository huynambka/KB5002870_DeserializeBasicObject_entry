using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal sealed class SPRequestsProfiler
{
	private static SPRequestsProfiler m_Instance = new SPRequestsProfiler();

	private int m_TotalResponseTime;

	private int m_TotalNumberOfResponsedReqeust;

	private int m_IncomingRate;

	private int m_ResponseRate;

	private int m_RejectRate;

	private int m_NumOfConcurrentRequest;

	private int m_CumulativeRejectRequests;

	private int m_CumulativeRejectRequestsInCurrentPeriod;

	private int m_RequestUsageCount;

	private int m_UserEngagementUsageCount;

	private int m_AuditingEventRecordCount;

	private ConcurrentDictionary<string, int> m_AuditingEventsRecordCounts = new ConcurrentDictionary<string, int>();

	public static SPRequestsProfiler Local => m_Instance;

	public int ResponseTime
	{
		get
		{
			if (m_TotalNumberOfResponsedReqeust != 0)
			{
				return m_TotalResponseTime / m_TotalNumberOfResponsedReqeust;
			}
			return 0;
		}
	}

	public int ResponsedRate => m_ResponseRate;

	public int IncomingRate => m_IncomingRate;

	public int RejectRate => m_RejectRate;

	public int NumOfConcurrentRequest => m_NumOfConcurrentRequest;

	public int NumOfThrottledRequest => m_CumulativeRejectRequests;

	public int NumOfThrottledRequestsInCurrentPeriod => m_CumulativeRejectRequestsInCurrentPeriod;

	public int RequestUsageCount => m_RequestUsageCount;

	public int UserEngagementUsageCount => m_UserEngagementUsageCount;

	public int AuditingEventRecordCount => m_AuditingEventRecordCount;

	private SPRequestsProfiler()
	{
	}

	public void RequestBegin()
	{
		Interlocked.Increment(ref m_IncomingRate);
	}

	public void RequestUsageLogged()
	{
		Interlocked.Increment(ref m_RequestUsageCount);
	}

	public void UserEngagementUsageLogged()
	{
		Interlocked.Increment(ref m_UserEngagementUsageCount);
	}

	public void AuditingEventRecordLogged(string eventOperation)
	{
		m_AuditingEventsRecordCounts.AddOrUpdate(eventOperation, 1, (string k, int v) => v + 1);
		Interlocked.Increment(ref m_AuditingEventRecordCount);
	}

	public IEnumerable<KeyValuePair<string, int>> GetAuditingEventRecordCounts()
	{
		foreach (KeyValuePair<string, int> auditingEventsRecordCount in m_AuditingEventsRecordCounts)
		{
			yield return auditingEventsRecordCount;
		}
	}

	public void ResetCumulativeRejectRequestsInCurrentPeriod()
	{
		Interlocked.Exchange(ref m_CumulativeRejectRequestsInCurrentPeriod, 0);
	}

	public void RequestReject()
	{
		Interlocked.Increment(ref m_RejectRate);
		Interlocked.Increment(ref m_CumulativeRejectRequests);
		Interlocked.Increment(ref m_CumulativeRejectRequestsInCurrentPeriod);
		string text = string.Empty;
		for (SPMonitoredScope sPMonitoredScope = SPMonitoredScope.Current; sPMonitoredScope != null; sPMonitoredScope = sPMonitoredScope.Parent)
		{
			SPCurrentOperationCounter monitor = sPMonitoredScope.GetMonitor<SPCurrentOperationCounter>();
			if (monitor != null)
			{
				m_NumOfConcurrentRequest = (int)monitor.Value - 1;
				break;
			}
		}
		HttpContext current = HttpContext.Current;
		if (current != null && current.Request != null)
		{
			text = SPAlternateUrl.ContextUri.OriginalString;
		}
		ULS.SendTraceTag(892744306u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "The request {0} has been throttled", text);
	}

	public void RequestEnd()
	{
		Interlocked.Increment(ref m_ResponseRate);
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
					ULS.SendTraceTag(892744307u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Over flow happens {0}", ex.Message);
				}
				Interlocked.Add(ref m_TotalResponseTime, num);
				Interlocked.Increment(ref m_TotalNumberOfResponsedReqeust);
			}
			SPCurrentOperationCounter monitor2 = withoutCreating.GetMonitor<SPCurrentOperationCounter>();
			if (monitor2 != null)
			{
				Interlocked.Exchange(ref m_NumOfConcurrentRequest, (int)monitor2.Value - 1);
			}
		}
		else
		{
			ULS.SendTraceTag(892744308u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot get the SPMonitoredScope for the request ");
		}
	}

	public void Reset()
	{
		Interlocked.Exchange(ref m_IncomingRate, 0);
		Interlocked.Exchange(ref m_ResponseRate, 0);
		Interlocked.Exchange(ref m_RejectRate, 0);
		Interlocked.Exchange(ref m_TotalResponseTime, 0);
		Interlocked.Exchange(ref m_TotalNumberOfResponsedReqeust, 0);
	}

	public string DumpInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Incoming Rate:");
		stringBuilder.Append(m_IncomingRate);
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("Responsed Rate:");
		stringBuilder.Append(m_ResponseRate);
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("Response Time");
		stringBuilder.Append(ResponseTime);
		stringBuilder.Append(Environment.NewLine);
		return stringBuilder.ToString();
	}
}
