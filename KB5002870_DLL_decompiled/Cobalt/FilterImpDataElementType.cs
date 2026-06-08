using Cobalt.CellStorage;

namespace Cobalt;

public class FilterImpDataElementType : FilterImp
{
	private readonly FilterDataElementType _filter;

	public override bool FilterRequiresFullTraversal => false;

	public override bool FilterRequiresAllPathsDuringTraversal => false;

	public override MatchCharacteristics DataElementMatchCharacteristics
	{
		get
		{
			if (_filter.DataElementType != DataElementType.Nil)
			{
				return MatchCharacteristics.Some;
			}
			return MatchCharacteristics.Nothing;
		}
	}

	public override MatchCharacteristics IndexEntryMatchCharacteristics => MatchCharacteristics.Nothing;

	public override bool FilterExcludesMostNodes
	{
		get
		{
			if (_filter.DataElementType != DataElementType.ObjectGroup)
			{
				return _filter.DataElementType != DataElementType.ObjectDataBlob;
			}
			return false;
		}
	}

	public FilterImpDataElementType(DataElementGraph graph, CellDataElementGraph graph2, FilterDataElementType filter)
	{
		_filter = filter;
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		return dataElement.Type == _filter.DataElementType;
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		return false;
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		if (node is DataElementGraph.DataElementNode dataElementNode)
		{
			return dataElementNode.Type == _filter.DataElementType;
		}
		return false;
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		if (node is DataElementNode dataElementNode)
		{
			return dataElementNode.Type == _filter.DataElementType;
		}
		return false;
	}

	public override Match DataElementTypeMatchesFilter(DataElementType dataElementType)
	{
		if (_filter.DataElementType != dataElementType)
		{
			return Match.No;
		}
		return Match.Yes;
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
