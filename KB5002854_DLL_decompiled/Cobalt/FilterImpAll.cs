using Cobalt.CellStorage;

namespace Cobalt;

public class FilterImpAll : FilterImp
{
	public override bool IsFinished => false;

	public override bool FilterRequiresFullTraversal => false;

	public override bool FilterRequiresAllPathsDuringTraversal => false;

	public override MatchCharacteristics DataElementMatchCharacteristics => MatchCharacteristics.Everything;

	public override MatchCharacteristics IndexEntryMatchCharacteristics => MatchCharacteristics.Everything;

	public override bool FilterExcludesMostNodes => false;

	public FilterImpAll(DataElementGraph graph, CellDataElementGraph graph2, FilterAll filter)
	{
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		return true;
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		return true;
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		return true;
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		return true;
	}

	public override Match DataElementTypeMatchesFilter(DataElementType dataElementType)
	{
		return Match.Maybe;
	}

	public override bool ShouldTraverseToChildren(DataElementGraph.Node node)
	{
		return true;
	}

	public override bool ShouldTraverseToChildren(DataElementGraphNode node)
	{
		return true;
	}
}
