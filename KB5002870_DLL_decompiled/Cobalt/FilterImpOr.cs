using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.Graphing;
using Cobalt.CellStorage;

namespace Cobalt;

public class FilterImpOr : FilterImp
{
	private readonly FilterImp _orArg1;

	private readonly FilterImp _orArg2;

	public override bool IsFinished
	{
		get
		{
			if (_orArg1.IsFinished)
			{
				return _orArg2.IsFinished;
			}
			return false;
		}
	}

	public override bool FilterRequiresFullTraversal
	{
		get
		{
			if (!_orArg1.FilterRequiresFullTraversal)
			{
				return _orArg2.FilterRequiresFullTraversal;
			}
			return true;
		}
	}

	public override bool FilterRequiresAllPathsDuringTraversal
	{
		get
		{
			if (!_orArg1.FilterRequiresAllPathsDuringTraversal)
			{
				return _orArg2.FilterRequiresAllPathsDuringTraversal;
			}
			return true;
		}
	}

	public override MatchCharacteristics DataElementMatchCharacteristics
	{
		get
		{
			if (_orArg1.DataElementMatchCharacteristics == MatchCharacteristics.Everything || _orArg2.DataElementMatchCharacteristics == MatchCharacteristics.Everything)
			{
				return MatchCharacteristics.Everything;
			}
			if (_orArg1.DataElementMatchCharacteristics == MatchCharacteristics.Nothing && _orArg2.DataElementMatchCharacteristics == MatchCharacteristics.Nothing)
			{
				return MatchCharacteristics.Nothing;
			}
			return MatchCharacteristics.Some;
		}
	}

	public override MatchCharacteristics IndexEntryMatchCharacteristics
	{
		get
		{
			if (_orArg1.IndexEntryMatchCharacteristics == MatchCharacteristics.Everything || _orArg2.IndexEntryMatchCharacteristics == MatchCharacteristics.Everything)
			{
				return MatchCharacteristics.Everything;
			}
			if (_orArg1.IndexEntryMatchCharacteristics == MatchCharacteristics.Nothing && _orArg2.IndexEntryMatchCharacteristics == MatchCharacteristics.Nothing)
			{
				return MatchCharacteristics.Nothing;
			}
			return MatchCharacteristics.Some;
		}
	}

	public override ImmutableList<DataElementId> MatchesDataElementIdSuperset
	{
		get
		{
			ImmutableList<DataElementId> matchesDataElementIdSuperset = _orArg1.MatchesDataElementIdSuperset;
			ImmutableList<DataElementId> matchesDataElementIdSuperset2 = _orArg2.MatchesDataElementIdSuperset;
			if (matchesDataElementIdSuperset == null || matchesDataElementIdSuperset2 == null)
			{
				return null;
			}
			return ImmutableList.CreateRange<DataElementId>(((IEnumerable<DataElementId>)_orArg1.MatchesDataElementIdSuperset).Concat((IEnumerable<DataElementId>)_orArg2.MatchesDataElementIdSuperset));
		}
	}

	public override bool FilterExcludesMostNodes
	{
		get
		{
			if (_orArg1.FilterExcludesMostNodes)
			{
				return _orArg2.FilterExcludesMostNodes;
			}
			return false;
		}
	}

	public FilterImpOr(DataElementGraph graph, CellDataElementGraph graph2, FilterOr filter)
	{
		_orArg1 = FilterImp.CreateForFilter(graph, graph2, filter.OrArg1);
		_orArg2 = FilterImp.CreateForFilter(graph, graph2, filter.OrArg2);
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		if (!_orArg1.DataElementMatchesFilter(dataElement))
		{
			return _orArg2.DataElementMatchesFilter(dataElement);
		}
		return true;
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		if (!_orArg1.IndexEntryMatchesFilter(indexEntry))
		{
			return _orArg2.IndexEntryMatchesFilter(indexEntry);
		}
		return true;
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		if (!_orArg1.NodeMatchesFilter(node))
		{
			return _orArg2.NodeMatchesFilter(node);
		}
		return true;
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		if (!_orArg1.NodeMatchesFilter(node))
		{
			return _orArg2.NodeMatchesFilter(node);
		}
		return true;
	}

	public override Match DataElementTypeMatchesFilter(DataElementType dataElementType)
	{
		Match match = _orArg1.DataElementTypeMatchesFilter(dataElementType);
		Match match2 = _orArg1.DataElementTypeMatchesFilter(dataElementType);
		if (match == match2)
		{
			return match;
		}
		if (match == Match.Yes || match2 == Match.Yes)
		{
			return Match.Yes;
		}
		return Match.Maybe;
	}

	public override bool ShouldTraverseToChildren(DataElementGraph.Node node)
	{
		if (!_orArg1.ShouldTraverseToChildren(node))
		{
			return _orArg2.ShouldTraverseToChildren(node);
		}
		return true;
	}

	public override bool ShouldTraverseToChildren(DataElementGraphNode node)
	{
		if (!_orArg1.ShouldTraverseToChildren(node))
		{
			return _orArg2.ShouldTraverseToChildren(node);
		}
		return true;
	}

	public override void OnTraversalEnter(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
		_orArg1.OnTraversalEnter(traverser);
		_orArg2.OnTraversalEnter(traverser);
	}

	public override void OnTraversalEnter(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
		_orArg1.OnTraversalEnter(traverser);
		_orArg2.OnTraversalEnter(traverser);
	}

	public override void OnTraversalExit(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
		_orArg1.OnTraversalExit(traverser);
		_orArg2.OnTraversalExit(traverser);
	}

	public override void OnTraversalExit(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
		_orArg1.OnTraversalExit(traverser);
		_orArg2.OnTraversalExit(traverser);
	}
}
