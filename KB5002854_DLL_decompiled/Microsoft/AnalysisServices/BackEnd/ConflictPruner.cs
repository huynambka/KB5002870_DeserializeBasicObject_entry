using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class ConflictPruner : IConflictPruner
{
	private List<IGraphEdge> _existingEdges;

	private Graph<TableHelperObject, IGraphEdge> _graph;

	private AncestorDescendentMap<TableHelperObject> _ancDescMap;

	private double _maxScoreGapForParallelEdges;

	private double _maxScoreGapForCycle;

	private double _maxScoreGapForMultiPaths;

	private int _sameFromColumnCount;

	private int _parallelEdgeCount;

	private int _cycleCount;

	private int _multiPathCount;

	protected bool SkipCandidatesWithDataContainmentSufficientTrue { get; set; }

	protected ConflictCasePruningAction PruneCycle { get; set; }

	protected ConflictCasePruningAction PruneParallelEdge { get; set; }

	protected ConflictCasePruningAction PruneMultiPath { get; set; }

	protected ConflictCasePruningAction PruneDuplicateForeignKey { get; set; }

	public int PruningByConflictCount => _sameFromColumnCount + _parallelEdgeCount + _cycleCount + _multiPathCount;

	public double MaxScoreGapForParallelEdges
	{
		get
		{
			return _maxScoreGapForParallelEdges;
		}
		set
		{
			if (value < 0.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_maxScoreGapForParallelEdges = value;
		}
	}

	public double MaxScoreGapForCycle
	{
		get
		{
			return _maxScoreGapForCycle;
		}
		set
		{
			if (value < 0.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_maxScoreGapForCycle = value;
		}
	}

	public double MaxScoreGapForMultiPaths
	{
		get
		{
			return _maxScoreGapForMultiPaths;
		}
		set
		{
			if (value < 0.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_maxScoreGapForMultiPaths = value;
		}
	}

	public ConflictPruner(RelationshipDetectionFlavor detectionFlavor)
	{
		_graph = new Graph<TableHelperObject, IGraphEdge>();
		_ancDescMap = new AncestorDescendentMap<TableHelperObject>();
		_existingEdges = new List<IGraphEdge>();
		switch (detectionFlavor)
		{
		case RelationshipDetectionFlavor.SinglePath:
			PruneCycle = ConflictCasePruningAction.PruneWhenScoreIsMuchLower;
			PruneParallelEdge = ConflictCasePruningAction.PruneWhenScoreIsMuchLower;
			PruneMultiPath = ConflictCasePruningAction.DoNotPrune;
			PruneDuplicateForeignKey = ConflictCasePruningAction.PruneAlways;
			break;
		case RelationshipDetectionFlavor.MultiPath:
			PruneCycle = ConflictCasePruningAction.DoNotPrune;
			PruneParallelEdge = ConflictCasePruningAction.DoNotPrune;
			PruneMultiPath = ConflictCasePruningAction.DoNotPrune;
			PruneDuplicateForeignKey = ConflictCasePruningAction.DoNotPrune;
			break;
		}
		_maxScoreGapForParallelEdges = 0.1;
		_maxScoreGapForMultiPaths = 0.2;
		_maxScoreGapForCycle = 0.2;
		SkipCandidatesWithDataContainmentSufficientTrue = true;
	}

	public void AddExistingGraphEdge(IGraphEdge edge)
	{
		if (edge == null)
		{
			throw new ArgumentNullException("edge");
		}
		_existingEdges.Add(edge);
		_graph.AddEdgeSafe(edge.FromTable, edge.ToTable, edge);
		_ancDescMap.AddParentChild(edge.FromTable, edge.ToTable);
	}

	public bool ShouldPrune(IGraphEdge edge)
	{
		if (edge == null)
		{
			throw new ArgumentNullException("edge");
		}
		IGraphEdge[] conflicts;
		return ShouldPrunePrivate(edge, collectConflicts: false, out conflicts);
	}

	public bool ShouldPrune(IGraphEdge edge, out IGraphEdge[] conflicts)
	{
		return ShouldPrunePrivate(edge, collectConflicts: true, out conflicts);
	}

	private bool ShouldPrunePrivate(IGraphEdge edge, bool collectConflicts, out IGraphEdge[] conflicts)
	{
		if (edge == null)
		{
			throw new ArgumentNullException("edge");
		}
		conflicts = null;
		if (_existingEdges.Count == 0)
		{
			return false;
		}
		ColumnHelperObject fromColumn = edge.FromColumn;
		TableHelperObject table = fromColumn.Table;
		ColumnHelperObject toColumn = edge.ToColumn;
		TableHelperObject table2 = toColumn.Table;
		if (SkipCandidatesWithDataContainmentSufficientTrue && edge.IsDataContainmentSufficient)
		{
			return false;
		}
		for (int i = 0; i < _existingEdges.Count; i++)
		{
			IGraphEdge graphEdge = _existingEdges[i];
			if (graphEdge.FromColumn == fromColumn && PruneDuplicateForeignKey != ConflictCasePruningAction.DoNotPrune)
			{
				if (collectConflicts)
				{
					conflicts = new IGraphEdge[1] { graphEdge };
				}
				_sameFromColumnCount++;
				return true;
			}
			if (table == graphEdge.FromTable && table2 == graphEdge.ToTable && (PruneParallelEdge == ConflictCasePruningAction.PruneAlways || (PruneParallelEdge == ConflictCasePruningAction.PruneWhenScoreIsMuchLower && edge.LocalScore + _maxScoreGapForParallelEdges < graphEdge.LocalScore)))
			{
				if (collectConflicts)
				{
					conflicts = new IGraphEdge[1] { graphEdge };
				}
				_parallelEdgeCount++;
				return true;
			}
		}
		if (PruneCycle != ConflictCasePruningAction.DoNotPrune && _ancDescMap.IsAncestorDescendent(table2, table))
		{
			if (PruneCycle == ConflictCasePruningAction.PruneAlways)
			{
				if (collectConflicts)
				{
					conflicts = _graph.FindPath(table2, table);
				}
				_cycleCount++;
				return true;
			}
			IGraphEdge[] array = _graph.FindPath(table2, table);
			if (!IsAllLinksScoresWithinGap(edge.LocalScore, array, MaxScoreGapForCycle))
			{
				if (collectConflicts)
				{
					conflicts = array;
				}
				_cycleCount++;
				return true;
			}
		}
		if (PruneMultiPath != ConflictCasePruningAction.DoNotPrune)
		{
			TableHelperObject commonAncestor = null;
			TableHelperObject commonDescendent = null;
			if (_ancDescMap.FindCommonAncestorDescendent(table, table2, out commonAncestor, out commonDescendent))
			{
				bool flag = false;
				IGraphEdge[] array2 = null;
				if (PruneMultiPath == ConflictCasePruningAction.PruneAlways)
				{
					flag = true;
					if (collectConflicts)
					{
						array2 = _graph.FindPath(commonAncestor, commonDescendent);
					}
				}
				else
				{
					array2 = _graph.FindPath(commonAncestor, commonDescendent);
					if (!IsAllLinksScoresWithinGap(edge.LocalScore, array2, MaxScoreGapForMultiPaths))
					{
						flag = true;
					}
				}
				if (flag)
				{
					if (collectConflicts)
					{
						List<IGraphEdge> list = new List<IGraphEdge>();
						for (int j = 0; j < array2.Length; j++)
						{
							list.Add(array2[j]);
						}
						if (commonAncestor != table)
						{
							array2 = _graph.FindPath(commonAncestor, table);
							for (int k = 0; k < array2.Length; k++)
							{
								list.Add(array2[k]);
							}
						}
						if (table2 != commonDescendent)
						{
							array2 = _graph.FindPath(table2, commonDescendent);
							for (int l = 0; l < array2.Length; l++)
							{
								list.Add(array2[l]);
							}
						}
						conflicts = list.ToArray();
					}
					_multiPathCount++;
					return true;
				}
			}
		}
		return false;
	}

	private bool IsAllLinksScoresWithinGap(double candidateScore, IGraphEdge[] path, double maxGap)
	{
		bool result = true;
		for (int i = 0; i < path.Length; i++)
		{
			if (candidateScore + maxGap < path[i].LocalScore)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private static bool IsValid(ConflictCasePruningAction action)
	{
		if (action != ConflictCasePruningAction.DoNotPrune && action != ConflictCasePruningAction.PruneAlways)
		{
			return action == ConflictCasePruningAction.PruneWhenScoreIsMuchLower;
		}
		return true;
	}
}
