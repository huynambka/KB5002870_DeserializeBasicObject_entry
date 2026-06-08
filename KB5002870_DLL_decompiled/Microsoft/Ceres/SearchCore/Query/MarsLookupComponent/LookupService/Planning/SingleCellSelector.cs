using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;

internal class SingleCellSelector : IndexCellSelectorBase
{
	private readonly string indexComponent;

	public SingleCellSelector(IndexSystem system, string indexComponent)
		: base(system)
	{
		this.indexComponent = indexComponent;
	}

	protected internal override IIndexCellSelection DoSelect(string routingId, List<IIndexFragment> fragments, RequestLoadSummary loadSummary, bool allowPartialResults, out bool isPartial)
	{
		isPartial = false;
		List<IIndexCell> cells = (from cell in fragments.SelectMany((IIndexFragment frag) => frag.GetIndexCells())
			where string.Equals(cell.NodeName, indexComponent, StringComparison.OrdinalIgnoreCase)
			select cell).ToList();
		return new IndexCellSelection(cells, NoFailover);
	}

	private static IIndexCell NoFailover(IIndexFragment fragment, params IIndexCell[] exclude)
	{
		return null;
	}
}
