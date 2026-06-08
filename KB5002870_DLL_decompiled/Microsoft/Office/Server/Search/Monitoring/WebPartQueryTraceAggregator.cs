using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class WebPartQueryTraceAggregator : TraceAggregator<MicrosoftSharePointProductsSharePointServerSearchTraceEventParser, WebPartQueryLatencyDataBuffer>
{
	private string verboseLatencyTableName = "Search_VerboseWebPartQueryLatency";

	private List<SPColumnDefinition> verboseLatencyColumnCache = new List<SPColumnDefinition>();

	private IList<SPColumnDefinition> verboseLatencyColumns
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			if (verboseLatencyColumnCache.Count == 0)
			{
				verboseLatencyColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("WebPartId", SqlDbType.UniqueIdentifier));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("WebPartTitle", SqlDbType.NVarChar, 500));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("ExclusiveWebpartTimeMs", SqlDbType.Int));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("InclusiveWebpartTimeMs", SqlDbType.Int));
			}
			return verboseLatencyColumnCache;
		}
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable(verboseLatencyTableName, verboseLatencyColumns);
	}

	public override void Flush(ILoggingProvider persist)
	{
		WebPartQueryLatencyDataBuffer webPartQueryLatencyDataBuffer = null;
		try
		{
			while ((webPartQueryLatencyDataBuffer = PopNextReadyBuffer()) != null)
			{
				foreach (VerboseWebPartQueryLatencyDataBuffer verboseQueryTiming in webPartQueryLatencyDataBuffer.VerboseQueryTimings)
				{
					persist.WriteDataRowToServer(verboseLatencyTableName, verboseLatencyColumns, verboseQueryTiming.EventTime.ToUniversalTime(), verboseQueryTiming.MachineName, new object[6] { webPartQueryLatencyDataBuffer.ApplicationId, verboseQueryTiming.CorrelationId, verboseQueryTiming.WebPartId, verboseQueryTiming.WebPartTitle, verboseQueryTiming.ExclusiveWebpartTimeMs, verboseQueryTiming.InclusiveWebpartTimeMs });
				}
				webPartQueryLatencyDataBuffer.VerboseQueryTimings.Clear();
			}
		}
		catch (Exception ex)
		{
			if (webPartQueryLatencyDataBuffer != null)
			{
				PushBackReadyBuffer(webPartQueryLatencyDataBuffer);
			}
			ULS.SendTraceTag(1684830259u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush query trace monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.WebPartQueryTimingsReceived += onWebPartQueryTimingsReceived;
	}

	private void onWebPartQueryTimingsReceived(WebPartQueryTimingsReceivedTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, WebPartQueryLatencyDataBuffer> activeBuffers)
		{
			Guid guid = new Guid(e.ApplicationId);
			if (!activeBuffers.TryGetValue(guid, out var value))
			{
				value = new WebPartQueryLatencyDataBuffer
				{
					ApplicationId = guid
				};
				activeBuffers[guid] = value;
			}
			VerboseWebPartQueryLatencyDataBuffer item = new VerboseWebPartQueryLatencyDataBuffer
			{
				EventTime = e.LogTime,
				MachineName = e.MachineName,
				CorrelationId = new Guid(e.CorrelationId),
				ApplicationId = guid,
				WebPartId = new Guid(e.WebPartId),
				WebPartTitle = e.WebPartTitle,
				ExclusiveWebpartTimeMs = e.ExclusiveWebpartTimeMs,
				InclusiveWebpartTimeMs = e.InclusiveWebpartTimeMs
			};
			value.VerboseQueryTimings.Add(item);
		});
	}
}
