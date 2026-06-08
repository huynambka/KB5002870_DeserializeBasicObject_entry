using System;
using Microsoft.PerformancePoint.Scorecards.OlapReportViews;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AnalyticReportState
{
	private Guid id;

	[NonSerialized]
	private OLAPReportViewData viewData;

	private object queryResults;

	public Guid Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public OLAPReportViewData ViewData
	{
		get
		{
			return viewData;
		}
		set
		{
			viewData = value;
		}
	}

	public object QueryResults
	{
		get
		{
			return queryResults;
		}
		set
		{
			queryResults = value;
		}
	}

	public DateTime CacheExpiration { get; set; }

	public AnalyticReportState()
	{
		CacheExpiration = DateTime.MinValue;
	}
}
