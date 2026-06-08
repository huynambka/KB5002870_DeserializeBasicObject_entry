using System.Collections.Generic;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class KpiFilterProvider
{
	private List<IFilterValues> filters = new List<IFilterValues>();

	private List<IScorecardFilterValues> scorecardFilters = new List<IScorecardFilterValues>();

	public IList<IFilterValues> Filters => filters;

	internal IList<IScorecardFilterValues> ScorecardFilters => scorecardFilters;

	public void AddFilterProvider(IFilterValues filter)
	{
		filters.Add(filter);
	}

	internal void AddScorecardFilterProvider(IScorecardFilterValues filter)
	{
		scorecardFilters.Add(filter);
	}
}
