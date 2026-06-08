using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class RequestLoadSummary
{
	private readonly Dictionary<IIndexCell, int> counts;

	private readonly double averageCount;

	public RequestLoadSummary(Dictionary<IIndexCell, int> counts)
	{
		this.counts = counts;
		averageCount = (double)counts.Values.Sum() / (double)counts.Count;
	}

	public bool IsLightlyLoaded(IIndexCell cell)
	{
		if (!counts.ContainsKey(cell))
		{
			return true;
		}
		if (counts[cell] <= 2)
		{
			return true;
		}
		if (counts[cell] > 5)
		{
			return false;
		}
		return (double)counts[cell] < averageCount * 1.5;
	}

	public new string ToString()
	{
		return ToStringUtils.ConcatenateToString<string>(counts.Select((KeyValuePair<IIndexCell, int> p) => string.Format("{0}:{1}-{2}", p.Key.Name, p.Value, p.Key.IsAvailable ? "U" : "D")));
	}
}
