using System;
using System.Collections.Generic;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class OMQueryTraceAggregatorProxy : QueryTraceAggregatorBase<MicrosoftSharePointProductsSharePointServerSearchTraceEventParser, OMQueryLatencyDataBuffer, AggregatedOMQueryLatencyDataBuffer, VerboseOMQueryLatencyDataBuffer>
{
	private QueryTagTraceAggregator m_queryTagAggregator;

	protected override string QueryHealthMonitoringComponent => "Overall";

	public OMQueryTraceAggregatorProxy(QueryTagTraceAggregator queryTagAggregator)
	{
		m_queryTagAggregator = queryTagAggregator;
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
	}

	public override void Flush(ILoggingProvider persist)
	{
		OMQueryLatencyDataBuffer oMQueryLatencyDataBuffer = null;
		try
		{
			while ((oMQueryLatencyDataBuffer = PopNextReadyBuffer()) != null)
			{
				SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)(object)SPFarm.Local.GetObject(oMQueryLatencyDataBuffer.ApplicationId);
				if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
				{
					continue;
				}
				DateTime eventTime = oMQueryLatencyDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				oMQueryLatencyDataBuffer.EventTime = eventTime;
				oMQueryLatencyDataBuffer.MachineName = Environment.MachineName;
				if (oMQueryLatencyDataBuffer.AggregatedQueryTimings.Count > 0)
				{
					bool flag = searchServiceApplicationProxy.RecordOMQueryDoneEvent(oMQueryLatencyDataBuffer);
					if (flag != searchServiceApplicationProxy.VerboseQueryMonitoring)
					{
						searchServiceApplicationProxy.VerboseQueryMonitoring = flag;
						((SPPersistedObject)searchServiceApplicationProxy).Update();
					}
				}
				oMQueryLatencyDataBuffer.AggregatedQueryTimings.Clear();
				oMQueryLatencyDataBuffer.VerboseQueryTimings.Clear();
			}
		}
		catch (Exception ex)
		{
			if (oMQueryLatencyDataBuffer != null)
			{
				PushBackReadyBuffer(oMQueryLatencyDataBuffer);
			}
			ULS.SendTraceTag(1684830003u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush UI query trace monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.OMQueryDone += onOMQueryDone;
	}

	private void onOMQueryDone(OMQueryDoneTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, OMQueryLatencyDataBuffer> activeBuffers)
		{
			Guid guid = new Guid(e.ApplicationId);
			Guid correlationId = new Guid(e.CorrelationId);
			SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)(object)SPFarm.Local.GetObject(guid);
			if (!activeBuffers.TryGetValue(guid, out var value))
			{
				value = new OMQueryLatencyDataBuffer
				{
					ApplicationId = guid
				};
				activeBuffers[guid] = value;
			}
			AggregatedOMQueryLatencyDataBuffer value2 = null;
			QueryHealthMonitoringSettingsWrapper queryHealthMonitoringSettingsWrapper = new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(guid, QueryHealthMonitoringComponent));
			VerboseQueryTagDataBuffer verboseBuffer = m_queryTagAggregator.GetVerboseBuffer(guid, correlationId);
			string key = e.ApplicationId;
			if (verboseBuffer != null && queryHealthMonitoringSettingsWrapper != null)
			{
				key = queryHealthMonitoringSettingsWrapper.GetAggregatedBufferKey(verboseBuffer);
			}
			if (!value.AggregatedQueryTimings.TryGetValue(key, out value2))
			{
				value2 = new AggregatedOMQueryLatencyDataBuffer
				{
					ApplicationId = guid
				};
				if (verboseBuffer != null && queryHealthMonitoringSettingsWrapper != null)
				{
					value2.TenantId = queryHealthMonitoringSettingsWrapper.GetTenantId(verboseBuffer);
					value2.ApplicationType = queryHealthMonitoringSettingsWrapper.GetApplicationType(verboseBuffer);
					value2.ResultPageUrl = queryHealthMonitoringSettingsWrapper.GetResultPageUrl(verboseBuffer);
					value2.ImsFlow = queryHealthMonitoringSettingsWrapper.GetImsFlow(verboseBuffer);
					value2.CustomTags = queryHealthMonitoringSettingsWrapper.GetCustomTags(verboseBuffer);
					value2.Constellation = queryHealthMonitoringSettingsWrapper.GetConstellation(verboseBuffer);
				}
				value.AggregatedQueryTimings[key] = value2;
			}
			value2.NumQueries++;
			value2.TotalQueryTimeMs += e.TotalQueryTimeMs;
			value2.IMSProxyTimeMs += e.IMSProxyTimeMs;
			value2.QPTimeMs += e.QPTimeMs;
			QueryHealthMonitoringSettingsWrapper queryHealthMonitoringSettingsWrapper2 = new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(guid, "Trend"));
			string key2 = e.ApplicationId;
			if (verboseBuffer != null && queryHealthMonitoringSettingsWrapper2 != null)
			{
				key2 = queryHealthMonitoringSettingsWrapper2.GetAggregatedBufferKey(verboseBuffer);
			}
			int num = e.TotalQueryTimeMs / queryHealthMonitoringSettingsWrapper2.LatencyTrendBucketMs * queryHealthMonitoringSettingsWrapper2.LatencyTrendBucketMs;
			Dictionary<int, AggregatedOMQueryLatencyDataBuffer> value3 = null;
			if (!value.bucketedQueryTimings.TryGetValue(key2, out value3))
			{
				value3 = new Dictionary<int, AggregatedOMQueryLatencyDataBuffer>();
				value.bucketedQueryTimings[key2] = value3;
			}
			AggregatedOMQueryLatencyDataBuffer value4 = null;
			if (!value3.TryGetValue(num, out value4))
			{
				value4 = new AggregatedOMQueryLatencyDataBuffer
				{
					ApplicationId = guid
				};
				if (verboseBuffer != null && queryHealthMonitoringSettingsWrapper2 != null)
				{
					value4.TenantId = queryHealthMonitoringSettingsWrapper2.GetTenantId(verboseBuffer);
					value4.ApplicationType = queryHealthMonitoringSettingsWrapper2.GetApplicationType(verboseBuffer);
					value4.ResultPageUrl = queryHealthMonitoringSettingsWrapper2.GetResultPageUrl(verboseBuffer);
					value4.ImsFlow = queryHealthMonitoringSettingsWrapper2.GetImsFlow(verboseBuffer);
					value4.CustomTags = queryHealthMonitoringSettingsWrapper2.GetCustomTags(verboseBuffer);
					value4.Constellation = queryHealthMonitoringSettingsWrapper2.GetConstellation(verboseBuffer);
				}
				value4.TotalQueryTimeMs = num;
				value4.IMSProxyTimeMs = 0;
				value4.QPTimeMs = 0;
				value3[num] = value4;
			}
			value4.NumQueries++;
			if (searchServiceApplicationProxy.VerboseQueryMonitoring || queryHealthMonitoringSettingsWrapper.ShouldLogVerboseQuery(verboseBuffer, e.TotalQueryTimeMs))
			{
				VerboseOMQueryLatencyDataBuffer value5 = new VerboseOMQueryLatencyDataBuffer
				{
					CorrelationId = correlationId,
					ApplicationId = guid,
					TotalQueryTimeMs = e.TotalQueryTimeMs,
					IMSProxyTimeMs = e.IMSProxyTimeMs,
					QPTimeMs = e.QPTimeMs,
					QueryTerms = e.QueryTerms,
					QPMachine = e.QPMachine,
					NumHitsRequested = e.NumHitsRequested,
					Constellation = e.Constellation
				};
				value.VerboseQueryTimings[correlationId.ToString()] = value5;
			}
		});
	}
}
