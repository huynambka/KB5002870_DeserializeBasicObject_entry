using Cobalt.CellStorage;

namespace Cobalt;

public class FilterImpCustom
{
	public static FilterImp CreateFilterImp(DataElementGraph graph, CellDataElementGraph graph2, FilterCustom filter)
	{
		if (filter.CustomFilterId == FilterCustom.RootCellFilter)
		{
			return FilterImp.CreateForFilter(graph, graph2, new FilterCellHierarchy(RootId.Default, matchRootCell: true, -1));
		}
		if (filter.CustomFilterId == FilterCustom.RootCellAndFirstChildCellFilter)
		{
			return FilterImp.CreateForFilter(graph, graph2, new FilterCellHierarchy(RootId.Default, matchRootCell: true, 0));
		}
		if (filter.CustomFilterId == FilterCustom.BadOneNoteCustomRevisionRefactoringFilter)
		{
			return FilterImp.CreateForFilter(graph, graph2, new FilterAll());
		}
		return new FilterImpUnknown(filter.RequiredUnsupportedBehavior);
	}
}
