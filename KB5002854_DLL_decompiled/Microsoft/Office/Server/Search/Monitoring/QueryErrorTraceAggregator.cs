using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class QueryErrorTraceAggregator : TraceAggregator<MicrosoftSharePointProductsSharePointServerSearchTraceEventParser, QueryErrorDataBuffer>
{
	private string verboseLatencyTableName = "Search_QueryErrors";

	private List<SPColumnDefinition> verboseLatencyColumnCache = new List<SPColumnDefinition>();

	private IList<SPColumnDefinition> verboseLatencyColumns
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			if (verboseLatencyColumnCache.Count == 0)
			{
				verboseLatencyColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("Operation", SqlDbType.NVarChar, 500));
				verboseLatencyColumnCache.Add(new SPColumnDefinition("Exception", SqlDbType.NVarChar, 4000));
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
		QueryErrorDataBuffer queryErrorDataBuffer = null;
		try
		{
			while ((queryErrorDataBuffer = PopNextReadyBuffer()) != null)
			{
				foreach (VerboseQueryErrorDataBuffer verboseQueryTiming in queryErrorDataBuffer.VerboseQueryTimings)
				{
					persist.WriteDataRowToServer(verboseLatencyTableName, verboseLatencyColumns, verboseQueryTiming.EventTime.ToUniversalTime(), verboseQueryTiming.MachineName, new object[4] { queryErrorDataBuffer.ApplicationId, verboseQueryTiming.CorrelationId, verboseQueryTiming.Operation, verboseQueryTiming.Exception });
				}
				queryErrorDataBuffer.VerboseQueryTimings.Clear();
			}
		}
		catch (Exception ex)
		{
			if (queryErrorDataBuffer != null)
			{
				PushBackReadyBuffer(queryErrorDataBuffer);
			}
			ULS.SendTraceTag(1684830004u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush query trace monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.QueryErrorReceived += onQueryErrorReceived;
	}

	private void onQueryErrorReceived(QueryErrorReceivedTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, QueryErrorDataBuffer> activeBuffers)
		{
			Guid guid = new Guid(e.ApplicationId);
			if (!activeBuffers.TryGetValue(guid, out var value) || value == null)
			{
				value = new QueryErrorDataBuffer
				{
					ApplicationId = guid
				};
				activeBuffers[guid] = value;
			}
			VerboseQueryErrorDataBuffer item = new VerboseQueryErrorDataBuffer
			{
				EventTime = e.LogTime,
				MachineName = e.MachineName,
				CorrelationId = new Guid(e.CorrelationId),
				ApplicationId = guid,
				Operation = e.Operation,
				Exception = e.Exception
			};
			value.VerboseQueryTimings.Add(item);
		});
	}
}
