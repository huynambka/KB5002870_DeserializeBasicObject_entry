using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Events;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingLoadTrendAggregator : QueryThrottlingTrendAggregator
{
	private ConcurrentDictionary<Guid, DateTime> m_queriesReceived = new ConcurrentDictionary<Guid, DateTime>();

	private object m_queriesLock = new object();

	public QueryThrottlingLoadTrendAggregator(IQueryThrottlingGate gate)
		: base(gate)
	{
	}

	internal override QueryThrottlingMonitor CreateNewMonitor()
	{
		return new QueryThrottlingMonitor(ReadQueryThrottlingHistoryIntervalTimeout(), QueryThrottlingMonitor.MonitorMode.Sum);
	}

	protected override void RegisterParserEventHandler(TraceEventParser eventParser)
	{
		MicrosoftSharePointProductsSharePointServerSearchTraceEventParser val = (MicrosoftSharePointProductsSharePointServerSearchTraceEventParser)(object)((eventParser is MicrosoftSharePointProductsSharePointServerSearchTraceEventParser) ? eventParser : null);
		if (eventParser != null)
		{
			val.QPQueryStarted += OnQueryStart;
			val.QPQueryDone += OnQueryDone;
		}
		else
		{
			ULS.SendTraceTag(1439434u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "QueryThrottlingLoadTrendAggregator, not setting event parser. Recieved type {0}, expected {1}", ((object)eventParser).GetType().ToString(), typeof(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser).ToString());
		}
	}

	private void OnQueryStart(QPQueryStartedTraceEvent e)
	{
		try
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439435u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingLoadTrendAggregator: Received event: {0}", ((object)e).ToString());
			}
			if (ShouldProcessEvent(e.ApplicationId, e.NodeName) && !ShouldExcludeClientType(e.ClientType))
			{
				AddQueryStart(e.CorrelationId, e.TenantId);
			}
			else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439436u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingLatencyTrendAggregator: Not processing event");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1439437u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "Exception when processing QPQueryStartedTraceEvent {0}", Logs.ExceptionInfo(ex));
		}
	}

	private void OnQueryDone(QPQueryDoneTraceEvent e)
	{
		try
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439438u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingLoadTrendAggregator: Received event: {0}", ((object)e).ToString());
			}
			if (ShouldProcessEvent(e.ApplicationId, e.NodeName) && !ShouldExcludeClientType(e.ClientType))
			{
				AddQueryDone(e.CorrelationId, e.TenantId);
			}
			else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439439u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingLatencyTrendAggregator: Not processing event");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1439440u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "Exception when processing QPQueryDoneTraceEvent {0}", Logs.ExceptionInfo(ex));
		}
	}

	private void AddQueryStart(Guid correlationId, Guid tenantId)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439441u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingLoadTrendAggregator Adding monitor value {0}:{1}", correlationId, tenantId);
		}
		QueryThrottlingInputTrendKey key = new QueryThrottlingInputTrendKey(tenantId);
		GetOrAddMonitor(key, out var monitor);
		DateTime now = DateTime.Now;
		monitor.AddValue(now, 1f);
		AddQuery(correlationId, now);
	}

	private void AddQueryDone(Guid correlationId, Guid tenantId)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439442u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingLoadTrendAggregator Removing monitor value for {0}:{1}", correlationId, tenantId);
		}
		QueryThrottlingInputTrendKey key = new QueryThrottlingInputTrendKey(tenantId);
		QueryThrottlingMonitor monitor = GetMonitor(key);
		if (monitor != null)
		{
			if (RemoveQuery(correlationId, out var time))
			{
				monitor.RemoveValue(time, 1f);
				return;
			}
			ULS.SendTraceTag(1439443u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "QueryThrottlingLoadTrendAggregator Couldn't find query [{0}]", correlationId);
		}
	}

	private void AddQuery(Guid correlationId, DateTime time)
	{
		lock (m_queriesLock)
		{
			m_queriesReceived[correlationId] = time;
		}
	}

	private bool RemoveQuery(Guid correlationId, out DateTime time)
	{
		lock (m_queriesLock)
		{
			return m_queriesReceived.TryRemove(correlationId, out time);
		}
	}
}
