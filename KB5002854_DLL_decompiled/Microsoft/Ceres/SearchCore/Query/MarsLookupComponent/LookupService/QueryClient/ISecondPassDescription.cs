using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal interface ISecondPassDescription
{
	IList<Pair<IIndexCell, long>> TargetCells { get; }

	string AggregationSpecification { get; set; }

	IList<IList<DocSumCollapseValue>> CollapseValues { get; }

	IEnumerable<IIndexCell> MergeSequence { get; }

	int IndexCellCount { get; }

	IList<long> GetResultDocumentIds(IIndexCell sourceCell);
}
