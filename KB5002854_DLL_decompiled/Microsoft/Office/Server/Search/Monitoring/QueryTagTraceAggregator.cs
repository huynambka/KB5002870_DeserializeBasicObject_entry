using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class QueryTagTraceAggregator : QueryTraceAggregatorBase<MicrosoftSharePointProductsSharePointServerSearchTraceEventParser, QueryTagDataBuffer, AggregatedQueryTagDataBuffer, VerboseQueryTagDataBuffer>
{
	private string perMinuteTagTableName = "Search_PerMinuteQueryTags";

	private string verboseTagTableName = "Search_VerboseQueryTags";

	private string[] queryTableNames;

	private List<SPColumnDefinition> perMinuteTagColumnCache = new List<SPColumnDefinition>();

	private List<SPColumnDefinition> verboseTagColumnCache = new List<SPColumnDefinition>();

	private List<LoggingTableIndex> tagTableIndexes = new List<LoggingTableIndex>();

	private IList<SPColumnDefinition> perMinuteTagColumns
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
			if (perMinuteTagColumnCache.Count == 0)
			{
				perMinuteTagColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				perMinuteTagColumnCache.Add(new SPColumnDefinition("TenantId", SqlDbType.NVarChar, 1024));
				perMinuteTagColumnCache.Add(new SPColumnDefinition("ApplicationType", SqlDbType.NVarChar, 1024));
				perMinuteTagColumnCache.Add(new SPColumnDefinition("ResultPageUrl", SqlDbType.NVarChar, 4000));
				perMinuteTagColumnCache.Add(new SPColumnDefinition("ImsFlow", SqlDbType.NVarChar, 1024));
				perMinuteTagColumnCache.Add(new SPColumnDefinition("CustomTags", SqlDbType.NVarChar, 4000));
				perMinuteTagColumnCache.Add(new SPColumnDefinition("NumQueries", SqlDbType.Int));
			}
			return perMinuteTagColumnCache;
		}
	}

	private IList<SPColumnDefinition> verboseTagColumns
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			if (verboseTagColumnCache.Count == 0)
			{
				verboseTagColumnCache.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
				verboseTagColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				verboseTagColumnCache.Add(new SPColumnDefinition("TenantId", SqlDbType.NVarChar, 1024));
				verboseTagColumnCache.Add(new SPColumnDefinition("ApplicationType", SqlDbType.NVarChar, 1024));
				verboseTagColumnCache.Add(new SPColumnDefinition("ResultPageUrl", SqlDbType.NVarChar, 4000));
				verboseTagColumnCache.Add(new SPColumnDefinition("ImsFlow", SqlDbType.NVarChar, 1024));
				verboseTagColumnCache.Add(new SPColumnDefinition("ParentCorrelationId", SqlDbType.UniqueIdentifier));
				verboseTagColumnCache.Add(new SPColumnDefinition("QueryId", SqlDbType.NVarChar, 1024));
				verboseTagColumnCache.Add(new SPColumnDefinition("FederatedSourceId", SqlDbType.NVarChar, 1024));
				verboseTagColumnCache.Add(new SPColumnDefinition("CustomTags", SqlDbType.NVarChar, 4000));
				verboseTagColumnCache.Add(new SPColumnDefinition("QueryRuleName", SqlDbType.NVarChar, 64));
			}
			return verboseTagColumnCache;
		}
	}

	private IList<LoggingTableIndex> TagTableIndexes
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			if (tagTableIndexes.Count == 0)
			{
				tagTableIndexes.Add(new LoggingTableIndex("IX_ApplicationType", new List<SPColumnDefinition>
				{
					new SPColumnDefinition("ApplicationType", SqlDbType.NVarChar, 1024)
				}));
				tagTableIndexes.Add(new LoggingTableIndex("IX_ResultPageUrl", new List<SPColumnDefinition>
				{
					new SPColumnDefinition("ResultPageUrl", SqlDbType.NVarChar, 4000)
				}));
				tagTableIndexes.Add(new LoggingTableIndex("IX_ImsFlow", new List<SPColumnDefinition>
				{
					new SPColumnDefinition("ImsFlow", SqlDbType.NVarChar, 1024)
				}));
			}
			return tagTableIndexes;
		}
	}

	protected override string QueryHealthMonitoringComponent => "QueryTags";

	protected override string[] QueryTableNames
	{
		get
		{
			if (queryTableNames == null)
			{
				queryTableNames = new string[2] { perMinuteTagTableName, verboseTagTableName };
			}
			return queryTableNames;
		}
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable(perMinuteTagTableName, perMinuteTagColumns);
		persist.CreateTable(verboseTagTableName, verboseTagColumns);
		CreateIndex(persist, verboseTagTableName, TagTableIndexes);
	}

	public override void Flush(ILoggingProvider persist)
	{
		MovePendingBuffersToActiveBuffers();
		QueryTagDataBuffer queryTagDataBuffer = null;
		try
		{
			while ((queryTagDataBuffer = PopNextReadyBuffer()) != null)
			{
				DateTime eventTime = queryTagDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				QueryHealthMonitoringSettingsWrapper queryHealthMonitoringSettingsWrapper = new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(queryTagDataBuffer.ApplicationId, "QueryTags"));
				foreach (VerboseQueryTagDataBuffer value2 in queryTagDataBuffer.VerboseQueryTimings.Values)
				{
					if (!value2.PersistBuffer)
					{
						continue;
					}
					AggregatedQueryTagDataBuffer value = null;
					string key = queryTagDataBuffer.ApplicationId.ToString();
					if (value2 != null && queryHealthMonitoringSettingsWrapper != null)
					{
						key = queryHealthMonitoringSettingsWrapper.GetAggregatedBufferKey(value2);
					}
					if (!queryTagDataBuffer.AggregatedQueryTimings.TryGetValue(key, out value))
					{
						value = new AggregatedQueryTagDataBuffer();
						value.ApplicationId = queryTagDataBuffer.ApplicationId;
						if (value2 != null && queryHealthMonitoringSettingsWrapper != null)
						{
							value.Tags.TenantId = queryHealthMonitoringSettingsWrapper.GetTenantId(value2);
							value.Tags.ApplicationType = queryHealthMonitoringSettingsWrapper.GetApplicationType(value2);
							value.Tags.ResultPageUrl = queryHealthMonitoringSettingsWrapper.GetResultPageUrl(value2);
							value.Tags.ImsFlow = queryHealthMonitoringSettingsWrapper.GetImsFlow(value2);
							value.Tags.CustomTags = queryHealthMonitoringSettingsWrapper.GetCustomTags(value2);
						}
						queryTagDataBuffer.AggregatedQueryTimings[key] = value;
					}
					value.NumQueries++;
					if (TraceDiagnosticsProvider.IsVerboseQueryMonitoringEnabled(queryTagDataBuffer.ApplicationId) || queryHealthMonitoringSettingsWrapper.ShouldLogVerboseQuery(value2, 0))
					{
						eventTime = value2.EventTime;
						eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
						persist.WriteDataRowToServer(verboseTagTableName, verboseTagColumns, eventTime, Environment.MachineName, new object[11]
						{
							value2.CorrelationId,
							value2.ApplicationId,
							((object)value2.Tags.TenantId) ?? ((object)DBNull.Value),
							((object)value2.Tags.ApplicationType) ?? ((object)DBNull.Value),
							((object)value2.Tags.ResultPageUrl) ?? ((object)DBNull.Value),
							((object)value2.Tags.ImsFlow) ?? ((object)DBNull.Value),
							value2.ParentCorrelationId,
							value2.QueryId,
							value2.FederatedSourceId,
							((object)value2.Tags.CustomTags) ?? ((object)DBNull.Value),
							value2.QueryRuleName
						});
					}
				}
				foreach (AggregatedQueryTagDataBuffer value3 in queryTagDataBuffer.AggregatedQueryTimings.Values)
				{
					if (value3.NumQueries > 0)
					{
						persist.WriteDataRowToServer(perMinuteTagTableName, perMinuteTagColumns, eventTime, Environment.MachineName, new object[7]
						{
							value3.ApplicationId,
							((object)value3.Tags.TenantId) ?? ((object)DBNull.Value),
							((object)value3.Tags.ApplicationType) ?? ((object)DBNull.Value),
							((object)value3.Tags.ResultPageUrl) ?? ((object)DBNull.Value),
							((object)value3.Tags.ImsFlow) ?? ((object)DBNull.Value),
							((object)value3.Tags.CustomTags) ?? ((object)DBNull.Value),
							value3.NumQueries
						});
					}
				}
				queryTagDataBuffer.VerboseQueryTimings.Clear();
				queryTagDataBuffer.AggregatedQueryTimings.Clear();
			}
		}
		catch (Exception ex)
		{
			if (queryTagDataBuffer != null)
			{
				PushBackReadyBuffer(queryTagDataBuffer);
			}
			ULS.SendTraceTag(906379u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush query trace monitoring data. {0}", new object[1] { ex.ToString() }));
		}
	}

	public VerboseQueryTagDataBuffer GetVerboseBuffer(Guid applicationId, Guid correlationId)
	{
		VerboseQueryTagDataBuffer matchingBuffer = GetPendingBuffer(applicationId, correlationId.ToString());
		if (matchingBuffer == null)
		{
			AccessActiveBuffers(delegate(Dictionary<Guid, QueryTagDataBuffer> activeBuffers)
			{
				QueryTagDataBuffer value = null;
				if (activeBuffers.TryGetValue(applicationId, out value))
				{
					value.VerboseQueryTimings.TryGetValue(correlationId.ToString(), out matchingBuffer);
				}
			});
		}
		return matchingBuffer;
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.QueryTags += onQueryTags;
		parser.QueryTagCustom += onQueryTagCustom;
	}

	private void onQueryTags(QueryTagsTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, QueryTagDataBuffer> activeBuffers)
		{
			Guid guid = new Guid(e.ApplicationId);
			if (!activeBuffers.TryGetValue(guid, out var _))
			{
				activeBuffers[guid] = new QueryTagDataBuffer
				{
					ApplicationId = guid
				};
			}
			string applicationType = e.ApplicationType;
			string imsFlow = e.ImsFlow;
			string resultPageUrl = e.ResultPageUrl;
			string customTags = e.CustomTags;
			string tenantId = e.TenantId;
			Guid guid2 = new Guid(e.ParentCorrelationId);
			if (guid2 != Guid.Empty)
			{
				VerboseQueryTagDataBuffer verboseBuffer = GetVerboseBuffer(guid, guid2);
				if (verboseBuffer != null)
				{
					applicationType = verboseBuffer.Tags.ApplicationType;
					imsFlow = verboseBuffer.Tags.ImsFlow;
					resultPageUrl = verboseBuffer.Tags.ResultPageUrl;
					customTags = verboseBuffer.Tags.CustomTags;
					tenantId = verboseBuffer.Tags.TenantId;
				}
			}
			VerboseQueryTagDataBuffer verboseQueryTagDataBuffer = new VerboseQueryTagDataBuffer();
			verboseQueryTagDataBuffer.CorrelationId = new Guid(e.CorrelationId);
			verboseQueryTagDataBuffer.ApplicationId = new Guid(e.ApplicationId);
			verboseQueryTagDataBuffer.Tags.TenantId = tenantId;
			verboseQueryTagDataBuffer.ParentCorrelationId = guid2;
			verboseQueryTagDataBuffer.Tags.ApplicationType = applicationType;
			verboseQueryTagDataBuffer.Tags.ResultPageUrl = resultPageUrl;
			verboseQueryTagDataBuffer.Tags.ImsFlow = imsFlow;
			verboseQueryTagDataBuffer.QueryId = e.QueryId;
			verboseQueryTagDataBuffer.FederatedSourceId = e.FederatedSourceId;
			verboseQueryTagDataBuffer.Tags.CustomTags = ";" + customTags + ";";
			verboseQueryTagDataBuffer.QueryRuleName = e.QueryRuleName;
			verboseQueryTagDataBuffer.Tags.Constellation = e.Constellation;
			if (string.Compare(e.EventOriginComponent, "IMS", ignoreCase: true) == 0)
			{
				verboseQueryTagDataBuffer.PersistBuffer = true;
			}
			AddPendingBuffer(guid, verboseQueryTagDataBuffer.CorrelationId.ToString(), verboseQueryTagDataBuffer);
		});
	}

	private void onQueryTagCustom(QueryTagCustomTraceEvent e)
	{
		AccessActiveBuffers(delegate
		{
			Guid applicationId = new Guid(e.ApplicationId);
			Guid correlationId = new Guid(e.CorrelationId);
			VerboseQueryTagDataBuffer verboseBuffer = GetVerboseBuffer(applicationId, correlationId);
			if (verboseBuffer != null && !string.IsNullOrEmpty(e.CustomTags))
			{
				if (string.IsNullOrEmpty(verboseBuffer.Tags.CustomTags))
				{
					verboseBuffer.Tags.CustomTags += ";";
				}
				verboseBuffer.Tags.CustomTags += e.CustomTags;
				verboseBuffer.Tags.CustomTags += ";";
			}
		});
	}
}
