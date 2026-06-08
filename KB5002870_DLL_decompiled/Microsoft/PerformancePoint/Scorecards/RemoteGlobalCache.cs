using System;
using System.Collections;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards;

public class RemoteGlobalCache : IGlobalCache
{
	private Hashtable elementTable = new Hashtable();

	public Hashtable ElementTable => elementTable;

	public void AddKpi(Kpi kpi)
	{
		if (kpi == null)
		{
			throw new ArgumentNullException("kpi");
		}
		elementTable[kpi.Location] = kpi;
	}

	public void AddScorecard(Scorecard scorecard)
	{
		if (scorecard == null)
		{
			throw new ArgumentNullException("scorecard");
		}
		elementTable[scorecard.Location] = scorecard;
	}

	public void AddDataSource(DataSource dataSource)
	{
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		elementTable[dataSource.Location] = dataSource;
	}

	public void AddIndicator(Indicator indicator)
	{
		if (indicator == null)
		{
			throw new ArgumentNullException("indicator");
		}
		elementTable[indicator.Location] = indicator;
	}

	public void AddFilter(Filter filter)
	{
		if (filter == null)
		{
			throw new ArgumentNullException("filter");
		}
		elementTable[filter.Location] = filter;
	}

	public void AddReportView(ReportView reportView)
	{
		if (reportView == null)
		{
			throw new ArgumentNullException("reportView");
		}
		elementTable[reportView.Location] = reportView;
	}

	public Kpi GetKpi(RepositoryLocation location)
	{
		if (RepositoryLocation.IsNullOrEmpty(location))
		{
			return null;
		}
		return elementTable[location] as Kpi;
	}

	public KpiMeasure GetKpiMeasure(RepositoryLocation kpiLocation, Guid kpiMeasureGuid)
	{
		if (Guid.Empty == kpiMeasureGuid || RepositoryLocation.IsNullOrEmpty(kpiLocation))
		{
			return null;
		}
		return GetKpi(kpiLocation)?.GetMeasure(kpiMeasureGuid);
	}

	public Scorecard GetScorecard(RepositoryLocation location)
	{
		if (RepositoryLocation.IsNullOrEmpty(location))
		{
			return null;
		}
		return elementTable[location] as Scorecard;
	}

	public DataSource GetDataSource(RepositoryLocation location)
	{
		if (RepositoryLocation.IsNullOrEmpty(location))
		{
			return null;
		}
		return elementTable[location] as DataSource;
	}

	public Indicator GetIndicator(RepositoryLocation location)
	{
		if (RepositoryLocation.IsNullOrEmpty(location))
		{
			return null;
		}
		return elementTable[location] as Indicator;
	}

	public Filter GetFilter(RepositoryLocation location)
	{
		if (RepositoryLocation.IsNullOrEmpty(location))
		{
			return null;
		}
		return elementTable[location] as Filter;
	}

	public ReportView GetReportView(RepositoryLocation location)
	{
		if (RepositoryLocation.IsNullOrEmpty(location))
		{
			return null;
		}
		return elementTable[location] as ReportView;
	}

	public Dashboard GetDashboard(RepositoryLocation location)
	{
		if (RepositoryLocation.IsNullOrEmpty(location))
		{
			return null;
		}
		return elementTable[location] as Dashboard;
	}
}
