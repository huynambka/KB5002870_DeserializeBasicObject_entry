using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Graphing;
using Cobalt.CellStorage;

namespace Cobalt;

public class FilterImpIndexHierarchy : FilterImp
{
	public class SubtreeMatch
	{
		private readonly GraphIterator<DataElementGraph.Node>.PathNode _filterStart;

		private readonly FilterIndexHierarchy.Depth _depth;

		private GraphIterator<DataElementGraph.Node>.PathNode _filterSuspended;

		private bool _finished;

		private bool _traversedFirstCellEdge;

		private int _traversedNodeCount;

		public DataElementGraph.Node Root => _filterStart.TheNode;

		public bool IsFinished => _finished;

		public SubtreeMatch(FilterIndexHierarchy filter, GraphIterator<DataElementGraph.Node>.PathNode startNode)
		{
			_filterStart = startNode;
			_depth = filter.TheDepth;
		}

		public bool NodeMatchesFilter(DataElementGraph.Node node)
		{
			return !_finished && _filterSuspended == null;
		}

		public bool ShouldTraverseToChildren(DataElementGraph.Node node)
		{
			if (!_finished)
			{
				return _filterSuspended == null;
			}
			return false;
		}

		public void OnTraversalEnter(DepthFirstTraverser<DataElementGraph.Node> traverser)
		{
			if (_finished || _filterSuspended != null)
			{
				return;
			}
			bool flag;
			if (traverser.Iterator.CurrentPathNode == _filterStart)
			{
				flag = false;
			}
			else if (!(traverser.CurrentNode is DataElementGraph.IndexNode))
			{
				flag = traverser.CurrentNode is DataElementGraph.DataElementNode && !_depth.HasFlag(FilterIndexHierarchy.Depth.TraverseDataElementEdges);
			}
			else
			{
				DataElementGraph.IndexNode indexNode = (DataElementGraph.IndexNode)traverser.CurrentNode;
				flag = indexNode.IndexNodeId.IndexNodeType switch
				{
					IndexNodeType.Root => true, 
					IndexNodeType.RevisionId => !_depth.HasFlag(FilterIndexHierarchy.Depth.TraverseRevisionEdges), 
					IndexNodeType.CellId => (!_depth.HasFlag(FilterIndexHierarchy.Depth.TraverseFirstCellEdge) || _traversedFirstCellEdge) && !_depth.HasFlag(FilterIndexHierarchy.Depth.TraverseCellEdges), 
					_ => throw new MissingCodeException(), 
				};
				if (_filterStart != null && indexNode.IndexNodeId.IndexNodeType == IndexNodeType.CellId)
				{
					_traversedFirstCellEdge = true;
				}
				if (_depth.Equals(FilterIndexHierarchy.Depth.TraverseNone))
				{
					_finished = true;
				}
			}
			if (_traversedNodeCount == 1 && _depth.HasFlag(FilterIndexHierarchy.Depth.TraverseFirstEdge))
			{
				flag = false;
			}
			if (flag)
			{
				_filterSuspended = traverser.Iterator.CurrentPathNode;
			}
			checked
			{
				_traversedNodeCount++;
			}
		}

		public void OnTraversalExit(DepthFirstTraverser<DataElementGraph.Node> traverser)
		{
			if (_finished)
			{
				return;
			}
			if (_filterSuspended != null)
			{
				if (traverser.Iterator.CurrentPathNode == _filterStart)
				{
					Log.WriteTag(23659848u, ComponentId.CellStorage, Log.Level.Critical, "InternalImplementationFailure filter recursed during traversal");
					throw new ErrorExceptionTag(23659849u, ErrorValue.InternalImplementationFailure28, "InternalImplementationFailure filter recursed during traversal");
				}
				if (traverser.Iterator.CurrentPathNode == _filterSuspended)
				{
					if (_depth.Equals(FilterIndexHierarchy.Depth.TraverseFirstEdge))
					{
						_finished = true;
					}
					_filterSuspended = null;
				}
			}
			else if (traverser.Iterator.CurrentPathNode == _filterStart)
			{
				_finished = true;
			}
		}
	}

	public class SubtreeMatch2
	{
		private readonly GraphIterator<DataElementGraphNode>.PathNode _filterStart;

		private readonly FilterIndexHierarchy.Depth _depth;

		private GraphIterator<DataElementGraphNode>.PathNode _filterSuspended;

