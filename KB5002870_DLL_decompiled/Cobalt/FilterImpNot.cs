using System.Collections.Immutable;
using Cobalt.Base.Graphing;
using Cobalt.CellStorage;

namespace Cobalt;

public class FilterImpNot : FilterImp
{
	private readonly FilterImp _notArg;

	public override bool IsFinished => _notArg.IsFinished;

	public override bool FilterRequiresFullTraversal => _notArg.FilterRequiresFullTraversal;

	public override bool FilterRequiresAllPathsDuringTraversal => _notArg.FilterRequiresAllPathsDuringTraversal;

	public override MatchCharacteristics DataElementMatchCharacteristics
	{
		get
		{
			if (_notArg.DataElementMatchCharacteristics == MatchCharacteristics.Everything)
			{
				return MatchCharacteristics.Nothing;
			}
			if (_notArg.DataElementMatchCharacteristics == MatchCharacteristics.Nothing)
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
			if (_notArg.IndexEntryMatchCharacteristics == MatchCharacteristics.Everything)
			{
				return MatchCharacteristics.Nothing;
			}
			if (_notArg.IndexEntryMatchCharacteristics == MatchCharacteristics.Nothing)
			{
				return MatchCharacteristics.Everything;
			}
			return MatchCharacteristics.Some;
		}
	}

	public override ImmutableList<DataElementId> MatchesDataElementIdSuperset => null;

	public override bool FilterExcludesMostNodes => _notArg.FilterExcludesMostNodes;

	public FilterImpNot(DataElementGraph graph, CellDataElementGraph graph2, FilterNot filter)
	{
		_notArg = FilterImp.CreateForFilter(graph, graph2, filter.NotArg);
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		return !_notArg.DataElementMatchesFilter(dataElement);
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		return !_notArg.IndexEntryMatchesFilter(indexEntry);
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		return !_notArg.NodeMatchesFilter(node);
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		return !_notArg.NodeMatchesFilter(node);
	}

	public override Match DataElementTypeMatchesFilter(DataElementType dataElementType)
	{
		return _notArg.DataElementTypeMatchesFilter(dataElementType).Not();
	}

	public override bool ShouldTraverseToChildren(DataElementGraph.Node node)
	{
		return _notArg.ShouldTraverseToChildren(node);
	}

	public override bool ShouldTraverseToChildren(DataElementGraphNode node)
	{
		return _notArg.ShouldTraverseToChildren(node);
	}

	public override void OnTraversalEnter(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
		_notArg.OnTraversalEnter(traverser);
	}

	public override void OnTraversalEnter(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
		_notArg.OnTraversalEnter(traverser);
	}

	public override void OnTraversalExit(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
		_notArg.OnTraversalExit(traverser);
	}

	public override void OnTraversalExit(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
		_notArg.OnTraversalExit(traverser);
	}
}
