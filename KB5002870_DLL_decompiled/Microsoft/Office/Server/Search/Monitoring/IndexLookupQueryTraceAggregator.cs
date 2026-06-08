using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.SFEvents;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class IndexLookupQueryTraceAggregator : QueryTraceAggregatorBase<MicrosoftOfficeServerSearchTraceEventParser, IndexLookupQueryLatencyDataBuffer, AggregatedIndexLookupQueryLatencyDataBuffer, VerboseIndexLookupQueryLatencyDataBuffer>
{
	private const string PerMinuteLatencyTableName = "Search_PerMinuteIndexLookupQueryLatency";

	private const string VerboseLatencyTableName = "Search_VerboseIndexLookupQueryLatency";

	private string[] queryTableNames;

	private QueryTagTraceAggregator m_queryTagAggregator;

	private readonly List<SPColumnDefinition> perMinuteLatencyColumnCache = new List<SPColumnDefinition>();

	private readonly List<SPColumnDefinition> verboseLatencyColumnCache = new List<SPColumnDefinition>();

	private IList<SPColumnDefinition> PerMinuteLatencyColumns
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			if (perMinuteLatencyColumnCache.Count == 0)
			{
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("TenantId", SqlDbType.NVarChar, 1024));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("ApplicationType", SqlDbType.NVarChar, 1024));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("ResultPageUrl", SqlDbType.NVarChar, 4000));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("ImsFlow", SqlDbType.NVarChar, 1024));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("CustomTags", SqlDbType.NVarChar, 4000));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("NumQueries", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("TotalQueryTimeMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("FirstPassMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("SecondPassMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("TangoTimeMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("MergeTimeMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("QueryLookupMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("DocSumLookupMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("AverageQueuingTimeMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("AverageTransferTimeMs", SqlDbType.Int));
			}
			return perMinuteLatencyColumnCache;
		}
	}

	private IList<SPColumnDefinition> VerboseLatencyColumns
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			if (verboseLatencyColumnCache.Count == 0)
			{
				verboseLatencyColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("NodeName", SqlDbType.NVarChar, 256));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("TotalQueryTimeMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("QueryTree", SqlDbType.NVarChar, 4000));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("OperationType", SqlDbType.Bit));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("FirstPassMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("SecondPassMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("TangoTimeMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("MergeTimeMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("QueryLookupMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("DocSumLookupMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("AverageQueuingTimeMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("AverageTransferTimeMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("TotalHits", SqlDbType.BigInt));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("TotalHitsWithDuplicates", SqlDbType.BigInt));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("TotalBytesReceived", SqlDbType.BigInt));
			}
			return verboseLatencyColumnCache;
		}
	}

	protected override string QueryHealthMonitoringComponent => "IndexEngine";

	protected override string[] QueryTableNames
	{
		get
		{
			if (queryTableNames == null)
			{
				queryTableNames = new string[2] { "Search_PerMinuteIndexLookupQueryLatency", "Search_VerboseIndexLookupQueryLatency" };
			}
			return queryTableNames;
		}
	}

	public IndexLookupQueryTraceAggregator(QueryTagTraceAggregator queryTagAggregator)
	{
		m_queryTagAggregator = queryTagAggregator;
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable("Search_PerMinuteIndexLookupQueryLatency", PerMinuteLatencyColumns);
		persist.CreateTable("Search_VerboseIndexLookupQueryLatency", VerboseLatencyColumns);
	}

	public override void Flush(ILoggingProvider persist)
	{
		IndexLookupQueryLatencyDataBuffer indexLookupQueryLatencyDataBuffer = null;
		try
		{
			while ((indexLookupQueryLatencyDataBuffer = PopNextReadyBuffer()) != null)
			{
				DateTime eventTime = indexLookupQueryLatencyDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				foreach (AggregatedIndexLookupQueryLatencyDataBuffer value in indexLookupQueryLatencyDataBuffer.AggregatedQueryTimings.Values)
				{
					persist.WriteDataRowToServer("Search_PerMinuteIndexLookupQueryLatency", PerMinuteLatencyColumns, eventTime, Environment.MachineName, new object[16]
					{
						indexLookupQueryLatencyDataBuffer.ApplicationId,
						((object)value.TenantId) ?? ((object)DBNull.Value),
						((object)value.ApplicationType) ?? ((object)DBNull.Value),
						((object)value.ResultPageUrl) ?? ((object)DBNull.Value),
						((object)value.ImsFlow) ?? ((object)DBNull.Value),
						((object)value.CustomTags) ?? ((object)DBNull.Value),
						value.NumQueries,
						value.TotalQueryTimeMs,
						value.FirstPassMs,
						value.SecondPassMs,
						value.TangoTimeMs,
						value.MergeTimeMs,
						value.QueryLookupMs,
						value.DocSumLookupMs,
						value.AverageQueuingTimeMs,
						value.AverageTransferTimeMs
					});
				}
				foreach (VerboseIndexLookupQueryLatencyDataBuffer value2 in indexLookupQueryLatencyDataBuffer.VerboseQueryTimings.Values)
				{
					eventTime = value2.EventTime;
					eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
					persist.WriteDataRowToServer("Search_VerboseIndexLookupQueryLatency", VerboseLatencyColumns, eventTime, Environment.MachineName, new object[17]
					{
						indexLookupQueryLatencyDataBuffer.ApplicationId, value2.NodeName, value2.CorrelationId, value2.TotalQueryTimeMs, value2.QueryTree, value2.OperationType, value2.FirstPassMs, value2.SecondPassMs, value2.TangoTimeMs, value2.MergeTimeMs,
						value2.QueryLookupMs, value2.DocSumLookupMs, value2.AverageQueuingTimeMs, value2.AverageTransferTimeMs, value2.TotalHits, value2.TotalHitsWithDuplicates, value2.TotalBytesReceived
					});
				}
				indexLookupQueryLatencyDataBuffer.AggregatedQueryTimings.Clear();
				indexLookupQueryLatencyDataBuffer.VerboseQueryTimings.Clear();
			}
		}
		catch (Exception ex)
		{
			if (indexLookupQueryLatencyDataBuffer != null)
			{
				PushBackReadyBuffer(indexLookupQueryLatencyDataBuffer);
			}
			ULS.SendTraceTag(602783u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush query trace monitoring data for IndexLookupQueryTraceAggregator. {0}", new object[1] { ex }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftOfficeServerSearchTraceEventParser parser)
	{
		parser.Search_SPQueryLookup += OnIndexLookupDone;
	}

	private void OnIndexLookupDone(Search_SPQueryLookupTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, IndexLookupQueryLatencyDataBuffer> activeBuffers)
		{
			Guid applicationId = e.ApplicationId;
			Guid correlationId = e.CorrelationId;
			if (!activeBuffers.TryGetValue(applicationId, out var value))
			{
				IndexLookupQueryLatencyDataBuffer indexLookupQueryLatencyDataBuffer = new IndexLookupQueryLatencyDataBuffer
				{
					ApplicationId = applicationId
				};
				value = (activeBuffers[applicationId] = indexLookupQueryLatencyDataBuffer);
			}
			bool flag = string.Equals(e.OperationType, "Query", StringComparison.InvariantCultureIgnoreCase);
			QueryHealthMonitoringSettingsWrapper queryHealthMonitoringSettingsWrapper = new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(applicationId, QueryHealthMonitoringComponent));
			VerboseQueryTagDataBuffer verboseBuffer = m_queryTagAggregator.GetVerboseBuffer(applicationId, correlationId);
			if (flag)
			{
				AggregatedIndexLookupQueryLatencyDataBuffer value2 = null;
				string key = applicationId.ToString();
				if (verboseBuffer != null && queryHealthMonitoringSettingsWrapper != null)
				{
					key = queryHealthMonitoringSettingsWrapper.GetAggregatedBufferKey(verboseBuffer);
				}
				if (!value.AggregatedQueryTimings.TryGetValue(key, out value2))
				{
					value2 = new AggregatedIndexLookupQueryLatencyDataBuffer
					{
						ApplicationId = applicationId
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
				value2.TotalQueryTimeMs += Convert.ToInt32(e.TotalMarsLookupTime);
				value2.FirstPassMs += Convert.ToInt32(e.FirstPassTime);
				value2.SecondPassMs += Convert.ToInt32(e.SecondPassTime);
				value2.TangoTimeMs += Convert.ToInt32(e.TangoTime);
				value2.MergeTimeMs += Convert.ToInt32(e.MergeTime);
				value2.QueryLookupMs += Convert.ToInt32(e.QueryLookupTime);
				value2.DocSumLookupMs += Convert.ToInt32(e.DocSumLookupTime);
				value2.AverageQueuingTimeMs += Convert.ToInt32(e.AverageQueuingTime);
				value2.AverageTransferTimeMs += Convert.ToInt32(e.AverageTransferTime);
			}
			if (TraceDiagnosticsProvider.IsVerboseQueryMonitoringEnabled(applicationId) || queryHealthMonitoringSettingsWrapper.ShouldLogVerboseQuery(verboseBuffer, Convert.ToInt32(e.TotalMarsLookupTime)))
			{
				VerboseIndexLookupQueryLatencyDataBuffer value3 = new VerboseIndexLookupQueryLatencyDataBuffer
				{
					ApplicationId = applicationId,
					NodeName = e.NodeName,
					CorrelationId = correlationId,
					TotalQueryTimeMs = Convert.ToInt32(e.TotalMarsLookupTime),
					QueryTree = string.Empty,
					OperationType = flag,
					FirstPassMs = Convert.ToInt32(e.FirstPassTime),
					SecondPassMs = Convert.ToInt32(e.SecondPassTime),
					TangoTimeMs = Convert.ToInt32(e.TangoTime),
					MergeTimeMs = Convert.ToInt32(e.MergeTime),
					QueryLookupMs = Convert.ToInt32(e.QueryLookupTime),
					DocSumLookupMs = Convert.ToInt32(e.DocSumLookupTime),
					AverageQueuingTimeMs = Convert.ToInt32(e.AverageQueuingTime),
					AverageTransferTimeMs = Convert.ToInt32(e.AverageTransferTime),
					TotalHits = e.TotalHits,
					TotalHitsWithDuplicates = e.TotalHitsWithDuplicates,
					TotalBytesReceived = e.TotalBytesReceived
				};
				value.VerboseQueryTimings[correlationId.ToString()] = value3;
			}
		});
	}
}
