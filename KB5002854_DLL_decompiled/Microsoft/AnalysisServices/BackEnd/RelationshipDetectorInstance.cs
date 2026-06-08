using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class RelationshipDetectorInstance
{
	private CandidateEntry[] _entries;

	private Graph<TableHelperObject, IGraphEdge> _graph;

	private CandidateEntry[] _fixedEntries;

	private RelationshipDetector _detector;

	private IConflictPruner _verifiedPruner;

	private TableHelperObject[] _measureTableHelpers;

	private TableHelperObject[] _dimTableHelpers;

	private RelationshipDetectionArgs _args;

	private IConflictPruner _declaredRelationshipPruner;

	internal RelationshipDetectorInstance(RelationshipDetector detector, DataModelingTable[] measureTables, DataModelingTable[] dimensionTables, RelationshipDetectionArgs args)
	{
		if (detector == null)
		{
			throw new ArgumentNullException("detector");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		_detector = detector;
		_args = args;
		_measureTableHelpers = ToTableHelpers(measureTables);
		_dimTableHelpers = ToTableHelpers(dimensionTables);
		RelationshipCandidate[] candidatesFromDeclaredRelationships = _detector.GetCandidatesFromDeclaredRelationships();
		_fixedEntries = BuildFixedEntries(candidatesFromDeclaredRelationships);
		if (_fixedEntries != null)
		{
			_declaredRelationshipPruner = CreateDeclaredRelationshipPruner();
			for (int i = 0; i < _fixedEntries.Length; i++)
			{
				_declaredRelationshipPruner.AddExistingGraphEdge(_fixedEntries[i]);
			}
		}
		BuildCandidateEntries(args.CandidateLocalScoreThreshold);
		_verifiedPruner = CreateInitialConflictPruner();
		BuildRelationshipGraph();
	}

	private void BuildRelationshipGraph()
	{
		_graph = new Graph<TableHelperObject, IGraphEdge>();
		if (_fixedEntries != null)
		{
			CandidateEntry[] fixedEntries = _fixedEntries;
			foreach (CandidateEntry candidateEntry in fixedEntries)
			{
				_graph.AddEdgeSafe(candidateEntry.FromTable, candidateEntry.ToTable, candidateEntry);
			}
		}
		for (int j = 0; j < _entries.Length; j++)
		{
			CandidateEntry candidateEntry2 = _entries[j];
			if (!IsStatePrunedOrFalse(candidateEntry2.State) && !CheckWithVerifiedPruner(candidateEntry2))
			{
				_graph.AddEdgeSafe(candidateEntry2.FromTable, candidateEntry2.ToTable, candidateEntry2);
				if (_args.CrossFilterDirection == CrossFilterDirection.Both)
				{
					ReversedCandidateEntry reversedCandidateEntry = new ReversedCandidateEntry(candidateEntry2);
					_graph.AddEdgeSafe(reversedCandidateEntry.FromTable, reversedCandidateEntry.ToTable, reversedCandidateEntry);
				}
			}
		}
	}

	private static CandidateEntry[] BuildFixedEntries(RelationshipCandidate[] fixedCandidates)
	{
		CandidateEntry[] array = null;
		if (fixedCandidates != null)
		{
			array = new CandidateEntry[fixedCandidates.Length];
			for (int i = 0; i < fixedCandidates.Length; i++)
			{
				CandidateEntry candidateEntry = new CandidateEntry(fixedCandidates[i]);
				candidateEntry.State = CandidateState.FinalTrue;
				array[i] = candidateEntry;
				candidateEntry.Position = -1;
			}
		}
		return array;
	}

	private void BuildCandidateEntries(double scoreThreshold)
	{
		List<CandidateEntry> list = new List<CandidateEntry>();
		for (int i = 0; i < _detector.CandidateList.Count; i++)
		{
			RelationshipCandidate relationshipCandidate = _detector.CandidateList[i];
			if (!(relationshipCandidate.LocalScore < scoreThreshold) && (_fixedEntries == null || !ContainsCandidate(_fixedEntries, relationshipCandidate.FromColumn, relationshipCandidate.ToColumn)))
			{
				CandidateEntry candidateEntry = new CandidateEntry(relationshipCandidate);
				if (_declaredRelationshipPruner == null || !_declaredRelationshipPruner.ShouldPrune(candidateEntry))
				{
					list.Add(candidateEntry);
					candidateEntry.Position = list.Count - 1;
				}
			}
		}
		_entries = list.ToArray();
	}

	internal IEnumerable<RelationshipCandidate[]> Run()
	{
		int numGraphs = 0;
		if (numGraphs >= _args.MaxGraphs)
		{
			yield break;
		}
		FindCoveringGraph(out var paths, out var score);
		if (paths == null || paths.Count == 0)
		{
			yield break;
		}
		yield return ConvertToRelationshipCandidateArray(paths);
		numGraphs++;
		if (numGraphs >= _args.MaxGraphs)
		{
			yield break;
		}
		double minScore = score - _args.MaxScoreGap;
		foreach (RelationshipPath path in FindNextPath(paths))
		{
			if (path == null || path.Score < minScore)
			{
				break;
			}
			yield return ConvertToRelationshipCandidateArray(new RelationshipPath[1] { path });
			numGraphs++;
			if (numGraphs >= _args.MaxGraphs)
			{
				break;
			}
		}
	}

	private IEnumerable<RelationshipPath> FindNextPath(ICollection<RelationshipPath> bestPaths)
	{
		Dictionary<RelationshipPath, YensAlgorithm> pathMap = new Dictionary<RelationshipPath, YensAlgorithm>(bestPaths.Count);
		foreach (RelationshipPath bestPath in bestPaths)
		{
			pathMap.Add(bestPath, new YensAlgorithm(_graph, bestPath));
		}
		while (true)
		{
			RelationshipPath thePath = null;
			double theScore = 0.0;
			foreach (RelationshipPath key in pathMap.Keys)
			{
				RelationshipPath relationshipPath = pathMap[key].PeekNextPath();
				if (relationshipPath != null && relationshipPath.Score > theScore)
				{
					thePath = key;
					theScore = relationshipPath.Score;
				}
			}
			if (thePath != null)
			{
				RelationshipPath path = pathMap[thePath].GetNextPath();
				if (VerifyAllTrue(ConvertToCandidateEntryArray(new RelationshipPath[1] { path })))
				{
					yield return path;
				}
				continue;
			}
			break;
		}
	}

	private void FindCoveringGraph(out ICollection<RelationshipPath> coveringPaths, out double score)
	{
		coveringPaths = null;
		score = 0.0;
		while (!_args.CancelPending)
		{
			ICollection<RelationshipPath> coveringPaths2 = GetCoveringPaths(_measureTableHelpers, _dimTableHelpers);
			CandidateEntry[] array = ConvertToCandidateEntryArray(coveringPaths2);
			if (array == null || array.Length == 0)
			{
				break;
			}
			bool flag = VerifyAllTrue(array);
			if (_args.CancelPending)
			{
				break;
			}
			if (!flag)
			{
				continue;
			}
			coveringPaths = coveringPaths2;
			{
				foreach (RelationshipPath item in coveringPaths2)
				{
					if (score == 0.0)
					{
						score = item.Score;
					}
					else if (score > item.Score)
					{
						score = item.Score;
					}
				}
				break;
			}
		}
	}

	private bool VerifyCandidate(RelationshipCandidate candidate)
	{
		bool flag = true;
		foreach (ICandidateVerifier verifier in _detector.Controller.GetVerifiers(candidate.FromColumn, candidate.ToColumn))
		{
			flag = verifier.VerifyCandidate(candidate);
			if (!flag)
			{
				break;
			}
		}
		return flag;
	}

	private bool VerifyAllTrue(CandidateEntry[] entriesToVerify)
	{
		foreach (CandidateEntry candidateEntry in entriesToVerify)
		{
			RelationshipCandidate candidate = candidateEntry.Candidate;
			if (candidate.FromColumn.DataTypeClass == DataTypeClass.String && !candidate.IsDeclared && candidateEntry.State == CandidateState.ToBeVerified)
			{
				if (_args.CancelPending)
				{
					return false;
				}
				if (!VerifyCandidate(candidate))
				{
					candidateEntry.State = CandidateState.VerifiedFalse;
					return false;
				}
				candidateEntry.State = CandidateState.VerifiedTrue;
			}
		}
		Array.Sort(entriesToVerify, SortCandidateEntryByPosition);
		IConflictPruner prefixPruner = CreateInitialConflictPruner();
		bool result = true;
		int prefixEnd = 0;
		for (int j = 0; j < entriesToVerify.Length; j++)
		{
			if (_args.CancelPending)
			{
				return false;
			}
			CandidateEntry candidateEntry2 = entriesToVerify[j];
			if (!IsStateTrueOrUnknown(candidateEntry2.State))
			{
				result = false;
				break;
			}
			RelationshipCandidate candidate2 = candidateEntry2.Candidate;
			if (candidate2.IsDeclared || candidateEntry2.State == CandidateState.FinalTrue)
			{
				continue;
			}
			ExpandPrefixPrunerToEntryPosition(candidateEntry2, ref prefixPruner, ref prefixEnd);
			bool flag = ShouldBePrunedByPrefix(candidateEntry2, ref prefixPruner);
			if (_args.CancelPending)
			{
				return false;
			}
			if (flag)
			{
				candidateEntry2.State = CandidateState.Pruned;
				result = false;
				break;
			}
			if (candidateEntry2.State == CandidateState.ToBeVerified)
			{
				if (!VerifyCandidate(candidate2))
				{
					candidateEntry2.State = CandidateState.VerifiedFalse;
					result = false;
					break;
				}
				candidateEntry2.State = CandidateState.FinalTrue;
			}
			else if (candidateEntry2.State == CandidateState.VerifiedTrue)
			{
				candidateEntry2.State = CandidateState.FinalTrue;
			}
			if (candidateEntry2.State == CandidateState.FinalTrue)
			{
				_verifiedPruner.AddExistingGraphEdge(candidateEntry2);
			}
		}
		return result;
	}

	private void ExpandPrefixPrunerToEntryPosition(CandidateEntry entry, ref IConflictPruner prefixPruner, ref int prefixEnd)
	{
		int position = entry.Position;
		for (int i = prefixEnd; i < position; i++)
		{
			CandidateEntry candidateEntry = _entries[i];
			if (IsStateTrueOrUnknown(candidateEntry.State))
			{
				prefixPruner.AddExistingGraphEdge(candidateEntry);
			}
		}
		prefixEnd = position;
	}

	private IConflictPruner CreateConflictPruner()
	{
		return new ConflictPruner(_args.RelationshipDetectionFlavor);
	}

	private IConflictPruner CreateDeclaredRelationshipPruner()
	{
		return new DeclaredRelationshipPruner(_args.RelationshipDetectionFlavor);
	}

	private IConflictPruner CreateInitialConflictPruner()
	{
		IConflictPruner conflictPruner = CreateConflictPruner();
		if (_fixedEntries != null)
		{
			for (int i = 0; i < _fixedEntries.Length; i++)
			{
				CandidateEntry edge = _fixedEntries[i];
				conflictPruner.AddExistingGraphEdge(edge);
			}
		}
		return conflictPruner;
	}

	private AncestorDescendentMap<TableHelperObject> CreateInitialAncestorDescendentMap()
	{
		AncestorDescendentMap<TableHelperObject> ancestorDescendentMap = new AncestorDescendentMap<TableHelperObject>();
		if (_fixedEntries != null)
		{
			for (int i = 0; i < _fixedEntries.Length; i++)
			{
				AddFromToAsParentChild(ancestorDescendentMap, _fixedEntries[i].Candidate);
			}
		}
		return ancestorDescendentMap;
	}

	private static bool CheckRelationshipPathsConnectingTargets(ICollection<RelationshipPath> paths, ICollection<TableHelperObject> targets)
	{
		HashSet<TableHelperObject> hashSet = new HashSet<TableHelperObject>();
		foreach (RelationshipPath path in paths)
		{
			if (!hashSet.Contains(path.ToTable))
			{
				hashSet.Add(path.ToTable);
			}
		}
		foreach (TableHelperObject target in targets)
		{
			if (!hashSet.Contains(target))
			{
				return false;
			}
		}
		return true;
	}

	private ICollection<RelationshipPath> GetCoveringPaths(TableHelperObject[] measureTableHelpers, TableHelperObject[] dimTableHelpers)
	{
		Dijkstra dijkstra = new Dijkstra(_graph);
		dijkstra.AdjacencyGraph = new SinglePathAdjacencyGraph(_graph, dijkstra);
		List<RelationshipPath> list = new List<RelationshipPath>();
		foreach (TableHelperObject source in measureTableHelpers)
		{
			if (_args.CancelPending)
			{
				return null;
			}
			ICollection<RelationshipPath> collection = dijkstra.FindBestPaths(source, dimTableHelpers);
			if (collection != null && collection.Count > 0)
			{
				list.AddRange(collection);
			}
		}
		if (CheckRelationshipPathsConnectingTargets(list, dimTableHelpers))
		{
			return list;
		}
		return null;
	}

	private static RelationshipCandidate[] ConvertToRelationshipCandidateArray(ICollection<RelationshipPath> paths)
	{
		if (paths == null)
		{
			return null;
		}
		HashSet<CandidateEntry> hashSet = new HashSet<CandidateEntry>();
		foreach (RelationshipPath path in paths)
		{
			CandidateEntry[] array = ConvertToCandidateEntryArray(path.Edges);
			foreach (CandidateEntry item in array)
			{
				hashSet.Add(item);
			}
		}
		RelationshipCandidate[] array2 = new RelationshipCandidate[hashSet.Count];
		int num = 0;
		foreach (CandidateEntry item2 in hashSet)
		{
			array2[num++] = item2.Candidate;
		}
		return array2;
	}

	private static CandidateEntry[] ConvertToCandidateEntryArray(ICollection<RelationshipPath> paths)
	{
		if (paths == null)
		{
			return null;
		}
		HashSet<CandidateEntry> hashSet = new HashSet<CandidateEntry>();
		foreach (RelationshipPath path in paths)
		{
			CandidateEntry[] array = ConvertToCandidateEntryArray(path.Edges);
			foreach (CandidateEntry item in array)
			{
				hashSet.Add(item);
			}
		}
		CandidateEntry[] array2 = new CandidateEntry[hashSet.Count];
		int num = 0;
		foreach (CandidateEntry item2 in hashSet)
		{
			array2[num++] = item2;
		}
		return array2;
	}

	private static CandidateEntry[] ConvertToCandidateEntryArray(ICollection<IGraphEdge> edges)
	{
		CandidateEntry[] array = new CandidateEntry[edges.Count];
		int num = 0;
		foreach (IGraphEdge edge in edges)
		{
			CandidateEntry candidateEntry = edge as CandidateEntry;
			if (candidateEntry == null)
			{
				ReversedCandidateEntry reversedCandidateEntry = edge as ReversedCandidateEntry;
				candidateEntry = reversedCandidateEntry.Entry;
			}
			array[num++] = candidateEntry;
		}
		return array;
	}

	private bool CheckWithVerifiedPruner(CandidateEntry entry)
	{
		if (entry.State == CandidateState.VerifiedTrue || entry.State == CandidateState.ToBeVerified)
		{
			_detector.DetectionStat.TotalConflictPruneCalls++;
			if (_verifiedPruner.ShouldPrune(entry))
			{
				entry.State = CandidateState.Pruned;
				_detector.DetectionStat.TotalConflictPrunedColumnPairs++;
				return true;
			}
		}
		return false;
	}

	private bool ShouldBePrunedByPrefix(CandidateEntry entry, ref IConflictPruner prefixPruner)
	{
		bool result = false;
		_ = entry.Candidate;
		while (true)
		{
			_detector.DetectionStat.TotalConflictPruneCalls++;
			if (!prefixPruner.ShouldPrune(entry, out var conflicts))
			{
				break;
			}
			List<IGraphEdge> list = new List<IGraphEdge>();
			foreach (IGraphEdge graphEdge in conflicts)
			{
				if (!graphEdge.IsDeclared)
				{
					list.Add(graphEdge);
				}
			}
			if (list.Count == 0)
			{
				result = true;
				break;
			}
			bool flag = VerifyAllTrue(ConvertToCandidateEntryArray(list));
			if (_args.CancelPending)
			{
				return false;
			}
			if (flag)
			{
				result = true;
				break;
			}
			prefixPruner = CreateInitialConflictPruner();
			int prefixEnd = 0;
			ExpandPrefixPrunerToEntryPosition(entry, ref prefixPruner, ref prefixEnd);
		}
		return result;
	}

	private TableHelperObject[] ToTableHelpers(DataModelingTable[] modelingTables)
	{
		if (modelingTables == null || modelingTables.Length == 0)
		{
			throw new ArgumentNullException("modelingTables");
		}
		TableHelperObject[] array = new TableHelperObject[modelingTables.Length];
		for (int i = 0; i < modelingTables.Length; i++)
		{
			DataModelingTable dataModelingTable = modelingTables[i];
			if (dataModelingTable == null)
			{
				throw new ArgumentOutOfRangeException("modelingTables");
			}
			if (!_detector.TableHelperLookup.ContainsKey(dataModelingTable))
			{
				throw new ArgumentOutOfRangeException("modelingTables");
			}
			array[i] = _detector.TableHelperLookup[dataModelingTable];
		}
		return array;
	}

	private static bool DoesCandidateConnectMeasureAndDimension(RelationshipCandidate candidate, TableHelperObject[] measureTableHelpers, TableHelperObject[] dimTableHelpers, AncestorDescendentMap<TableHelperObject> ancDescMap)
	{
		TableHelperObject table = candidate.FromColumn.Table;
		TableHelperObject table2 = candidate.ToColumn.Table;
		bool flag = Array.IndexOf(measureTableHelpers, table) >= 0;
		if (!flag)
		{
			HashSet<TableHelperObject> hashSet = ancDescMap.AncestorsOf(table);
			if (hashSet != null && hashSet.Overlaps(measureTableHelpers))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return false;
		}
		bool flag2 = Array.IndexOf(dimTableHelpers, table2) >= 0;
		if (!flag2)
		{
			HashSet<TableHelperObject> hashSet2 = ancDescMap.DescendentsOf(table2);
			if (hashSet2 != null && hashSet2.Overlaps(dimTableHelpers))
			{
				flag2 = true;
			}
		}
		if (!flag2)
		{
			return false;
		}
		return true;
	}

	private static bool ContainsCandidate(CandidateEntry[] entries, ColumnHelperObject fromColumn, ColumnHelperObject toColumn)
	{
		if (entries != null && entries.Length > 0)
		{
			for (int i = 0; i < entries.Length; i++)
			{
				RelationshipCandidate candidate = entries[i].Candidate;
				if (candidate != null && candidate.FromColumn == fromColumn && candidate.ToColumn == toColumn)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool CheckConnected(TableHelperObject[] measureTableHelpers, TableHelperObject[] dimTableHelpers, AncestorDescendentMap<TableHelperObject> ancDescMap)
	{
		bool result = true;
		foreach (TableHelperObject tableHelperObject in measureTableHelpers)
		{
			HashSet<TableHelperObject> hashSet = ancDescMap.DescendentsOf(tableHelperObject);
			foreach (TableHelperObject tableHelperObject2 in dimTableHelpers)
			{
				if (tableHelperObject != tableHelperObject2 && (hashSet == null || !hashSet.Contains(tableHelperObject2)))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	private static void AddFromToAsParentChild(AncestorDescendentMap<TableHelperObject> ancDescMap, RelationshipCandidate candidate)
	{
		ancDescMap.AddParentChild(candidate.FromColumn.Table, candidate.ToColumn.Table);
	}

	private static int SortCandidateEntryByPosition(CandidateEntry x, CandidateEntry y)
	{
		return x.Position - y.Position;
	}

	private static bool IsStatePrunedOrFalse(CandidateState state)
	{
		if (state != CandidateState.Pruned)
		{
			return state == CandidateState.VerifiedFalse;
		}
		return true;
	}

	private static bool IsStateTrueOrUnknown(CandidateState state)
	{
		if (state != CandidateState.ToBeVerified && state != CandidateState.FinalTrue)
		{
			return state == CandidateState.VerifiedTrue;
		}
		return true;
	}
}
