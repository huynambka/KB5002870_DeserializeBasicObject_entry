using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.Query;

internal class TraceManager
{
	internal Dictionary<Guid, TraceSummary> Summaries = new Dictionary<Guid, TraceSummary>();

	private static Guid NonWebpartTraceKey = Guid.Empty;

	private Dictionary<string, Guid> NonWebPartControlsKeys = new Dictionary<string, Guid>();

	private DateTime StartTime = DateTime.Now;

	public double WebpartTime
	{
		get
		{
			double num = 0.0;
			foreach (Guid key in Summaries.Keys)
			{
				TraceSummary traceSummary = Summaries[key];
				if (traceSummary != null && !(traceSummary.ID == NonWebpartTraceKey))
				{
					num += traceSummary.ExclusiveTime;
				}
			}
			return num;
		}
	}

	public double EngineTime
	{
		get
		{
			double num = 0.0;
			foreach (Guid key in Summaries.Keys)
			{
				TraceSummary traceSummary = Summaries[key];
				if (traceSummary != null)
				{
					num += traceSummary.InclusiveTime;
				}
			}
			return num - WebpartTime;
		}
	}

	internal void Report(string component, TimeSpan elapsedTime)
	{
		Report(null, component, elapsedTime, DateTime.Now, TraceType.ObjectModel);
	}

	internal void Report(WebPart webpart, string component, TimeSpan elapsedTime)
	{
		if (webpart == null)
		{
			Report(component, elapsedTime);
		}
		else
		{
			Report(webpart, component, elapsedTime, DateTime.Now, TraceType.Webparts);
		}
	}

	internal void Report(WebPart webpart, string component, TimeSpan elapsedTime, DateTime currentTime, TraceType traceType)
	{
		TraceInformation trace = CreateTrace(webpart, component, elapsedTime, currentTime, traceType);
		UpdateSummary(webpart, trace);
	}

	internal void LogTimingsToETW()
	{
		try
		{
			Guid guid = ULS.CorrelationGet();
			TimeSpan timeSpan = DateTime.Now - StartTime;
			SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			if (!((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null))
			{
				return;
			}
			ULSEvent.eventUIQueryDone.Send(((SPPersistedObject)searchServiceApplicationProxy).Id.ToString(), guid.ToString(), "", "<PII SPAlternateUrl.ContextUri.ToString()>", Convert.ToInt32(timeSpan.TotalMilliseconds), Convert.ToInt32(WebpartTime), Convert.ToInt32(EngineTime));
			if (!searchServiceApplicationProxy.VerboseQueryMonitoring)
			{
				return;
			}
			foreach (KeyValuePair<Guid, TraceSummary> summary in Summaries)
			{
				ULSEvent.eventWebPartQueryDone.Send(((SPPersistedObject)searchServiceApplicationProxy).Id.ToString(), guid.ToString(), summary.Value.ID.ToString(), "<PII summary.Value.Title>", Convert.ToInt32(summary.Value.ExclusiveTime), Convert.ToInt32(summary.Value.InclusiveTime));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2389260u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in LogTimingsToETW: {0}", ex.GetType());
		}
	}

	private void UpdateSummary(WebPart webpart, TraceInformation trace)
	{
		TraceSummary summary = GetSummary(webpart);
		summary.Traces.Add(trace);
		if (!(trace.TimeTaken.TotalMilliseconds <= 0.0))
		{
			if (summary.ID == NonWebpartTraceKey)
			{
				summary.ExclusiveTime += trace.TimeTaken.TotalMilliseconds;
				summary.InclusiveTime += trace.TimeTaken.TotalMilliseconds;
			}
			else if (trace.TraceType == TraceType.Webparts)
			{
				summary.ExclusiveTime += trace.TimeTaken.TotalMilliseconds;
				summary.InclusiveTime += trace.TimeTaken.TotalMilliseconds;
			}
			else if (trace.TraceType == TraceType.ObjectModel)
			{
				summary.ExclusiveTime -= trace.TimeTaken.TotalMilliseconds;
			}
		}
	}

	private TraceSummary GetSummary(WebPart webpart)
	{
		Guid key = GetKey(webpart);
		if (!Summaries.ContainsKey(key))
		{
			string text = "OM";
			text = ((webpart == null) ? "OM" : ((!string.IsNullOrEmpty(((Part)(object)webpart).Title)) ? ((Part)(object)webpart).Title : "Control"));
			Summaries[key] = new TraceSummary(key, ULS.CorrelationGet(), text, 0.0, 0.0);
		}
		return Summaries[key];
	}

	private TraceInformation CreateTrace(WebPart webpart, string component, TimeSpan elapsedTime, DateTime currentTime, TraceType traceType)
	{
		return new TraceInformation(component, elapsedTime, currentTime, traceType);
	}

	private Guid GetKey(WebPart webpart)
	{
		if (webpart == null)
		{
			return NonWebpartTraceKey;
		}
		_ = webpart.StorageKey;
		if (webpart.StorageKey != Guid.Empty)
		{
			return webpart.StorageKey;
		}
		if (string.IsNullOrEmpty(((Control)(object)webpart).ID))
		{
			return NonWebpartTraceKey;
		}
		if (!NonWebPartControlsKeys.ContainsKey(((Control)(object)webpart).ID))
		{
			NonWebPartControlsKeys[((Control)(object)webpart).ID] = default(Guid);
		}
		return NonWebPartControlsKeys[((Control)(object)webpart).ID];
	}

	public override string ToString()
	{
		return ToString("\n");
	}

	public string ToString(string separator)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Guid key in Summaries.Keys)
		{
			foreach (TraceInformation trace in Summaries[key].Traces)
			{
				stringBuilder.Insert(0, separator + key.ToString() + " " + trace.ToString());
			}
		}
		return stringBuilder.ToString();
	}
}
