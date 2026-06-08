namespace Cobalt;

public class FilterImpUnknown : FilterImp
{
	private readonly Filter.UnsupportedBehavior _unsupportedBehavior;

	public override bool FilterRequiresFullTraversal => false;

	public override bool FilterRequiresAllPathsDuringTraversal => false;

	public override MatchCharacteristics DataElementMatchCharacteristics => MatchCharacteristics.Some;

	public override MatchCharacteristics IndexEntryMatchCharacteristics => MatchCharacteristics.Some;

	public override bool FilterExcludesMostNodes => _unsupportedBehavior == Filter.UnsupportedBehavior.DoNotMatch;

	public FilterImpUnknown(Filter.UnsupportedBehavior unsupportedBehavior)
	{
		_unsupportedBehavior = unsupportedBehavior;
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		return MatchesAll();
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		return MatchesAll();
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		return MatchesAll();
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		return MatchesAll();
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

	private bool MatchesAll()
	{
		if (_unsupportedBehavior == Filter.UnsupportedBehavior.Fail)
		{
			throw new ErrorExceptionTag(23659853u, ErrorValue.UnsupportedQueryChangesFilter);
		}
		return _unsupportedBehavior == Filter.UnsupportedBehavior.Match;
	}
}
