using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.Evaluation.Operators.Graphs;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

public class Region<TRegion> where TRegion : Region<TRegion>
{
	private readonly Dictionary<TRegion, IList<OperatorBase>> successors;

	private readonly Dictionary<TRegion, IList<OperatorBase>> predecessors;

	public ReadOnlyDictionary<TRegion, IList<OperatorBase>> Successors { get; private set; }

	public ReadOnlyDictionary<TRegion, IList<OperatorBase>> Predecessors { get; private set; }

	internal IEnumerable<OperatorBase> GraphOperators { get; set; }

	public Region()
	{
		successors = new Dictionary<TRegion, IList<OperatorBase>>();
		Successors = new ReadOnlyDictionary<TRegion, IList<OperatorBase>>((IDictionary<TRegion, IList<OperatorBase>>)successors);
		predecessors = new Dictionary<TRegion, IList<OperatorBase>>();
		Predecessors = new ReadOnlyDictionary<TRegion, IList<OperatorBase>>((IDictionary<TRegion, IList<OperatorBase>>)predecessors);
	}

	public void AddSuccessor(OperatorBase commonOperator, TRegion successor)
	{
		if (Successors.ContainsKey(successor))
		{
			IList<OperatorBase> list = Successors[successor];
			if (!list.Contains(commonOperator))
			{
				list.Add(commonOperator);
			}
		}
		else
		{
			successors.Add(successor, new List<OperatorBase> { commonOperator });
		}
		successor.AddPredecessor(commonOperator, (TRegion)this);
	}

	public void RemoveSuccessor(TRegion successor)
	{
		successors.Remove(successor);
		successor.RemovePredecessor((TRegion)this);
	}

	private void AddPredecessor(OperatorBase commonOperator, TRegion region)
	{
		if (Predecessors.ContainsKey(region))
		{
			IList<OperatorBase> list = Predecessors[region];
			if (!list.Contains(commonOperator))
			{
				list.Add(commonOperator);
			}
		}
		else
		{
			predecessors.Add(region, new List<OperatorBase> { commonOperator });
		}
	}

	private void RemovePredecessor(TRegion predecessor)
	{
		predecessors.Remove(predecessor);
	}

	public void MergeIn(TRegion otherRegion)
	{
		RemoveSuccessor(otherRegion);
		otherRegion.RemoveSuccessor((TRegion)this);
		MergeInButKeepSelfBoundaries(otherRegion);
	}

