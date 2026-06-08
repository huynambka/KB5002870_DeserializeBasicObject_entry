using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal class NoDocSumsSecondPass : ISecondPassDescription
{
	private static readonly IList<IndexCell> emptyCellList = new List<IndexCell>(0);

	private static readonly IList<long> emptyIdList = new List<long>(0);

	public IList<Pair<IIndexCell, long>> TargetCells { get; private set; }

	public string AggregationSpecification { get; set; }

	public IList<IList<DocSumCollapseValue>> CollapseValues => null;

	public IEnumerable<IIndexCell> MergeSequence => emptyCellList;

	public int IndexCellCount { get; set; }

	public NoDocSumsSecondPass(IEnumerable<IIndexCell> singleCell, long generation, int indexCellCount)
	{
		List<Pair<IIndexCell, long>> list = new List<Pair<IIndexCell, long>>();
		Func<IIndexCell, Pair<IIndexCell, long>> selector = (IIndexCell sc) => Pair.Of<IIndexCell, long>(sc, generation);
		list.AddRange(singleCell.Select(selector));
		TargetCells = list;
		IndexCellCount = indexCellCount;
	}

	public IList<long> GetResultDocumentIds(IIndexCell sourceCell)
	{
		return emptyIdList;
	}
}
