using Cobalt.BlobStorage;
using Cobalt.CellStorage;

namespace Cobalt;

public class FilterImpStoreSize : FilterImp
{
	private readonly bool _matchAll;

	public override bool FilterRequiresFullTraversal => false;

	public override bool FilterRequiresAllPathsDuringTraversal => false;

	public override MatchCharacteristics DataElementMatchCharacteristics
	{
		get
		{
			if (!_matchAll)
			{
				return MatchCharacteristics.Nothing;
			}
			return MatchCharacteristics.Everything;
		}
	}

	public override MatchCharacteristics IndexEntryMatchCharacteristics
	{
		get
		{
			if (!_matchAll)
			{
				return MatchCharacteristics.Nothing;
			}
			return MatchCharacteristics.Everything;
		}
	}

	public override bool FilterExcludesMostNodes => !_matchAll;

	public FilterImpStoreSize(DataElementGraph graph, CellDataElementGraph graph2, FilterStoreSize filter)
	{
		long? num = null;
		if (graph is DataElementGraphOnStore dataElementGraphOnStore && dataElementGraphOnStore.UnderlyingHostBlobStore.SupportedQueries.HasFlag(HostBlobStore.SupportedQueriesFlags.ApproxStoreSize))
		{
			ApproxStoreSizeQuery approxStoreSizeQuery = new ApproxStoreSizeQuery();
			dataElementGraphOnStore.UnderlyingBxStore.Reader.ExecuteQuery(approxStoreSizeQuery);
			num = approxStoreSizeQuery.ApproxSize;
		}
		else if (graph2 != null)
		{
			num = graph2.Store.GetApproxStoreSize();
		}
		checked
		{
			if (num.HasValue)
			{
				if (filter.MatchAllIfStoreSizeGreater)
				{
					_matchAll = num.Value > (long)filter.SizeToCompare;
				}
				else
				{
					_matchAll = num.Value < (long)filter.SizeToCompare;
				}
			}
			else
			{
				_matchAll = true;
			}
		}
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		return _matchAll;
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		return _matchAll;
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		return _matchAll;
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		return _matchAll;
	}

	public override Match DataElementTypeMatchesFilter(DataElementType dataElementType)
	{
		if (!_matchAll)
		{
			return Match.No;
		}
		return Match.Yes;
	}

	public override bool ShouldTraverseToChildren(DataElementGraph.Node node)
	{
		return _matchAll;
	}

	public override bool ShouldTraverseToChildren(DataElementGraphNode node)
	{
		return _matchAll;
	}
}