	internal void MergeInButKeepSelfBoundaries(TRegion otherRegion)
	{
		foreach (KeyValuePair<TRegion, IList<OperatorBase>> item in ((IEnumerable<KeyValuePair<TRegion, IList<OperatorBase>>>)otherRegion.Successors).ToList())
		{
			TRegion key = item.Key;
			otherRegion.RemoveSuccessor(key);
			foreach (OperatorBase item2 in item.Value)
			{
				AddSuccessor(item2, item.Key);
			}
		}
		foreach (KeyValuePair<TRegion, IList<OperatorBase>> item3 in ((IEnumerable<KeyValuePair<TRegion, IList<OperatorBase>>>)otherRegion.Predecessors).ToList())
		{
			TRegion key2 = item3.Key;
			key2.RemoveSuccessor(otherRegion);
			foreach (OperatorBase item4 in item3.Value)
			{
				TRegion key3 = item3.Key;
				key3.AddSuccessor(item4, (TRegion)this);
			}
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("(");
		stringBuilder.Append("Input boundary: ");
		stringBuilder.Append(ToStringUtils.ConcatenateToString<string>(from o in Predecessors.Values.SelectMany((IList<OperatorBase> l) => l)
			select o.Label ?? o.ToString()));
		stringBuilder.Append(", ");
		stringBuilder.Append("Output boundary: ");
		stringBuilder.Append(ToStringUtils.ConcatenateToString<string>(from o in Successors.Values.SelectMany((IList<OperatorBase> l) => l)
			select o.Label ?? o.ToString()));
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public Pair<OperatorFlow, IDictionary<OperatorBase, OperatorBase>> AsGraph()
	{
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<OperatorBase, OperatorBase> boundaryMap = new Dictionary<OperatorBase, OperatorBase>();
		List<OperatorBase> list = Predecessors.Values.SelectMany((IList<OperatorBase> l) => l).ToList();
		List<OperatorBase> list2 = Successors.Values.SelectMany((IList<OperatorBase> l) => l).ToList();
		HashSet<OperatorBase> boundariesLookup = new HashSet<OperatorBase>(list);
		CollectionUtils.AddAll<OperatorBase, OperatorBase>((ICollection<OperatorBase>)boundariesLookup, (IEnumerable<OperatorBase>)list2);
		IEnumerable<OperatorBase> enumerable = list2.SelectMany((OperatorBase up) => up.Inputs.Select((Edge inp) => inp.Source));
		if (list.Count > 0)
		{
			enumerable = enumerable.Concat(list.SelectMany((OperatorBase lo) => lo.Outputs.Select((Edge ou) => ou.Target)));
		}
		HashSet<OperatorBase> regionOperators = new HashSet<OperatorBase>();
		ICollection<OperatorBase> collection = regionOperators;
		GraphAlgorithms.FindAll(enumerable, collection.Add, (OperatorBase op) => !regionOperators.Contains(op), boundariesLookup.Contains, OperatorGraphSuccessorFunction);
		CollectionUtils.AddAll<OperatorBase, OperatorBase>((ICollection<OperatorBase>)regionOperators, (IEnumerable<OperatorBase>)list);
		CollectionUtils.AddAll<OperatorBase, OperatorBase>((ICollection<OperatorBase>)regionOperators, (IEnumerable<OperatorBase>)list2);
		OperatorFlow operatorFlow = ((regionOperators.Count <= 0) ? new OperatorFlow() : OperatorGraph.DuplicateSpanningGraph(regionOperators, delegate(OperatorBase orig, OperatorBase copy)
		{
			if (boundariesLookup.Contains(orig))
			{
				boundaryMap.Add(orig, copy);
			}
		}));
		return new Pair<OperatorFlow, IDictionary<OperatorBase, OperatorBase>>(operatorFlow, boundaryMap);
	}

	public HashSet<OperatorBase> GetOperators()
	{
		List<OperatorBase> list = Predecessors.Values.SelectMany((IList<OperatorBase> l) => l).ToList();
		List<OperatorBase> list2 = Successors.Values.SelectMany((IList<OperatorBase> l) => l).ToList();
		HashSet<OperatorBase> hashSet = new HashSet<OperatorBase>(list);
		CollectionUtils.AddAll<OperatorBase, OperatorBase>((ICollection<OperatorBase>)hashSet, (IEnumerable<OperatorBase>)list2);
		IEnumerable<OperatorBase> enumerable = list2.SelectMany((OperatorBase up) => up.Inputs.Select((Edge inp) => inp.Source));
		if (list.Count > 0)
		{
			enumerable = enumerable.Concat(list.SelectMany((OperatorBase lo) => lo.Outputs.Select((Edge ou) => ou.Target)));
		}
		HashSet<OperatorBase> regionOperators = new HashSet<OperatorBase>();
		if (GraphOperators != null)
		{
			CollectionUtils.AddAll<OperatorBase, OperatorBase>((ICollection<OperatorBase>)regionOperators, GraphOperators);
		}
		else
		{
			ICollection<OperatorBase> collection = regionOperators;
			GraphAlgorithms.FindAll(enumerable, collection.Add, (OperatorBase op) => !regionOperators.Contains(op), hashSet.Contains, OperatorGraphSuccessorFunction);
			CollectionUtils.AddAll<OperatorBase, OperatorBase>((ICollection<OperatorBase>)regionOperators, (IEnumerable<OperatorBase>)list);
			CollectionUtils.AddAll<OperatorBase, OperatorBase>((ICollection<OperatorBase>)regionOperators, (IEnumerable<OperatorBase>)list2);
		}
		return regionOperators;
	}

	private static IEnumerable<OperatorBase> OperatorGraphSuccessorFunction(OperatorBase source)
	{
		foreach (Edge edge in source.Inputs)
		{
			yield return edge.Source;
		}
		foreach (Edge edge2 in source.Outputs)
		{
			yield return edge2.Target;
		}
	}
}