		private bool _finished;

		private bool _traversedFirstCellEdge;

		private int _traversedNodeCount;

		public DataElementGraphNode Root => _filterStart.TheNode;

		public bool IsFinished => _finished;

		public SubtreeMatch2(FilterIndexHierarchy filter, GraphIterator<DataElementGraphNode>.PathNode startNode)
		{
			_filterStart = startNode;
			_depth = filter.TheDepth;
		}

		public bool NodeMatchesFilter(DataElementGraphNode node)
		{
			return !_finished && _filterSuspended == null;
		}

		public bool ShouldTraverseToChildren(DataElementGraphNode node)
		{
			if (!_finished)
			{
				return _filterSuspended == null;
			}
			return false;
		}

		public void OnTraversalEnter(DepthFirstTraverser<DataElementGraphNode> traverser)
		{
			if (_finished || _filterSuspended != null)
			{
				return;
			}
			bool flag;
			if (traverser.Iterator.CurrentPathNode == _filterStart)
			{
				flag = false;
			}
			else if (!(traverser.CurrentNode is IndexNode))
			{
				flag = traverser.CurrentNode is DataElementNode && !_depth.HasFlag(FilterIndexHierarchy.Depth.TraverseDataElementEdges);
			}
			else
			{
				if (traverser.CurrentNode is RevisionNode)
				{
					flag = !_depth.HasFlag(FilterIndexHierarchy.Depth.TraverseRevisionEdges);
				}
				else
				{
					if (!(traverser.CurrentNode is CellNodeX))
					{
						throw new MissingCodeException();
					}
					flag = (!_depth.HasFlag(FilterIndexHierarchy.Depth.TraverseFirstCellEdge) || _traversedFirstCellEdge) && !_depth.HasFlag(FilterIndexHierarchy.Depth.TraverseCellEdges);
				}
				if (_filterStart != null && traverser.CurrentNode is CellNodeX)
				{
					_traversedFirstCellEdge = true;
				}
				if (_depth.Equals(FilterIndexHierarchy.Depth.TraverseNone))
				{
					_finished = true;
				}
			}
			if (_traversedNodeCount == 1 && _depth.HasFlag(FilterIndexHierarchy.Depth.TraverseFirstEdge))
			{
				flag = false;
			}
			if (flag)
			{
				_filterSuspended = traverser.Iterator.CurrentPathNode;
			}
			checked
			{
				_traversedNodeCount++;
			}
		}

		public void OnTraversalExit(DepthFirstTraverser<DataElementGraphNode> traverser)
		{
			if (_finished)
			{
				return;
			}
			if (_filterSuspended != null)
			{
				if (traverser.Iterator.CurrentPathNode == _filterStart)
				{
					Log.WriteTag(23659850u, ComponentId.CellStorage, Log.Level.Critical, "InternalImplementationFailure filter recursed during traversal");
					throw new ErrorExceptionTag(23659851u, ErrorValue.InternalImplementationFailure28, "InternalImplementationFailure filter recursed during traversal");
				}
				if (traverser.Iterator.CurrentPathNode == _filterSuspended)
				{
					if (_depth.Equals(FilterIndexHierarchy.Depth.TraverseFirstEdge))
					{
						_finished = true;
					}
					_filterSuspended = null;
				}
			}
			else if (traverser.Iterator.CurrentPathNode == _filterStart)
			{
				_finished = true;
			}
		}
	}

	private readonly FilterIndexHierarchy _filter;

	private readonly List<SubtreeMatch> _subtreeMatches = new List<SubtreeMatch>();

	private readonly List<SubtreeMatch2> _subtreeMatches2 = new List<SubtreeMatch2>();

	public override bool IsFinished
	{
		get
		{
			if (!_filter.HierarchyRootContainsWildcards && _subtreeMatches.Count == 1)
			{
				return _subtreeMatches[0].IsFinished;
			}
			return false;
		}
	}

	public override bool FilterRequiresFullTraversal => true;

	public override bool FilterRequiresAllPathsDuringTraversal => true;

	public override MatchCharacteristics DataElementMatchCharacteristics => MatchCharacteristics.Some;

	public override MatchCharacteristics IndexEntryMatchCharacteristics => MatchCharacteristics.Some;

	public override bool FilterExcludesMostNodes => true;

	public FilterImpIndexHierarchy(DataElementGraph graph, CellDataElementGraph graph2, FilterIndexHierarchy filter)
	{
		_filter = filter;
	}

