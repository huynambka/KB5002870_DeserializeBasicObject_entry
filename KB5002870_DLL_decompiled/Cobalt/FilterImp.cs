using System;
using System.Collections.Immutable;
using Cobalt.Base.Graphing;
using Cobalt.CellStorage;
using Cobalt.Reflection;

namespace Cobalt;

public abstract class FilterImp
{
	public enum Match
	{
		Yes,
		No,
		Maybe
	}

	public enum MatchCharacteristics
	{
		Everything,
		Nothing,
		Some
	}

	public virtual bool IsFinished => false;

	public abstract bool FilterRequiresFullTraversal { get; }

	public abstract bool FilterRequiresAllPathsDuringTraversal { get; }

	public abstract MatchCharacteristics DataElementMatchCharacteristics { get; }

	public abstract MatchCharacteristics IndexEntryMatchCharacteristics { get; }

	public virtual ImmutableList<DataElementId> MatchesDataElementIdSuperset => null;

	public bool MatchesEverything
	{
		get
		{
			if (DataElementMatchCharacteristics == MatchCharacteristics.Everything)
			{
				return IndexEntryMatchCharacteristics == MatchCharacteristics.Everything;
			}
			return false;
		}
	}

	public bool MatchesNothing
	{
		get
		{
			if (DataElementMatchCharacteristics == MatchCharacteristics.Nothing)
			{
				return IndexEntryMatchCharacteristics == MatchCharacteristics.Nothing;
			}
			return false;
		}
	}

	public abstract bool FilterExcludesMostNodes { get; }

	public abstract bool DataElementMatchesFilter(DataElement dataElement);

	public abstract bool IndexEntryMatchesFilter(IndexEntry indexEntry);

	public abstract bool NodeMatchesFilter(DataElementGraph.Node node);

	public abstract bool NodeMatchesFilter(DataElementGraphNode node);

	public abstract Match DataElementTypeMatchesFilter(DataElementType dataElementType);

	public abstract bool ShouldTraverseToChildren(DataElementGraph.Node node);

	public abstract bool ShouldTraverseToChildren(DataElementGraphNode node);

	public virtual void OnTraversalEnter(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
	}

	public virtual void OnTraversalEnter(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
	}

	public virtual void OnTraversalExit(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
	}

	public virtual void OnTraversalExit(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
	}

	public static FilterImp CreateForFilter(DataElementGraph graph, CellDataElementGraph graph2, Filter filter)
	{
		if (filter == null)
		{
			return new FilterImpAll(graph, graph2, new FilterAll());
		}
		if (filter is FilterCustom)
		{
			return FilterImpCustom.CreateFilterImp(graph, graph2, (FilterCustom)filter);
		}
		FilterImpAttribute singleCustomAttribute = GetAttribute.GetSingleCustomAttribute<FilterImpAttribute>(filter.GetType());
		if (singleCustomAttribute == null)
		{
			return new FilterImpUnknown(filter.RequiredUnsupportedBehavior);
		}
		return (FilterImp)Activator.CreateInstance(singleCustomAttribute.ImplementationClass, graph, graph2, filter);
	}
}
