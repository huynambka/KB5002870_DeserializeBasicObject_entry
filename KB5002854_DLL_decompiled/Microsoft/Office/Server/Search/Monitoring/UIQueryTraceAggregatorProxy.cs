using System;
using System.Collections.Generic;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class UIQueryTraceAggregatorProxy : QueryTraceAggregatorBase<MicrosoftSharePointProductsSharePointServerSearchTraceEventParser, UIQueryLatencyDataBuffer, AggregatedUIQueryLatencyDataBuffer, VerboseUIQueryLatencyDataBuffer>
{
	private QueryTagTraceAggregator m_queryTagAggregator;

	protected override string QueryHealthMonitoringComponent => "Overall";

	public UIQueryTraceAggregatorProxy(QueryTagTraceAggregator queryTagAggregator)
	{
		m_queryTagAggregator = queryTagAggregator;
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
	}

	public override void Flush(ILoggingProvider persist)
	{
		UIQueryLatencyDataBuffer uIQueryLatencyDataBuffer = null;
		try
		{
			while ((uIQueryLatencyDataBuffer = PopNextReadyBuffer()) != null)
			{
				SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)(object)SPFarm.Local.GetObject(uIQueryLatencyDataBuffer.ApplicationId);
				if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
				{
					continue;
				}
				DateTime eventTime = uIQueryLatencyDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				uIQueryLatencyDataBuffer.EventTime = eventTime;
				uIQueryLatencyDataBuffer.MachineName = Environment.MachineName;
				if (uIQueryLatencyDataBuffer.AggregatedQueryTimings.Count > 0)
				{
					bool flag = searchServiceApplicationProxy.RecordUIQueryDoneEvent(uIQueryLatencyDataBuffer);
					if (flag != searchServiceApplicationProxy.VerboseQueryMonitoring)
					{
						searchServiceApplicationProxy.VerboseQueryMonitoring = flag;
						((SPPersistedObject)searchServiceApplicationProxy).Update();
					}
				}
				uIQueryLatencyDataBuffer.AggregatedQueryTimings.Clear();
				uIQueryLatencyDataBuffer.VerboseQueryTimings.Clear();
			}
		}
		catch (Exception ex)
		{
			if (uIQueryLatencyDataBuffer != null)
			{
				PushBackReadyBuffer(uIQueryLatencyDataBuffer);
			}
			ULS.SendTraceTag(1684830258u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush UI query trace monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.UIQueryDone += onUIQueryDone;
	}

	private void onUIQueryDone(UIQueryDoneTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, UIQueryLatencyDataBuffer> activeBuffers)
		{
			Guid guid = new Guid(e.ApplicationId);
			Guid correlationId = new Guid(e.CorrelationId);
			SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)(object)SPFarm.Local.GetObject(guid);
			if (!activeBuffers.TryGetValue(guid, out var value))
			{
				value = new UIQueryLatencyDataBuffer
				{
					ApplicationId = guid
				};
				activeBuffers[guid] = value;
			}
			AggregatedUIQueryLatencyDataBuffer value2 = null;
			QueryHealthMonitoringSettingsWrapper queryHealthMonitoringSettingsWrapper = new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(guid, QueryHealthMonitoringComponent));
			VerboseQueryTagDataBuffer verboseBuffer = m_queryTagAggregator.GetVerboseBuffer(guid, correlationId);
			string key = e.ApplicationId;
			if (verboseBuffer != null && queryHealthMonitoringSettingsWrapper != null)
			{
				key = queryHealthMonitoringSettingsWrapper.GetAggregatedBufferKey(verboseBuffer);
			}
			if (!value.AggregatedQueryTimings.TryGetValue(key, out value2))
			{
				value2 = new AggregatedUIQueryLatencyDataBuffer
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
				}
				value.AggregatedQueryTimings[key] = value2;
			}
			value2.NumQueries++;
			value2.TotalQueryTimeMs += e.TotalQueryTimeMs;
			value2.ExclusiveWebpartTimeMs += e.ExclusiveWebpartTimeMs;
			value2.InclusiveWebpartTimeMs += e.InclusiveWebpartTimeMs;
			if (searchServiceApplicationProxy.VerboseQueryMonitoring || queryHealthMonitoringSettingsWrapper.ShouldLogVerboseQuery(verboseBuffer, e.TotalQueryTimeMs))
			{
				VerboseUIQueryLatencyDataBuffer value3 = new VerboseUIQueryLatencyDataBuffer
				{
					CorrelationId = correlationId,
					ApplicationId = guid,
					TotalQueryTimeMs = e.TotalQueryTimeMs,
					ExclusiveWebpartTimeMs = e.ExclusiveWebpartTimeMs,
					InclusiveWebpartTimeMs = e.InclusiveWebpartTimeMs,
					QueryTerms = e.QueryTerms,
					Url = e.Url
				};
				value.VerboseQueryTimings[correlationId.ToString()] = value3;
			}
		});
	}
}
