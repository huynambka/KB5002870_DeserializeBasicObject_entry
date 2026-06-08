using System;
using System.Collections.Generic;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class WebPartQueryTraceAggregatorProxy : TraceAggregator<MicrosoftSharePointProductsSharePointServerSearchTraceEventParser, WebPartQueryLatencyDataBuffer>
{
	public override void ProvisionSchema(ILoggingProvider persist)
	{
	}

	public override void Flush(ILoggingProvider persist)
	{
		WebPartQueryLatencyDataBuffer webPartQueryLatencyDataBuffer = null;
		try
		{
			while ((webPartQueryLatencyDataBuffer = PopNextReadyBuffer()) != null)
			{
				SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)(object)SPFarm.Local.GetObject(webPartQueryLatencyDataBuffer.ApplicationId);
				DateTime eventTime = webPartQueryLatencyDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				webPartQueryLatencyDataBuffer.EventTime = eventTime;
				webPartQueryLatencyDataBuffer.MachineName = Environment.MachineName;
				if (webPartQueryLatencyDataBuffer.VerboseQueryTimings.Count > 0)
				{
					bool flag = searchServiceApplicationProxy.RecordWebPartQueryDoneEvent(webPartQueryLatencyDataBuffer);
					if (flag != searchServiceApplicationProxy.VerboseQueryMonitoring)
					{
						searchServiceApplicationProxy.VerboseQueryMonitoring = flag;
						((SPPersistedObject)searchServiceApplicationProxy).Update();
					}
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
			ULS.SendTraceTag(1684830260u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Failed to flush webPart query trace monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.WebPartQueryDone += onWebPartQueryDone;
	}

	private void onWebPartQueryDone(WebPartQueryDoneTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, WebPartQueryLatencyDataBuffer> activeBuffers)
		{
			Guid guid = new Guid(e.ApplicationId);
			SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)(object)SPFarm.Local.GetObject(guid);
			if (searchServiceApplicationProxy.VerboseQueryMonitoring)
			{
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
					CorrelationId = new Guid(e.CorrelationId),
					ApplicationId = guid,
					WebPartId = new Guid(e.WebPartId),
					WebPartTitle = e.WebPartTitle,
					ExclusiveWebpartTimeMs = e.ExclusiveWebpartTimeMs,
					InclusiveWebpartTimeMs = e.InclusiveWebpartTimeMs
				};
				value.VerboseQueryTimings.Add(item);
			}
		});
	}
}
