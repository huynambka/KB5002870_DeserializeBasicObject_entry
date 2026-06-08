using System;
using Cobalt.Base.Graphing;
using Cobalt.CellStorage;
using Cobalt.PerformanceTracing;

namespace Cobalt;

public class FilterImpCellHierarchy : FilterImp
{
	private readonly DataElementGraph _graph;

	private readonly CellDataElementGraph _graph2;

	private readonly FilterCellHierarchy _filter;

	private FilterImp _filterImp;

	public override bool IsFinished => EffectiveFilterImp.IsFinished;

	public override bool FilterRequiresFullTraversal => EffectiveFilterImp.FilterRequiresFullTraversal;

	public override bool FilterRequiresAllPathsDuringTraversal => EffectiveFilterImp.FilterRequiresAllPathsDuringTraversal;

	public override MatchCharacteristics DataElementMatchCharacteristics => MatchCharacteristics.Some;

	public override MatchCharacteristics IndexEntryMatchCharacteristics => MatchCharacteristics.Some;

	public override bool FilterExcludesMostNodes => EffectiveFilterImp.FilterExcludesMostNodes;

	public FilterImp EffectiveFilterImp
	{
		get
		{
			try
			{
				if (_filterImp == null)
				{
					if (_graph != null)
					{
						EnsureFilterImp();
					}
					else
					{
						EnsureFilterImpGraph2();
					}
				}
				return _filterImp;
			}
			catch (Exception ex)
			{
				Log.WriteTag(23659852u, ComponentId.CellStorage, Log.Level.Error, "FilterImpCellHierarchy failed with exception: {0}", ex);
				throw;
			}
		}
	}

	public FilterImpCellHierarchy(DataElementGraph graph, CellDataElementGraph graph2, FilterCellHierarchy filter)
	{
		_graph = graph;
		_graph2 = graph2;
		_filter = filter;
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		return EffectiveFilterImp.DataElementMatchesFilter(dataElement);
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		return EffectiveFilterImp.IndexEntryMatchesFilter(indexEntry);
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		return EffectiveFilterImp.NodeMatchesFilter(node);
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		return EffectiveFilterImp.NodeMatchesFilter(node);
	}

	public override Match DataElementTypeMatchesFilter(DataElementType dataElementType)
	{
		return Match.Maybe;
	}

	public override bool ShouldTraverseToChildren(DataElementGraph.Node node)
	{
		return EffectiveFilterImp.ShouldTraverseToChildren(node);
	}

	public override bool ShouldTraverseToChildren(DataElementGraphNode node)
	{
		return EffectiveFilterImp.ShouldTraverseToChildren(node);
	}

	public override void OnTraversalEnter(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
		EffectiveFilterImp.OnTraversalEnter(traverser);
	}

	public override void OnTraversalEnter(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
		EffectiveFilterImp.OnTraversalEnter(traverser);
	}

	public override void OnTraversalExit(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
		EffectiveFilterImp.OnTraversalExit(traverser);
	}

	public override void OnTraversalExit(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
		EffectiveFilterImp.OnTraversalExit(traverser);
	}

