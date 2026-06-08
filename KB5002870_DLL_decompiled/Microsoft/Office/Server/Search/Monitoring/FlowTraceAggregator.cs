using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.SFEvents;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class FlowTraceAggregator : QueryTraceAggregatorBase<MicrosoftOfficeServerSearchTraceEventParser, FlowLatencyDataBuffer, AggregatedFlowLatencyDataBuffer, VerboseFlowLatencyDataBuffer>
{
	private string perMinuteFlowLatencyTableName = "Search_PerMinuteFlowLatency";

	private string verboseFlowLatencyTableName = "Search_VerboseFlowLatency";

	private string verboseOperatorLatencyTableName = "Search_VerboseOperatorLatency";

	private string[] queryTableNames;

	private QueryTagTraceAggregator m_queryTagAggregator;

	private List<SPColumnDefinition> perMinuteFlowLatencyColumnCache = new List<SPColumnDefinition>();

	private List<SPColumnDefinition> verboseFlowLatencyColumnCache = new List<SPColumnDefinition>();

	private List<SPColumnDefinition> verboseOperatorLatencyColumnCache = new List<SPColumnDefinition>();

	private IList<SPColumnDefinition> perMinuteFlowLatencyColumns
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			if (perMinuteFlowLatencyColumnCache.Count == 0)
			{
				perMinuteFlowLatencyColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				perMinuteFlowLatencyColumnCache.Add(new SPColumnDefinition("TenantId", SqlDbType.NVarChar, 1024));
				perMinuteFlowLatencyColumnCache.Add(new SPColumnDefinition("ApplicationType", SqlDbType.NVarChar, 1024));
				perMinuteFlowLatencyColumnCache.Add(new SPColumnDefinition("ResultPageUrl", SqlDbType.NVarChar, 4000));
				perMinuteFlowLatencyColumnCache.Add(new SPColumnDefinition("ImsFlow", SqlDbType.NVarChar, 1024));
				perMinuteFlowLatencyColumnCache.Add(new SPColumnDefinition("CustomTags", SqlDbType.NVarChar, 4000));
				perMinuteFlowLatencyColumnCache.Add(new SPColumnDefinition("FlowName", SqlDbType.NVarChar, 1024));
				perMinuteFlowLatencyColumnCache.Add(new SPColumnDefinition("NumQueries", SqlDbType.Int));
				perMinuteFlowLatencyColumnCache.Add(new SPColumnDefinition("TotalTimeMs", SqlDbType.Int));
			}
			return perMinuteFlowLatencyColumnCache;
		}
	}

	private IList<SPColumnDefinition> verboseFlowLatencyColumns
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			if (verboseFlowLatencyColumnCache.Count == 0)
			{
				verboseFlowLatencyColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				verboseFlowLatencyColumnCache.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
				verboseFlowLatencyColumnCache.Add(new SPColumnDefinition("FlowName", SqlDbType.NVarChar, 4000));
				verboseFlowLatencyColumnCache.Add(new SPColumnDefinition("TimeMs", SqlDbType.Int));
				verboseFlowLatencyColumnCache.Add(new SPColumnDefinition("QueryTerms", SqlDbType.NVarChar, 4000));
			}
			return verboseFlowLatencyColumnCache;
		}
	}

	private IList<SPColumnDefinition> verboseOperatorLatencyColumns
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			if (verboseOperatorLatencyColumnCache.Count == 0)
			{
				verboseOperatorLatencyColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				verboseOperatorLatencyColumnCache.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
				verboseOperatorLatencyColumnCache.Add(new SPColumnDefinition("FlowName", SqlDbType.NVarChar, 4000));
				verboseOperatorLatencyColumnCache.Add(new SPColumnDefinition("OperatorName", SqlDbType.NVarChar, 4000));
				verboseOperatorLatencyColumnCache.Add(new SPColumnDefinition("TimeMs", SqlDbType.Int));
				verboseOperatorLatencyColumnCache.Add(new SPColumnDefinition("QueryTerms", SqlDbType.NVarChar, 4000));
			}
			return verboseOperatorLatencyColumnCache;
		}
	}

	protected override string QueryHealthMonitoringComponent => "Flow";

	protected override string[] QueryTableNames
	{
		get
		{
			if (queryTableNames == null)
			{
				queryTableNames = new string[2] { perMinuteFlowLatencyTableName, verboseFlowLatencyTableName };
			}
			return queryTableNames;
		}
	}

	public FlowTraceAggregator(QueryTagTraceAggregator queryTagAggregator)
	{
		m_queryTagAggregator = queryTagAggregator;
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable(perMinuteFlowLatencyTableName, perMinuteFlowLatencyColumns);
		persist.CreateTable(verboseFlowLatencyTableName, verboseFlowLatencyColumns);
		persist.CreateTable(verboseOperatorLatencyTableName, verboseOperatorLatencyColumns);
	}

	public override void Flush(ILoggingProvider persist)
	{
		FlowLatencyDataBuffer flowLatencyDataBuffer = null;
		try
		{
			while ((flowLatencyDataBuffer = PopNextReadyBuffer()) != null)
			{
				DateTime eventTime = flowLatencyDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				foreach (AggregatedFlowLatencyDataBuffer value in flowLatencyDataBuffer.AggregatedQueryTimings.Values)
				{
					persist.WriteDataRowToServer(perMinuteFlowLatencyTableName, perMinuteFlowLatencyColumns, eventTime, Environment.MachineName, new object[9]
					{
						value.ApplicationId,
						((object)value.TenantId) ?? ((object)DBNull.Value),
						((object)value.ApplicationType) ?? ((object)DBNull.Value),
						((object)value.ResultPageUrl) ?? ((object)DBNull.Value),
						((object)value.ImsFlow) ?? ((object)DBNull.Value),
						((object)value.CustomTags) ?? ((object)DBNull.Value),
						value.FlowName,
						value.Executions,
						value.TotalTimeMs
					});
				}
				flowLatencyDataBuffer.AggregatedQueryTimings.Clear();
				foreach (VerboseFlowLatencyDataBuffer value2 in flowLatencyDataBuffer.VerboseQueryTimings.Values)
				{
					eventTime = value2.EventTime;
					eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
					persist.WriteDataRowToServer(verboseFlowLatencyTableName, verboseFlowLatencyColumns, eventTime, value2.MachineName, new object[5] { value2.ApplicationId, value2.CorrelationId, value2.FlowName, value2.TimeMs, value2.QueryTerms });
				}
				flowLatencyDataBuffer.VerboseQueryTimings.Clear();
				if (flowLatencyDataBuffer.VerboseOperatorLatencies.Count <= 0)
				{
					continue;
				}
				foreach (VerboseOperatorLatencyDataBuffer verboseOperatorLatency in flowLatencyDataBuffer.VerboseOperatorLatencies)
				{
					persist.WriteDataRowToServer(verboseOperatorLatencyTableName, verboseOperatorLatencyColumns, flowLatencyDataBuffer.EventTime, verboseOperatorLatency.MachineName, new object[6]
					{
						verboseOperatorLatency.ApplicationId,
						verboseOperatorLatency.CorrelationId,
						verboseOperatorLatency.FlowName,
						verboseOperatorLatency.OperatorName,
						verboseOperatorLatency.TimeMs,
						(!string.IsNullOrEmpty(verboseOperatorLatency.QueryTerms) && verboseOperatorLatency.QueryTerms.Length > 4000) ? verboseOperatorLatency.QueryTerms.Substring(0, 4000) : verboseOperatorLatency.QueryTerms
					});
				}
				flowLatencyDataBuffer.VerboseOperatorLatencies.Clear();
			}
		}
		catch (Exception ex)
		{
			if (flowLatencyDataBuffer != null)
			{
				PushBackReadyBuffer(flowLatencyDataBuffer);
			}
			ULS.SendTraceTag(538717u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush query trace monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftOfficeServerSearchTraceEventParser parser)
	{
		parser.Search_SearchFlowDone += onFlowDone;
		parser.Search_SearchOperatorDone += onOperatorDone;
	}

	private void onFlowDone(Search_SearchFlowDoneTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, FlowLatencyDataBuffer> activeBuffers)
		{
			Guid guid = new Guid(e.ApplicationId);
			Guid correlationId = new Guid(e.CorrelationId);
			if (!activeBuffers.TryGetValue(guid, out var value))
			{
				value = new FlowLatencyDataBuffer
				{
					ApplicationId = guid
				};
				activeBuffers[guid] = value;
			}
			AggregatedFlowLatencyDataBuffer value2 = null;
			QueryHealthMonitoringSettingsWrapper queryHealthMonitoringSettingsWrapper = new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(guid, QueryHealthMonitoringComponent));
			VerboseQueryTagDataBuffer verboseBuffer = m_queryTagAggregator.GetVerboseBuffer(guid, correlationId);
			string text = e.ApplicationId;
			if (verboseBuffer != null && queryHealthMonitoringSettingsWrapper != null)
			{
				text = queryHealthMonitoringSettingsWrapper.GetAggregatedBufferKey(verboseBuffer);
			}
			text += e.FlowName;
			if (!value.AggregatedQueryTimings.TryGetValue(text, out value2))
			{
				value2 = new AggregatedFlowLatencyDataBuffer
				{
					ApplicationId = guid,
					FlowName = e.FlowName
				};
				if (verboseBuffer != null && queryHealthMonitoringSettingsWrapper != null)
				{
					value2.TenantId = queryHealthMonitoringSettingsWrapper.GetTenantId(verboseBuffer);
					value2.ApplicationType = queryHealthMonitoringSettingsWrapper.GetApplicationType(verboseBuffer);
					value2.ResultPageUrl = queryHealthMonitoringSettingsWrapper.GetResultPageUrl(verboseBuffer);
					value2.ImsFlow = queryHealthMonitoringSettingsWrapper.GetImsFlow(verboseBuffer);
					value2.CustomTags = queryHealthMonitoringSettingsWrapper.GetCustomTags(verboseBuffer);
				}
				value.AggregatedQueryTimings[text] = value2;
			}
			value2.Executions++;
			value2.TotalTimeMs += e.TimeMs;
			if (TraceDiagnosticsProvider.IsVerboseQueryMonitoringEnabled(guid) || queryHealthMonitoringSettingsWrapper.ShouldLogVerboseQuery(verboseBuffer, e.TimeMs))
			{
				VerboseFlowLatencyDataBuffer verboseFlowLatencyDataBuffer = new VerboseFlowLatencyDataBuffer
				{
					CorrelationId = correlationId,
					ApplicationId = guid,
					TimeMs = e.TimeMs,
					QueryTerms = e.QueryTerms,
					FlowName = e.FlowName,
					MachineName = e.FlowMachine
				};
				value.VerboseQueryTimings[correlationId.ToString() + verboseFlowLatencyDataBuffer.FlowName] = verboseFlowLatencyDataBuffer;
			}
		});
	}

	private void onOperatorDone(Search_SearchOperatorDoneTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, FlowLatencyDataBuffer> activeBuffers)
		{
			Guid guid = new Guid(e.ApplicationId);
			if (!activeBuffers.TryGetValue(guid, out var value))
			{
				value = new FlowLatencyDataBuffer
				{
					ApplicationId = guid
				};
				activeBuffers[guid] = value;
			}
			if (TraceDiagnosticsProvider.IsVerboseQueryMonitoringEnabled(guid))
			{
				value.VerboseOperatorLatencies.Add(new VerboseOperatorLatencyDataBuffer
				{
					CorrelationId = ((TraceEvent)e).ActivityId,
					ApplicationId = guid,
					TimeMs = e.TimeMs,
					QueryTerms = e.QueryTerms,
					FlowName = e.FlowName,
					OperatorName = e.OperatorName,
					MachineName = e.FlowMachine
				});
			}
		});
	}
}
