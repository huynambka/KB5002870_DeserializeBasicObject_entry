using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class DiagnosticsCounterTraceAggregator : QueryTraceAggregatorBase<MicrosoftSharePointProductsSharePointServerSearchTraceEventParser, DiagnosticsCounterDataBuffer, AggregatedDiagnosticsCounterDataBuffer, DataBuffer>
{
	private string tableName = "Search_DiagnosticsCounters";

	private string[] queryTableNames;

	private List<SPColumnDefinition> columnCache = new List<SPColumnDefinition>();

	private IList<SPColumnDefinition> Columns
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			if (columnCache.Count == 0)
			{
				columnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				columnCache.Add(new SPColumnDefinition("TenantId", SqlDbType.NVarChar, 1024));
				columnCache.Add(new SPColumnDefinition("CounterKey", SqlDbType.NVarChar, 1024));
				columnCache.Add(new SPColumnDefinition("TotalValue", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("NumEntries", SqlDbType.Int));
			}
			return columnCache;
		}
	}

	protected override string QueryHealthMonitoringComponent => "Counters";

	protected override string[] QueryTableNames
	{
		get
		{
			if (queryTableNames == null)
			{
				queryTableNames = new string[1] { tableName };
			}
			return queryTableNames;
		}
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable(tableName, Columns);
	}

	public override void Flush(ILoggingProvider persist)
	{
		DiagnosticsCounterDataBuffer diagnosticsCounterDataBuffer = null;
		try
		{
			while ((diagnosticsCounterDataBuffer = PopNextReadyBuffer()) != null)
			{
				DateTime eventTime = diagnosticsCounterDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				foreach (AggregatedDiagnosticsCounterDataBuffer value in diagnosticsCounterDataBuffer.AggregatedQueryTimings.Values)
				{
					persist.WriteDataRowToServer(tableName, Columns, eventTime, Environment.MachineName, new object[5]
					{
						value.ApplicationId,
						((object)value.TenantId) ?? ((object)DBNull.Value),
						((object)value.CounterKey) ?? ((object)DBNull.Value),
						value.TotalValue,
						value.NumEntries
					});
				}
				diagnosticsCounterDataBuffer.AggregatedQueryTimings.Clear();
				diagnosticsCounterDataBuffer.VerboseQueryTimings.Clear();
			}
		}
		catch (Exception ex)
		{
			if (diagnosticsCounterDataBuffer != null)
			{
				PushBackReadyBuffer(diagnosticsCounterDataBuffer);
			}
			ULS.SendTraceTag(1978445u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush diagnostics counter data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.DiagnosticsCounter += onCounterReceived;
	}

	private void onCounterReceived(DiagnosticsCounterTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, DiagnosticsCounterDataBuffer> activeBuffers)
		{
			Guid guid = new Guid(e.ApplicationId);
			if (TraceDiagnosticsProvider.AreDiagnosticCountersEnabled(guid))
			{
				if (!activeBuffers.TryGetValue(guid, out var value))
				{
					value = new DiagnosticsCounterDataBuffer
					{
						ApplicationId = guid
					};
					activeBuffers[guid] = value;
				}
				AggregatedDiagnosticsCounterDataBuffer value2 = null;
				new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(guid, QueryHealthMonitoringComponent));
				string key = $"{e.ApplicationId}{e.TenantId ?? string.Empty}{e.CounterKey ?? string.Empty}";
				if (!value.AggregatedQueryTimings.TryGetValue(key, out value2))
				{
					value2 = new AggregatedDiagnosticsCounterDataBuffer
					{
						ApplicationId = guid,
						TenantId = e.TenantId,
						CounterKey = e.CounterKey
					};
					value.AggregatedQueryTimings[key] = value2;
				}
				value2.TotalValue += e.Value;
				value2.NumEntries++;
			}
		});
	}
}
