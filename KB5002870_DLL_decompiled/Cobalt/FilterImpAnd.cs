using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.Graphing;
using Cobalt.CellStorage;

namespace Cobalt;

public class FilterImpAnd : FilterImp
{
	private readonly FilterImp _andArg1;

	private readonly FilterImp _andArg2;

	public override bool IsFinished
	{
		get
		{
			if (!_andArg1.IsFinished)
			{
				return _andArg2.IsFinished;
			}
			return true;
		}
	}

	public override bool FilterRequiresFullTraversal
	{
		get
		{
			if (!_andArg1.FilterRequiresFullTraversal)
			{
				return _andArg2.FilterRequiresFullTraversal;
			}
			return true;
		}
	}

	public override bool FilterRequiresAllPathsDuringTraversal
	{
		get
		{
			if (!_andArg1.FilterRequiresAllPathsDuringTraversal)
			{
				return _andArg2.FilterRequiresAllPathsDuringTraversal;
			}
			return true;
		}
	}

	public override MatchCharacteristics DataElementMatchCharacteristics
	{
		get
		{
			if (_andArg1.DataElementMatchCharacteristics == MatchCharacteristics.Nothing || _andArg2.DataElementMatchCharacteristics == MatchCharacteristics.Nothing)
			{
				return MatchCharacteristics.Nothing;
			}
			if (_andArg1.DataElementMatchCharacteristics == MatchCharacteristics.Everything && _andArg2.DataElementMatchCharacteristics == MatchCharacteristics.Everything)
			{
				return MatchCharacteristics.Everything;
			}
			return MatchCharacteristics.Some;
		}
	}

	public override MatchCharacteristics IndexEntryMatchCharacteristics
	{
		get
		{
			if (_andArg1.IndexEntryMatchCharacteristics == MatchCharacteristics.Nothing || _andArg2.IndexEntryMatchCharacteristics == MatchCharacteristics.Nothing)
			{
				return MatchCharacteristics.Nothing;
			}
			if (_andArg1.IndexEntryMatchCharacteristics == MatchCharacteristics.Everything && _andArg2.IndexEntryMatchCharacteristics == MatchCharacteristics.Everything)
			{
				return MatchCharacteristics.Everything;
			}
			return MatchCharacteristics.Some;
		}
	}

	public override ImmutableList<DataElementId> MatchesDataElementIdSuperset
	{
		get
		{
			ImmutableList<DataElementId> matchesDataElementIdSuperset = _andArg1.MatchesDataElementIdSuperset;
			ImmutableList<DataElementId> matchesDataElementIdSuperset2 = _andArg2.MatchesDataElementIdSuperset;
			if (matchesDataElementIdSuperset == null && matchesDataElementIdSuperset2 == null)
			{
				return null;
			}
			if (matchesDataElementIdSuperset != null && matchesDataElementIdSuperset2 != null)
			{
				return ImmutableList.CreateRange<DataElementId>(((IEnumerable<DataElementId>)matchesDataElementIdSuperset).Intersect((IEnumerable<DataElementId>)matchesDataElementIdSuperset2));
			}
			if (matchesDataElementIdSuperset == null)
			{
				return matchesDataElementIdSuperset2;
			}
			return matchesDataElementIdSuperset;
		}
	}

	public override bool FilterExcludesMostNodes
	{
		get
		{
			if (!_andArg1.FilterExcludesMostNodes)
			{
				return _andArg2.FilterExcludesMostNodes;
			}
			return true;
		}
	}

	public FilterImpAnd(DataElementGraph graph, CellDataElementGraph graph2, FilterAnd filter)
	{
		_andArg1 = FilterImp.CreateForFilter(graph, graph2, filter.AndArg1);
		_andArg2 = FilterImp.CreateForFilter(graph, graph2, filter.AndArg2);
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		if (_andArg1.DataElementMatchesFilter(dataElement))
		{
			return _andArg2.DataElementMatchesFilter(dataElement);
		}
		return false;
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		if (_andArg1.IndexEntryMatchesFilter(indexEntry))
		{
			return _andArg2.IndexEntryMatchesFilter(indexEntry);
		}
		return false;
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		if (_andArg1.NodeMatchesFilter(node))
		{
			return _andArg2.NodeMatchesFilter(node);
		}
		return false;
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		if (_andArg1.NodeMatchesFilter(node))
		{
			return _andArg2.NodeMatchesFilter(node);
		}
		return false;
	}

	public override Match DataElementTypeMatchesFilter(DataElementType dataElementType)
	{
		Match match = _andArg1.DataElementTypeMatchesFilter(dataElementType);
		Match match2 = _andArg1.DataElementTypeMatchesFilter(dataElementType);
		if (match == match2)
		{
			return match;
		}
		if (match == Match.No || match2 == Match.No)
		{
			return Match.No;
		}
		return Match.Yes;
	}

	public override bool ShouldTraverseToChildren(DataElementGraph.Node node)
	{
		if (_andArg1.ShouldTraverseToChildren(node))
		{
			return _andArg2.ShouldTraverseToChildren(node);
		}
		return false;
	}

	public override bool ShouldTraverseToChildren(DataElementGraphNode node)
	{
		if (_andArg1.ShouldTraverseToChildren(node))
		{
			return _andArg2.ShouldTraverseToChildren(node);
		}
		return false;
	}

	public override void OnTraversalEnter(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
		_andArg1.OnTraversalEnter(traverser);
		_andArg2.OnTraversalEnter(traverser);
	}

	public override void OnTraversalEnter(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
		_andArg1.OnTraversalEnter(traverser);
		_andArg2.OnTraversalEnter(traverser);
	}

	public override void OnTraversalExit(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
		_andArg1.OnTraversalExit(traverser);
		_andArg2.OnTraversalExit(traverser);
	}

	public override void OnTraversalExit(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
		_andArg1.OnTraversalExit(traverser);
		_andArg2.OnTraversalExit(traverser);
	}
}
