using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class UIQueryTraceAggregator : QueryTraceAggregatorBase<MicrosoftSharePointProductsSharePointServerSearchTraceEventParser, UIQueryLatencyDataBuffer, AggregatedUIQueryLatencyDataBuffer, VerboseUIQueryLatencyDataBuffer>
{
	private string perMinuteLatencyTableName = "Search_PerMinuteTotalUIQueryLatency";

	private string verboseLatencyTableName = "Search_VerboseUIQueryLatency";

	private List<SPColumnDefinition> perMinuteLatencyColumnCache = new List<SPColumnDefinition>();

	private List<SPColumnDefinition> verboseLatencyColumnCache = new List<SPColumnDefinition>();

	private IList<SPColumnDefinition> perMinuteLatencyColumns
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
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("ExclusiveWebpartTimeMs", SqlDbType.Int));
				perMinuteLatencyColumnCache.Add(new SPColumnDefinition("InclusiveWebpartTimeMs", SqlDbType.Int));
			}
			return perMinuteLatencyColumnCache;
		}
	}

	private IList<SPColumnDefinition> verboseLatencyColumns
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			if (verboseLatencyColumnCache.Count == 0)
			{
				verboseLatencyColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("TotalQueryTimeMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("ExclusiveWebpartTimeMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("InclusiveWebpartTimeMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("QueryTerms", SqlDbType.NVarChar, 4000));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("Url", SqlDbType.NVarChar, 4000));
			}
			return verboseLatencyColumnCache;
		}
	}

	protected override string QueryHealthMonitoringComponent => "Overall";

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable(perMinuteLatencyTableName, perMinuteLatencyColumns);
		persist.CreateTable(verboseLatencyTableName, verboseLatencyColumns);
	}

	public override void Flush(ILoggingProvider persist)
	{
		UIQueryLatencyDataBuffer uIQueryLatencyDataBuffer = null;
		try
		{
			while ((uIQueryLatencyDataBuffer = PopNextReadyBuffer()) != null)
			{
				foreach (AggregatedUIQueryLatencyDataBuffer value in uIQueryLatencyDataBuffer.AggregatedQueryTimings.Values)
				{
					persist.WriteDataRowToServer(perMinuteLatencyTableName, perMinuteLatencyColumns, value.EventTime.ToUniversalTime(), value.MachineName, new object[10]
					{
						uIQueryLatencyDataBuffer.ApplicationId,
						string.IsNullOrEmpty(value.TenantId) ? ((IConvertible)DBNull.Value) : ((IConvertible)value.TenantId),
						string.IsNullOrEmpty(value.ApplicationType) ? ((IConvertible)DBNull.Value) : ((IConvertible)value.ApplicationType),
						string.IsNullOrEmpty(value.ResultPageUrl) ? ((IConvertible)DBNull.Value) : ((IConvertible)value.ResultPageUrl),
						string.IsNullOrEmpty(value.ImsFlow) ? ((IConvertible)DBNull.Value) : ((IConvertible)value.ImsFlow),
						string.IsNullOrEmpty(value.CustomTags) ? ((IConvertible)DBNull.Value) : ((IConvertible)value.CustomTags),
						value.NumQueries,
						value.TotalQueryTimeMs,
						value.ExclusiveWebpartTimeMs,
						value.InclusiveWebpartTimeMs
					});
				}
				uIQueryLatencyDataBuffer.AggregatedQueryTimings.Clear();
				foreach (VerboseUIQueryLatencyDataBuffer value2 in uIQueryLatencyDataBuffer.VerboseQueryTimings.Values)
				{
					DateTime eventTime = value2.EventTime;
					eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
					persist.WriteDataRowToServer(verboseLatencyTableName, verboseLatencyColumns, value2.EventTime.ToUniversalTime(), value2.MachineName, new object[7] { uIQueryLatencyDataBuffer.ApplicationId, value2.CorrelationId, value2.TotalQueryTimeMs, value2.ExclusiveWebpartTimeMs, value2.InclusiveWebpartTimeMs, value2.QueryTerms, value2.Url });
				}
				uIQueryLatencyDataBuffer.VerboseQueryTimings.Clear();
			}
		}
		catch (Exception ex)
		{
			if (uIQueryLatencyDataBuffer != null)
			{
				PushBackReadyBuffer(uIQueryLatencyDataBuffer);
			}
			ULS.SendTraceTag(1684830257u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush query trace monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.UIQueryTimingsReceived += onUIQueryTimingsReceived;
		parser.UIQueryVerboseTimingsReceived += onUIQueryVerboseTimingsReceived;
	}

	private void onUIQueryTimingsReceived(UIQueryTimingsReceivedTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, UIQueryLatencyDataBuffer> activeBuffers)
		{
			Guid guid = new Guid(e.ApplicationId);
			if (!activeBuffers.TryGetValue(guid, out var value))
			{
				value = new UIQueryLatencyDataBuffer
				{
					ApplicationId = guid
				};
				activeBuffers[guid] = value;
			}
			AggregatedUIQueryLatencyDataBuffer value2 = new AggregatedUIQueryLatencyDataBuffer
			{
				EventTime = e.LogTime,
				MachineName = e.MachineName,
				NumQueries = e.NumQueries,
				TotalQueryTimeMs = e.TotalQueryTimeMs,
				ExclusiveWebpartTimeMs = e.ExclusiveWebpartTimeMs,
				InclusiveWebpartTimeMs = e.InclusiveWebpartTimeMs,
				ApplicationType = e.ApplicationType,
				ResultPageUrl = e.ResultPageUrl,
				ImsFlow = e.ImsFlow,
				TenantId = e.TenantId,
				CustomTags = e.CustomTags
			};
			int num = value.AggregatedQueryTimings.Count + 1;
			value.AggregatedQueryTimings.Add(num.ToString(), value2);
		});
	}

	private void onUIQueryVerboseTimingsReceived(UIQueryVerboseTimingsReceivedTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, UIQueryLatencyDataBuffer> activeBuffers)
		{
			Guid guid = new Guid(e.ApplicationId);
			Guid correlationId = new Guid(e.CorrelationId);
			if (!activeBuffers.TryGetValue(guid, out var value))
			{
				value = new UIQueryLatencyDataBuffer
				{
					ApplicationId = guid
				};
				activeBuffers[guid] = value;
			}
			VerboseUIQueryLatencyDataBuffer value2 = new VerboseUIQueryLatencyDataBuffer
			{
				EventTime = e.LogTime,
				MachineName = e.MachineName,
				CorrelationId = correlationId,
				ApplicationId = guid,
				TotalQueryTimeMs = e.TotalQueryTimeMs,
				ExclusiveWebpartTimeMs = e.ExclusiveWebpartTimeMs,
				InclusiveWebpartTimeMs = e.InclusiveWebpartTimeMs,
				QueryTerms = e.QueryTerms,
				Url = e.Url
			};
			value.VerboseQueryTimings[correlationId.ToString()] = value2;
		});
	}
}
