using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.GraphModel;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

public interface IGraphRankingModel
{
	double Rank(List<Edge> edges);
}
