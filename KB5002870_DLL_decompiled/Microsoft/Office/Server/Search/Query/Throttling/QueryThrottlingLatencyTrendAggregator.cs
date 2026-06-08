using System;
using System.Diagnostics;
using System.Diagnostics.Events;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingLatencyTrendAggregator : QueryThrottlingTrendAggregator
{
	public QueryThrottlingLatencyTrendAggregator(IQueryThrottlingGate gate)
		: base(gate)
	{
		base.NumMonitorValuesThreshold = ReadNumQueriesThreshold();
	}

	protected override void RegisterParserEventHandler(TraceEventParser eventParser)
	{
		MicrosoftSharePointProductsSharePointServerSearchTraceEventParser val = (MicrosoftSharePointProductsSharePointServerSearchTraceEventParser)(object)((eventParser is MicrosoftSharePointProductsSharePointServerSearchTraceEventParser) ? eventParser : null);
		if (eventParser != null)
		{
			val.QPQueryDone += OnQueryDone;
			return;
		}
		ULS.SendTraceTag(1439429u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "QueryThrottlingLatencyTrendAggregator, not setting event parser. Recieved type {0}, expected {1}", ((object)eventParser).GetType().ToString(), typeof(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser).ToString());
	}

	private void OnQueryDone(QPQueryDoneTraceEvent e)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439430u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingLatencyTrendAggregator: Received event: {0}", ((object)e).ToString());
			}
			string clientType = e.ClientType;
			if (ShouldProcessEvent(e.ApplicationId, e.NodeName) && !ShouldExcludeClientType(clientType))
			{
				Guid tenantId = e.TenantId;
				base.Gate.ThrottlingComponent.ThrottlingCache.GetTier(tenantId, clientType, out var tier);
				AddLatencyValue(tenantId, tier, e.TimeMs);
			}
			else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439431u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingLatencyTrendAggregator: Not processing event");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1439432u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "Exception when processing QPQueryDoneTraceEvent {0}", Logs.ExceptionInfo(ex));
		}
	}

	private void AddLatencyValue(Guid tenantid, QueryThrottlingTier tier, int latency)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439433u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingLatencyTrendAggregator Adding monitor value {0},{1}:{2}", tenantid, tier, latency);
		}
		QueryThrottlingInputTrendKey key = new QueryThrottlingInputTrendKey(tenantid, tier);
		GetOrAddMonitor(key, out var monitor);
		monitor.AddValue(DateTime.Now, latency);
	}
}
