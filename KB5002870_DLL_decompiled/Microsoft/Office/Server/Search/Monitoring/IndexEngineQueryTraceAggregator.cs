using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.SFEvents;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class IndexEngineQueryTraceAggregator : QueryTraceAggregatorBase<MicrosoftOfficeServerSearchTraceEventParser, IndexEngineQueryLatencyDataBuffer, AggregatedIndexEngineQueryLatencyDataBuffer, VerboseIndexEngineQueryLatencyDataBuffer>
{
	private const string PerMinuteLatencyTableName = "Search_PerMinuteIndexEngineQueryLatency";

	private const string VerboseLatencyTableName = "Search_VerboseIndexEngineQueryLatency";

	private const int MinutesToKeepPendingQueries = 3;

	private string[] queryTableNames;

	private QueryTagTraceAggregator m_queryTagAggregator;

	private Dictionary<DateTime, HashSet<string>> pendingQueries = new Dictionary<DateTime, HashSet<string>>();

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
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			if (perMinuteLatencyColumnCache.Count == 0)
			{
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("TenantId", SqlDbType.NVarChar, 1024));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("ApplicationType", SqlDbType.NVarChar, 1024));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("ResultPageUrl", SqlDbType.NVarChar, 4000));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("ImsFlow", SqlDbType.NVarChar, 1024));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("CustomTags", SqlDbType.NVarChar, 4000));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("NumLookups", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("NumDocSums", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("LookupMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("RecallMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("RankStage1Ms", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("RankStage2Ms", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("AggregatorsMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("FinalSortMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("LookupBytesRead", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("LookupNumReads", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("DocSumMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("DocSumBytesRead", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("DocSumNumReads", SqlDbType.Int));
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
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			if (verboseLatencyColumnCache.Count == 0)
			{
				verboseLatencyColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("NodeName", SqlDbType.NVarChar, 256));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("LookupMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("RecallMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("RankStage1Ms", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("RankStage2Ms", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("AggregatorsMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("FinalSortMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("LookupBytesRead", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("LookupNumReads", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("NumLookups", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("DocSumMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("DocSumBytesRead", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("DocSumNumReads", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("NumDocSums", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("LookupTimingsReceived", SqlDbType.Bit));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("DocSumTimingsReceived", SqlDbType.Bit));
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
				queryTableNames = new string[2] { "Search_PerMinuteIndexEngineQueryLatency", "Search_VerboseIndexEngineQueryLatency" };
			}
			return queryTableNames;
		}
	}

	public IndexEngineQueryTraceAggregator(QueryTagTraceAggregator queryTagAggregator)
	{
		m_queryTagAggregator = queryTagAggregator;
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable("Search_PerMinuteIndexEngineQueryLatency", PerMinuteLatencyColumns);
		persist.CreateTable("Search_VerboseIndexEngineQueryLatency", VerboseLatencyColumns);
	}

	public override void Flush(ILoggingProvider persist)
	{
		MovePendingBuffersToActiveBuffers();
		IndexEngineQueryLatencyDataBuffer indexEngineQueryLatencyDataBuffer = null;
		try
		{
			while ((indexEngineQueryLatencyDataBuffer = PopNextReadyBuffer()) != null)
			{
				DateTime eventTime = indexEngineQueryLatencyDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				foreach (AggregatedIndexEngineQueryLatencyDataBuffer value in indexEngineQueryLatencyDataBuffer.AggregatedQueryTimings.Values)
				{
					persist.WriteDataRowToServer("Search_PerMinuteIndexEngineQueryLatency", PerMinuteLatencyColumns, eventTime, Environment.MachineName, new object[19]
					{
						indexEngineQueryLatencyDataBuffer.ApplicationId,
						((object)value.TenantId) ?? ((object)DBNull.Value),
						((object)value.ApplicationType) ?? ((object)DBNull.Value),
						((object)value.ResultPageUrl) ?? ((object)DBNull.Value),
						((object)value.ImsFlow) ?? ((object)DBNull.Value),
						((object)value.CustomTags) ?? ((object)DBNull.Value),
						value.NumLookups,
						value.NumDocSums,
						value.LookupMs,
						value.RecallMs,
						value.RankStage1Ms,
						value.RankStage2Ms,
						value.AggregatorsMs,
						value.FinalSortMs,
						value.LookupBytesRead,
						value.LookupNumReads,
						value.DocSumMs,
						value.DocSumBytesRead,
						value.DocSumNumReads
					});
				}
				foreach (VerboseIndexEngineQueryLatencyDataBuffer value2 in indexEngineQueryLatencyDataBuffer.VerboseQueryTimings.Values)
				{
					eventTime = value2.EventTime;
					eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
					persist.WriteDataRowToServer("Search_VerboseIndexEngineQueryLatency", VerboseLatencyColumns, eventTime, Environment.MachineName, new object[18]
					{
						indexEngineQueryLatencyDataBuffer.ApplicationId, value2.NodeName, value2.CorrelationId, value2.LookupMs, value2.RecallMs, value2.RankStage1Ms, value2.RankStage2Ms, value2.AggregatorsMs, value2.FinalSortMs, value2.LookupBytesRead,
						value2.LookupNumReads, value2.NumLookups, value2.DocSumMs, value2.DocSumBytesRead, value2.DocSumNumReads, value2.NumDocSums, value2.LookupTimingsReceived, value2.DocSumTimingsReceived
					});
				}
				indexEngineQueryLatencyDataBuffer.AggregatedQueryTimings.Clear();
				indexEngineQueryLatencyDataBuffer.VerboseQueryTimings.Clear();
			}
			List<DateTime> list = new List<DateTime>();
			foreach (DateTime key in pendingQueries.Keys)
			{
				DateTime utcNow = DateTime.UtcNow;
				TimeSpan timeSpan = new TimeSpan(0, 3, 0);
				if (utcNow.Subtract(key) > timeSpan)
				{
					list.Add(key);
				}
			}
			foreach (DateTime item in list)
			{
				pendingQueries.Remove(item);
			}
		}
		catch (Exception ex)
		{
			if (indexEngineQueryLatencyDataBuffer != null)
			{
				PushBackReadyBuffer(indexEngineQueryLatencyDataBuffer);
			}
			ULS.SendTraceTag(1120209u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush query trace monitoring data for IndexEngineQueryTraceAggregator. {0}", new object[1] { ex }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftOfficeServerSearchTraceEventParser parser)
	{
		parser.Search_FsLookup += OnIndexEngineLookupDone;
		parser.Search_FsDocSum += OnIndexEngineDocSumDone;
	}

	private void OnIndexEngineLookupDone(Search_FsLookupTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, IndexEngineQueryLatencyDataBuffer> activeBuffers)
		{
			Guid guid = (string.IsNullOrEmpty(e.ApplicationId) ? Guid.Empty : new Guid(e.ApplicationId));
			Guid guid2 = new Guid(e.CorrelationId);
			if (!activeBuffers.TryGetValue(guid, out var value))
			{
				IndexEngineQueryLatencyDataBuffer indexEngineQueryLatencyDataBuffer = new IndexEngineQueryLatencyDataBuffer
				{
					ApplicationId = guid
				};
				value = (activeBuffers[guid] = indexEngineQueryLatencyDataBuffer);
			}
			AggregatedIndexEngineQueryLatencyDataBuffer value2 = null;
			QueryHealthMonitoringSettingsWrapper queryHealthMonitoringSettingsWrapper = new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(guid, QueryHealthMonitoringComponent));
			VerboseQueryTagDataBuffer verboseBuffer = m_queryTagAggregator.GetVerboseBuffer(guid, guid2);
			if (guid2 != Guid.Empty)
			{
				string key = guid.ToString();
				if (verboseBuffer != null && queryHealthMonitoringSettingsWrapper != null)
				{
					key = queryHealthMonitoringSettingsWrapper.GetAggregatedBufferKey(verboseBuffer);
				}
				if (!value.AggregatedQueryTimings.TryGetValue(key, out value2))
				{
					value2 = new AggregatedIndexEngineQueryLatencyDataBuffer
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
				value2.NumLookups++;
				value2.LookupMs += (int)e.Total;
				value2.RecallMs += (int)e.Recall;
				value2.RankStage1Ms += (int)e.RankStage1;
				value2.RankStage2Ms += (int)e.RankStage2;
				value2.AggregatorsMs += (int)e.Aggregators;
				value2.FinalSortMs += (int)e.FinalSort;
				value2.LookupBytesRead += (int)e.BytesRead;
				value2.LookupNumReads += (int)e.NumReads;
			}
			DateTime eventTime = value.EventTime;
			eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
			HashSet<string> value3 = null;
			if (!pendingQueries.TryGetValue(eventTime, out value3))
			{
				value3 = new HashSet<string>();
				pendingQueries.Add(eventTime, value3);
			}
			string eventKey = GetEventKey(guid2, e.NodeName);
			value3.Add(eventKey);
			if (TraceDiagnosticsProvider.IsVerboseQueryMonitoringEnabled(guid) || queryHealthMonitoringSettingsWrapper.ShouldLogVerboseQuery(verboseBuffer, (int)e.Total))
			{
				VerboseIndexEngineQueryLatencyDataBuffer verboseIndexEngineQueryLatencyDataBuffer = GetPendingBuffer(guid, eventKey);
				if (verboseIndexEngineQueryLatencyDataBuffer == null)
				{
					verboseIndexEngineQueryLatencyDataBuffer = new VerboseIndexEngineQueryLatencyDataBuffer
					{
						NodeName = e.NodeName,
						CorrelationId = guid2,
						ApplicationId = guid
					};
				}
				verboseIndexEngineQueryLatencyDataBuffer.LookupMs += (int)e.Total;
				verboseIndexEngineQueryLatencyDataBuffer.LookupTimingsReceived = true;
				verboseIndexEngineQueryLatencyDataBuffer.RecallMs += (int)e.Recall;
				verboseIndexEngineQueryLatencyDataBuffer.RankStage1Ms += (int)e.RankStage1;
				verboseIndexEngineQueryLatencyDataBuffer.RankStage2Ms += (int)e.RankStage2;
				verboseIndexEngineQueryLatencyDataBuffer.AggregatorsMs += (int)e.Aggregators;
				verboseIndexEngineQueryLatencyDataBuffer.FinalSortMs += (int)e.FinalSort;
				verboseIndexEngineQueryLatencyDataBuffer.LookupBytesRead += (int)e.BytesRead;
				verboseIndexEngineQueryLatencyDataBuffer.LookupNumReads += (int)e.NumReads;
				verboseIndexEngineQueryLatencyDataBuffer.NumLookups++;
				AddPendingBuffer(guid, eventKey, verboseIndexEngineQueryLatencyDataBuffer);
			}
		});
	}

	private void OnIndexEngineDocSumDone(Search_FsDocSumTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, IndexEngineQueryLatencyDataBuffer> activeBuffers)
		{
			Guid guid = (string.IsNullOrEmpty(e.ApplicationId) ? Guid.Empty : new Guid(e.ApplicationId));
			Guid correlationId = new Guid(e.CorrelationId);
			if (!activeBuffers.TryGetValue(guid, out var value))
			{
				IndexEngineQueryLatencyDataBuffer indexEngineQueryLatencyDataBuffer = new IndexEngineQueryLatencyDataBuffer
				{
					ApplicationId = guid
				};
				value = (activeBuffers[guid] = indexEngineQueryLatencyDataBuffer);
			}
			bool flag = false;
			foreach (HashSet<string> value3 in pendingQueries.Values)
			{
				if (value3.Contains(GetEventKey(correlationId, e.NodeName)))
				{
					flag = true;
					break;
				}
			}
			QueryHealthMonitoringSettingsWrapper queryHealthMonitoringSettingsWrapper = new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(guid, QueryHealthMonitoringComponent));
			VerboseQueryTagDataBuffer verboseBuffer = m_queryTagAggregator.GetVerboseBuffer(guid, correlationId);
			if (flag)
			{
				AggregatedIndexEngineQueryLatencyDataBuffer value2 = null;
				string key = guid.ToString();
				if (verboseBuffer != null && queryHealthMonitoringSettingsWrapper != null)
				{
					key = queryHealthMonitoringSettingsWrapper.GetAggregatedBufferKey(verboseBuffer);
				}
				if (!value.AggregatedQueryTimings.TryGetValue(key, out value2))
				{
					value2 = new AggregatedIndexEngineQueryLatencyDataBuffer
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
				value2.NumDocSums++;
				value2.DocSumMs += (int)e.Total;
				value2.DocSumBytesRead += (int)e.BytesRead;
				value2.DocSumNumReads += (int)e.NumReads;
			}
			if (TraceDiagnosticsProvider.IsVerboseQueryMonitoringEnabled(guid) || queryHealthMonitoringSettingsWrapper.ShouldLogVerboseQuery(verboseBuffer, (int)e.Total))
			{
				string eventKey = GetEventKey(correlationId, e.NodeName);
				VerboseIndexEngineQueryLatencyDataBuffer verboseIndexEngineQueryLatencyDataBuffer = GetPendingBuffer(guid, eventKey);
				if (verboseIndexEngineQueryLatencyDataBuffer == null)
				{
					verboseIndexEngineQueryLatencyDataBuffer = new VerboseIndexEngineQueryLatencyDataBuffer
					{
						ApplicationId = guid,
						NodeName = e.NodeName,
						CorrelationId = correlationId
					};
				}
				verboseIndexEngineQueryLatencyDataBuffer.DocSumTimingsReceived = true;
				verboseIndexEngineQueryLatencyDataBuffer.DocSumMs += (int)e.Total;
				verboseIndexEngineQueryLatencyDataBuffer.DocSumBytesRead += (int)e.BytesRead;
				verboseIndexEngineQueryLatencyDataBuffer.DocSumNumReads += (int)e.NumReads;
				verboseIndexEngineQueryLatencyDataBuffer.NumDocSums++;
				value.VerboseQueryTimings[correlationId.ToString()] = verboseIndexEngineQueryLatencyDataBuffer;
				RemovePendingBuffer(guid, eventKey);
			}
		});
	}

	private string GetEventKey(Guid correlationId, string nodeName)
	{
		return correlationId.ToString() + nodeName;
	}
}
