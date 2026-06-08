using Cobalt.CellStorage;

namespace Cobalt;

public class FilterImpDataElementPayloadSize : FilterImp
{
	private readonly FilterDataElementPayLoadSize _filter;

	public override bool FilterRequiresFullTraversal => false;

	public override bool FilterRequiresAllPathsDuringTraversal => false;

	public override MatchCharacteristics DataElementMatchCharacteristics => MatchCharacteristics.Some;

	public override MatchCharacteristics IndexEntryMatchCharacteristics => MatchCharacteristics.Nothing;

	public override bool FilterExcludesMostNodes => false;

	public FilterImpDataElementPayloadSize(DataElementGraph graph, CellDataElementGraph graph2, FilterDataElementPayLoadSize filter)
	{
		_filter = filter;
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		return _filter.MatchesDataElementWithPayLoadSize(dataElement.TotalObjectDataSize);
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		return false;
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		if (node is DataElementGraph.DataElementNode dataElementNode)
		{
			return _filter.MatchesDataElementWithPayLoadSize(dataElementNode.TheDataElement.TotalObjectDataSize);
		}
		return false;
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		if (node is DataElementNode dataElementNode)
		{
			return _filter.MatchesDataElementWithPayLoadSize(dataElementNode.TotalObjectDataSize);
		}
		return false;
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