	public override bool DataElementMatchesFilter(DataElement dataElement)
	{
		throw new NotSupportedException();
	}

	public override bool IndexEntryMatchesFilter(IndexEntry indexEntry)
	{
		throw new NotSupportedException();
	}

	public override bool NodeMatchesFilter(DataElementGraph.Node node)
	{
		return _subtreeMatches.Any((SubtreeMatch subtreeMatch) => subtreeMatch.NodeMatchesFilter(node));
	}

	public override bool NodeMatchesFilter(DataElementGraphNode node)
	{
		return _subtreeMatches2.Any((SubtreeMatch2 subtreeMatch) => subtreeMatch.NodeMatchesFilter(node));
	}

	public override Match DataElementTypeMatchesFilter(DataElementType dataElementType)
	{
		return Match.Maybe;
	}

	public override bool ShouldTraverseToChildren(DataElementGraph.Node node)
	{
		if (_filter.TheDepth.HasFlag(FilterIndexHierarchy.Depth.OnlyTopLevelKeyTopologies) && node is DataElementGraph.IndexNode { IndexNodeId: var indexNodeId } && indexNodeId.IndexNodeType == _filter.HierarchyRoot.IndexNodeType && !NodeMatchesFilter(node))
		{
			return false;
		}
		if (!_filter.HierarchyRootContainsWildcards)
		{
			if (_subtreeMatches.Count != 0)
			{
				return _subtreeMatches.Any((SubtreeMatch subtreeMatch) => subtreeMatch.ShouldTraverseToChildren(node));
			}
			return true;
		}
		return true;
	}

	public override bool ShouldTraverseToChildren(DataElementGraphNode node)
	{
		if (_filter.TheDepth.HasFlag(FilterIndexHierarchy.Depth.OnlyTopLevelKeyTopologies) && node is IndexNode indexNode && indexNode.Type == _filter.HierarchyRoot.IndexNodeType && !NodeMatchesFilter(node))
		{
			return false;
		}
		if (!_filter.HierarchyRootContainsWildcards)
		{
			if (_subtreeMatches2.Count != 0)
			{
				return _subtreeMatches2.Any((SubtreeMatch2 subtreeMatch) => subtreeMatch.ShouldTraverseToChildren(node));
			}
			return true;
		}
		return true;
	}

	public override void OnTraversalEnter(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
		if (traverser.CurrentNode is DataElementGraph.IndexNode)
		{
			DataElementGraph.IndexNode asIndexNode = (DataElementGraph.IndexNode)traverser.CurrentNode;
			if (_filter.HierarchyRootMatchesKey(asIndexNode.IndexNodeId) && _subtreeMatches.All((SubtreeMatch subtree) => subtree.Root != asIndexNode))
			{
				_subtreeMatches.Add(new SubtreeMatch(_filter, traverser.Iterator.CurrentPathNode));
				traverser.DeferCycleDetectionToCurrentNode();
			}
		}
		foreach (SubtreeMatch subtreeMatch in _subtreeMatches)
		{
			subtreeMatch.OnTraversalEnter(traverser);
		}
	}

	public override void OnTraversalEnter(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
		if (traverser.CurrentNode is IndexNode)
		{
			IndexNode asIndexNode = (IndexNode)traverser.CurrentNode;
			if (_filter.HierarchyRootMatchesKey(asIndexNode.Id.AsIndexNodeId) && _subtreeMatches2.All((SubtreeMatch2 subtree) => subtree.Root != asIndexNode))
			{
				_subtreeMatches2.Add(new SubtreeMatch2(_filter, traverser.Iterator.CurrentPathNode));
				traverser.DeferCycleDetectionToCurrentNode();
			}
		}
		foreach (SubtreeMatch2 item in _subtreeMatches2)
		{
			item.OnTraversalEnter(traverser);
		}
	}

	public override void OnTraversalExit(DepthFirstTraverser<DataElementGraph.Node> traverser)
	{
		foreach (SubtreeMatch subtreeMatch in _subtreeMatches)
		{
			subtreeMatch.OnTraversalExit(traverser);
		}
	}

	public override void OnTraversalExit(DepthFirstTraverser<DataElementGraphNode> traverser)
	{
		foreach (SubtreeMatch2 item in _subtreeMatches2)
		{
			item.OnTraversalExit(traverser);
		}
	}
}
