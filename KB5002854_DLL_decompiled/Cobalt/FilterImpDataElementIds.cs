using System.Collections.Immutable;
using Cobalt.CellStorage;

namespace Cobalt;

public class FilterImpDataElementIds : FilterImp
{
	private readonly FilterDataElementIds _filter;

	public override bool FilterRequiresFullTraversal => false;

	public override bool FilterRequiresAllPathsDuringTraversal => false;

	public override MatchCharacteristics DataElementMatchCharacteristics
	{
		get
		{
			if (_filter.DataElementIds.Count != 0)
			{
				return MatchCharacteristics.Some;
			}
			return MatchCharacteristics.Nothing;
		}
	}

	public override MatchCharacteristics IndexEntryMatchCharacteristics => MatchCharacteristics.Nothing;

	public override ImmutableList<DataElementId> MatchesDataElementIdSuperset => _filter.DataElementIds;

	public override bool FilterExcludesMostNodes => true;

	public FilterImpDataElementIds(DataElementGraph graph, CellDataElementGraph graph2, FilterDataElementIds filter)
	{
		_filter = filter;
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		return _filter.DataElementIds.Contains(dataElement.Id);
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		return false;
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		if (node is DataElementGraph.DataElementNode dataElementNode)
		{
			return _filter.DataElementIds.Contains(dataElementNode.Id);
		}
		return false;
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		if (node is DataElementNode dataElementNode)
		{
			return _filter.DataElementIds.Contains(dataElementNode.Id.AsDataElementId);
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