	private void EnsureFilterImp()
	{
		using (ComponentTracer.Create(ComponentId.DataElementGraph, "EnsureFilterImp", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CellStorage\\FilterImp.cs", 1689))
		{
			FilterIndexHierarchy filterIndexHierarchy = new FilterIndexHierarchy(IndexNodeId.Root, FilterIndexHierarchy.Depth.TraverseFirstEdge);
			Filter filter = (_filter.MatchRootCell ? filterIndexHierarchy : null);
			if (_graph.RootNode != null && _graph.RootNode.ChildStorageManifestNode != null && _graph.RootNode.ChildStorageManifestNode.TheStorageManifest.RootCells.TryGetValue(_filter.RootCellToStartAt, out var value))
			{
				if (_filter.MatchRootCell)
				{
					FilterIndexHierarchy orArg = new FilterIndexHierarchy(new IndexNodeId(value), FilterIndexHierarchy.Depth.SingleLevel | FilterIndexHierarchy.Depth.OnlyTopLevelKeyTopologies);
					filter = new FilterOr(filter, orArg);
				}
				if (_filter.IndexOfChildCell >= 0)
				{
					DataElementGraph.CellIndexNode cellIndexNode = _graph.FindIndexNode<DataElementGraph.CellIndexNode>(new IndexNodeId(value));
					DataElementGraph.RevisionIndexNode revisionIndexNode = ((cellIndexNode != null && cellIndexNode.ChildCellManifestNode != null) ? _graph.FindIndexNode<DataElementGraph.RevisionIndexNode>(new IndexNodeId(cellIndexNode.ChildCellManifestNode.TheCellManifest.CurrentRevisionId)) : null);
					if (revisionIndexNode != null && revisionIndexNode.TheRevisionManifestNode != null)
					{
						DataElementGraph.RevisionManifestNode theRevisionManifestNode = revisionIndexNode.TheRevisionManifestNode;
						DataElementGraph.RevisionObjectTraverser revisionObjectTraverser = new DataElementGraph.RevisionObjectTraverser(_graph, theRevisionManifestNode);
						int num = _filter.IndexOfChildCell;
						foreach (ObjectStateInObjectGroup item in revisionObjectTraverser)
						{
							if (num < item.CellRefs.Count)
							{
								FilterIndexHierarchy orArg2 = new FilterIndexHierarchy(new IndexNodeId(item.CellRefs[num]), FilterIndexHierarchy.Depth.SingleLevel | FilterIndexHierarchy.Depth.OnlyTopLevelKeyTopologies);
								filter = new FilterOr(filter, orArg2);
								break;
							}
							num = checked(num - item.CellRefs.Count);
						}
					}
				}
			}
			_filterImp = FilterImp.CreateForFilter(_graph, _graph2, filter);
		}
	}

	private void EnsureFilterImpGraph2()
	{
		using (ComponentTracer.Create(ComponentId.DataElementGraphNew, "EnsureFilterImpGraph2", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CellStorage\\FilterImp.cs", 1751))
		{
			FilterIndexHierarchy filterIndexHierarchy = new FilterIndexHierarchy(IndexNodeId.Root, FilterIndexHierarchy.Depth.TraverseFirstEdge);
			Filter filter = (_filter.MatchRootCell ? filterIndexHierarchy : null);
			if (_graph2.StorageManifest != null && _graph2.StorageManifest.TryGetRootCell(_filter.RootCellToStartAt, out var cell))
			{
				if (_filter.MatchRootCell)
				{
					FilterIndexHierarchy orArg = new FilterIndexHierarchy(new IndexNodeId(cell.CellId), FilterIndexHierarchy.Depth.SingleLevel | FilterIndexHierarchy.Depth.OnlyTopLevelKeyTopologies);
					filter = new FilterOr(filter, orArg);
				}
				if (_filter.IndexOfChildCell >= 0 && cell.RevisionManifestNode != null)
				{
					DepthFirstTraverser<ObjectPartition> revisionObjectGraphDepthFirstTraverser = cell.RevisionManifestNode.GetRevisionObjectGraphDepthFirstTraverser();
					int num = _filter.IndexOfChildCell;
					foreach (ObjectPartition item in revisionObjectGraphDepthFirstTraverser)
					{
						if (num < item.CellReferences.Count)
						{
							FilterIndexHierarchy orArg2 = new FilterIndexHierarchy(new IndexNodeId(item.CellReferences[num].CellId), FilterIndexHierarchy.Depth.SingleLevel | FilterIndexHierarchy.Depth.OnlyTopLevelKeyTopologies);
							filter = new FilterOr(filter, orArg2);
							break;
						}
						num = checked(num - item.CellReferences.Count);
					}
				}
			}
			_filterImp = FilterImp.CreateForFilter(_graph, _graph2, filter);
		}
	}
}
