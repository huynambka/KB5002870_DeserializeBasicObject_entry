using System;
using System.Collections.Generic;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class QueryErrorTraceAggregatorProxy : TraceAggregator<MicrosoftSharePointProductsSharePointServerSearchTraceEventParser, QueryErrorDataBuffer>
{
	public override void ProvisionSchema(ILoggingProvider persist)
	{
	}

	public override void Flush(ILoggingProvider persist)
	{
		QueryErrorDataBuffer queryErrorDataBuffer = null;
		try
		{
			while ((queryErrorDataBuffer = PopNextReadyBuffer()) != null)
			{
				SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)(object)SPFarm.Local.GetObject(queryErrorDataBuffer.ApplicationId);
				DateTime eventTime = queryErrorDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				queryErrorDataBuffer.EventTime = eventTime;
				queryErrorDataBuffer.MachineName = Environment.MachineName;
				if (queryErrorDataBuffer.VerboseQueryTimings.Count > 0)
				{
					bool flag = searchServiceApplicationProxy.RecordQueryErrorEvent(queryErrorDataBuffer);
					if (flag != searchServiceApplicationProxy.VerboseQueryMonitoring)
					{
						searchServiceApplicationProxy.VerboseQueryMonitoring = flag;
						((SPPersistedObject)searchServiceApplicationProxy).Update();
					}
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
			ULS.SendTraceTag(1684830005u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Failed to flush webPart query trace monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.QueryError += onQueryError;
	}

	private void onQueryError(QueryErrorTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, QueryErrorDataBuffer> activeBuffers)
		{
			if (!string.IsNullOrEmpty(e.ApplicationId))
			{
				Guid guid = new Guid(e.ApplicationId);
				SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)(object)SPFarm.Local.GetObject(guid);
				if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null && searchServiceApplicationProxy.VerboseQueryMonitoring)
				{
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
						CorrelationId = new Guid(e.CorrelationId),
						ApplicationId = guid,
						Operation = e.Operation,
						Exception = e.Exception
					};
					value.VerboseQueryTimings.Add(item);
				}
			}
		});
	}
}
