using System.Collections.Generic;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

public interface IIndexFragment
{
	string Name { get; }

	int Count { get; }

	int RelativeSize { get; }

	int ActiveCount();

	List<IIndexCell> GetIndexCells();

	IList<IIndexCell> GetCells();

	string GetNoAvailableCellsString();
}
