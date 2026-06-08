using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;

internal interface IIndexCellSelection
{
	IList<IIndexCell> Cells { get; }

	int ActiveCellsCount { get; }

	void Release();

	IIndexCell GetFailoverCell(IIndexCell cell);

	bool HasFailoverCell(IIndexCell cell, IndexNodeQueryServices queryServices, RequestLoadMap loadMap);
}
