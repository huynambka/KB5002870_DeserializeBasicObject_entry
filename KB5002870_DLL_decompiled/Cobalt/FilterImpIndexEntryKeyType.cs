using Cobalt.CellStorage;

namespace Cobalt;

public class FilterImpIndexEntryKeyType : FilterImp
{
	private readonly FilterIndexEntryIndexNodeType _filter;

	public override bool FilterRequiresFullTraversal => false;

	public override bool FilterRequiresAllPathsDuringTraversal => false;

	public override MatchCharacteristics DataElementMatchCharacteristics => MatchCharacteristics.Nothing;

	public override MatchCharacteristics IndexEntryMatchCharacteristics => MatchCharacteristics.Some;

	public override bool FilterExcludesMostNodes => true;

	public FilterImpIndexEntryKeyType(DataElementGraph graph, CellDataElementGraph graph2, FilterIndexEntryIndexNodeType filter)
	{
		_filter = filter;
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		return false;
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		if (_filter.IndexNodeType != IndexNodeType.Nil)
		{
			return indexEntry.IndexNodeType == _filter.IndexNodeType;
		}
		return true;
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		if (node is DataElementGraph.IndexNode indexNode)
		{
			if (_filter.IndexNodeType != IndexNodeType.Nil)
			{
				return indexNode.IndexNodeId.IndexNodeType == _filter.IndexNodeType;
			}
			return true;
		}
		return false;
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		if (node is IndexNode indexNode)
		{
			if (_filter.IndexNodeType != IndexNodeType.Nil)
			{
				return indexNode.Type == _filter.IndexNodeType;
			}
			return true;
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
