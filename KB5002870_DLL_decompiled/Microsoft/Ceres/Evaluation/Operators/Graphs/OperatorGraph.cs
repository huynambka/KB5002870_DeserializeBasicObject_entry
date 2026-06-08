using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs;

[Serializable]
public abstract class OperatorGraph
{
	[NonSerialized]
	private ValidationData validationData = new ValidationData();

	private readonly HashSet<OperatorBase> theOperators = new HashSet<OperatorBase>();

	private readonly HashSet<OperatorBase> theRoots = new HashSet<OperatorBase>();

	private readonly HashSet<OperatorBase> theLeafs = new HashSet<OperatorBase>();

	private readonly Dictionary<string, object> properties = new Dictionary<string, object>();

	internal ValidationData ValidationData
	{
		get
		{
			if (validationData == null)
			{
				validationData = new ValidationData();
			}
			return validationData;
		}
	}

	public IEnumerable<OperatorBase> Roots
	{
		get
		{
			foreach (OperatorBase theRoot in theRoots)
			{
				yield return theRoot;
			}
		}
	}

	public IEnumerable<OperatorBase> Leafs
	{
		get
		{
			foreach (OperatorBase theLeaf in theLeafs)
			{
				yield return theLeaf;
			}
		}
	}

	public IEnumerable<OperatorBase> Operators
	{
		get
		{
			foreach (OperatorBase theOperator in theOperators)
			{
				yield return theOperator;
			}
		}
	}

	public int RootsCount => theRoots.Count;

	public int LeafCount => theLeafs.Count;

	public int OperatorCount => theOperators.Count;

	public string Name { get; set; }

	public Dictionary<string, object> Properties => new Dictionary<string, object>(properties);

	internal OperatorGraph()
	{
	}

	internal OperatorGraph(OperatorBase root)
		: this()
	{
		InternalAddOperator(root);
	}

	internal void CheckRoots()
	{
		foreach (OperatorBase @operator in Operators)
		{
			AddToRootsIfNecessary(@operator);
			RemoveFromRootsIfNecessary(@operator);
		}
	}

	internal void CheckLeafs()
	{
		foreach (OperatorBase @operator in Operators)
		{
			AddToLeafsIfNecessary(@operator);
			RemoveFromLeafsIfNecessary(@operator);
		}
	}

	private void AddToRootsIfNecessary(OperatorBase op)
	{
		if (op.OutputCount == 0)
		{
			theRoots.Add(op);
		}
	}

	private void RemoveFromRootsIfNecessary(OperatorBase op)
	{
		if (op.OutputCount > 0)
		{
			theRoots.Remove(op);
		}
	}

	private void AddToLeafsIfNecessary(OperatorBase op)
	{
		if (op.InputCount == 0)
		{
			theLeafs.Add(op);
		}
	}

	private void RemoveFromLeafsIfNecessary(OperatorBase op)
	{
		if (op.InputCount > 0)
		{
			theLeafs.Remove(op);
		}
	}

	private void Clear()
	{
		theLeafs.Clear();
		theRoots.Clear();
		validationData = new ValidationData();
		foreach (OperatorBase theOperator in theOperators)
		{
			theOperator.Owner = null;
		}
		theOperators.Clear();
	}

	private void BrandOperator(OperatorBase op)
	{
		if (op.Owner == this)
		{
			return;
		}
		if (op.Owner != null)
		{
			throw new OperatorGraphException($"The operator {op} is already present in the operator graph {op.Owner}. Each operator can be present in at most one operator graph.");
		}
		if (op.Label != null)
		{
			OperatorBase operatorBase = GetOperator(op.Label, op.LabelNamespace);
			if (operatorBase != null)
			{
				throw new OperatorGraphException($"Operator with label \"{op.Label}\" and namespace \"{op.LabelNamespace}\" was added to the operator graph \"{Name}\", but there is already an operator with that label and namespace in the graph. Labels must be unique within a namespace.");
			}
		}
		op.Owner = this;
		theOperators.Add(op);
	}

	private void RecursivelyDeleteSubgraph(OperatorBase subgraphRoot)
	{
		ReadOnlyCollection<Edge> inputsCopy = subgraphRoot.InputsCopy;
		foreach (Edge item in inputsCopy)
		{
			RecursivelyDeleteSubgraph(item.Source);
		}
		InternalRemoveOperator(subgraphRoot);
	}

	protected static void CheckNotNull(object op)
	{
		if (op == null)
		{
			throw new OperatorGraphException("An operator or other object which was null was used in some method. This is not accepted.");
		}
	}

	protected void CheckIsInGraph(OperatorBase op)
	{
		if (op.Owner != this)
		{
			throw new OperatorGraphException(string.Concat("The operator ", op, " was not present in the operator graph ", this, " as expected"));
		}
	}

	protected void CheckIsInGraph(Edge edge)
	{
		CheckIsInGraph(edge.Source);
		if (!edge.Source.Outputs.Contains(edge))
		{
			throw new OperatorGraphException(string.Concat("The edge ", edge, " was not present in the operator graph ", this, " as expected"));
		}
	}

	protected void CheckNotInDifferentGraph(OperatorBase op)
	{
		if (op.Owner != this && op.Owner != null)
		{
			throw new OperatorGraphException(string.Concat("The operator ", op, " was present in the operator graph ", op.Owner, ", but was added to the graph ", this));
		}
	}

	protected void CheckHasNoOwner(OperatorBase op)
	{
		if (op.Owner != null)
		{
			throw new OperatorGraphException(string.Concat("The operator ", op, " was present in the operator graph ", this, ". But was expected not to have any owner."));
		}
	}

	protected void InternalAddOperator(OperatorBase op)
	{
		BrandOperator(op);
		AddToLeafsIfNecessary(op);
		AddToRootsIfNecessary(op);
	}

	protected void InternalRemoveOperator(OperatorBase op)
	{
		InternalRemoveAllOutputs(op);
		InternalRemoveAllInputs(op);
		theLeafs.Remove(op);
		theRoots.Remove(op);
		theOperators.Remove(op);
		op.Owner = null;
	}

	protected internal Edge InternalAddEdge(OperatorBase source, OperatorBase target)
	{
		if (source.Outputs.Any((Edge e) => e.Target == target))
		{
			throw new OperatorGraphException(string.Concat("Tried to add a new edge between the operators ", source, " and ", target, " which already has an edge between them. There can only be a single edge between two operators."));
		}
		if (source.Owner != this)
		{
			BrandOperator(source);
			AddToLeafsIfNecessary(source);
		}
		if (target.Owner != this)
		{
			BrandOperator(target);
			AddToRootsIfNecessary(target);
		}
		Edge edge = new Edge(source, target);
		source.AddOutput(edge);
		target.AddInput(edge);
		RemoveFromRootsIfNecessary(source);
		RemoveFromLeafsIfNecessary(target);
		return edge;
	}

	protected void InternalRemoveEdge(Edge edge)
	{
		edge.Source.RemoveOutput(edge);
		edge.Target.RemoveInput(edge);
		AddToLeafsIfNecessary(edge.Target);
		AddToRootsIfNecessary(edge.Source);
	}

	protected void InternalRemoveAllOutputs(OperatorBase op)
	{
		foreach (Edge output in op.Outputs)
		{
			output.Target.RemoveInput(output);
			AddToLeafsIfNecessary(output.Target);
		}
		op.RemoveAllOutputs();
		AddToRootsIfNecessary(op);
	}

	protected void InternalRemoveAllInputs(OperatorBase op)
	{
		foreach (Edge input in op.Inputs)
		{
			input.Source.RemoveOutput(input);
			AddToRootsIfNecessary(input.Source);
		}
		op.RemoveAllInputs();
		AddToLeafsIfNecessary(op);
	}

	protected void InternalTransferInputs(OperatorBase from, OperatorBase to)
	{
		ReadOnlyCollection<Edge> inputsCopy = from.InputsCopy;
		foreach (Edge item in inputsCopy)
		{
			Edge edge = new Edge(item.Source, to);
			item.Source.ReplaceOutput(item, edge);
			to.AddInput(edge);
		}
		RemoveFromLeafsIfNecessary(to);
		InternalRemoveAllInputs(from);
	}

	protected void InternalTransferOutputs(OperatorBase from, OperatorBase to)
	{
		ReadOnlyCollection<Edge> outputsCopy = from.OutputsCopy;
		foreach (Edge item in outputsCopy)
		{
			Edge edge = new Edge(to, item.Target);
			item.Target.ReplaceInput(item, edge);
			to.AddOutput(edge);
		}
		RemoveFromRootsIfNecessary(to);
		InternalRemoveAllOutputs(from);
	}

	protected internal void InternalAddSubgraph(OperatorGraph graph)
	{
		CollectionUtils.AddAll<OperatorBase, OperatorBase>((ICollection<OperatorBase>)theLeafs, graph.Leafs);
		CollectionUtils.AddAll<OperatorBase, OperatorBase>((ICollection<OperatorBase>)theRoots, graph.Roots);
		List<OperatorBase> list = graph.theOperators.ToList();
		graph.Clear();
		foreach (OperatorBase item in list)
		{
			BrandOperator(item);
		}
	}

	protected OperatorBase InternalGetSingleRoot()
	{
		if (theRoots.Count != 1)
		{
			throw new OperatorGraphException("An invariant was broken for the graph " + Name + ". The graph should have exactly one root, but had " + theRoots.Count);
		}
		return theRoots.Single();
	}

	protected OperatorBase InternalGetSingleLeaf()
	{
		if (theLeafs.Count != 1)
		{
			throw new OperatorGraphException(string.Concat("An invariant was broken for the graph ", this, ". The graph should have exactly one leaf, but had ", theLeafs.Count));
		}
		return theLeafs.Single();
	}

	protected static void RecursivelyCopySubgraph(OperatorBase source, OperatorGraph targetGraph, OperatorBase target)
	{
		foreach (Edge input in source.Inputs)
		{
			OperatorBase operatorBase = input.Source.Duplicate();
			targetGraph.InternalAddEdge(operatorBase, target);
			RecursivelyCopySubgraph(input.Source, targetGraph, operatorBase);
		}
	}

	public bool Contains(OperatorBase op)
	{
		return op.Owner == this;
	}

	public OperatorBase GetOperator(string label, string labelNamespace)
	{
		string fullLabel = (string.IsNullOrEmpty(labelNamespace) ? label : (labelNamespace + "/" + label));
		IEnumerable<OperatorBase> source = theOperators.Where((OperatorBase op) => op.FullLabel != null && op.FullLabel.Equals(fullLabel));
		if (source.Count() == 1)
		{
			return source.First();
		}
		if (source.Count() == 0)
		{
			return null;
		}
		throw new OperatorGraphException($"Cannot locate operator with label {label} and namespace {labelNamespace} in the graph. The graph contains multiple operators with the same label and namespace.");
	}

	public OperatorBase GetOperator(string label)
	{
		IEnumerable<OperatorBase> source = theOperators.Where((OperatorBase op) => op.Label != null && op.Label.Equals(label));
		if (source.Count() == 1)
		{
			return source.First();
		}
		if (source.Count() == 0)
		{
			source = theOperators.Where((OperatorBase op) => op.FullLabel != null && op.FullLabel.Equals(label));
			if (source.Count() == 1)
			{
				return source.First();
			}
			if (source.Count() == 0)
			{
				return null;
			}
		}
		throw new OperatorGraphException($"Cannot locate operator with label {label} in the graph. The graph contains multiple operators with the same label.");
	}

	public object GetProperty(string key)
	{
		properties.TryGetValue(key, out var value);
		return value;
	}

	public void SetProperty(string key, object value)
	{
		properties[key] = value;
	}

	public void RemoveProperty(string key)
	{
		properties.Remove(key);
	}

	public void CopyProperties(OperatorGraph target)
	{
		foreach (KeyValuePair<string, object> property in properties)
		{
			target.SetProperty(property.Key, property.Value);
		}
	}

	public void InsertBefore(OperatorBase successor, OperatorBase uniquePredecessor)
	{
		CheckNotNull(successor);
		CheckNotNull(uniquePredecessor);
		CheckIsInGraph(successor);
		CheckHasNoOwner(uniquePredecessor);
		InternalTransferInputs(successor, uniquePredecessor);
		InternalAddEdge(uniquePredecessor, successor);
	}

	public void InsertBefore(OperatorBase successor, OperatorChain chain)
	{
		CheckNotNull(successor);
		CheckNotNull(chain);
		CheckIsInGraph(successor);
		OperatorBase singleRoot = chain.SingleRoot;
		OperatorBase singleLeaf = chain.SingleLeaf;
		InternalAddSubgraph(chain);
		InternalTransferInputs(successor, singleLeaf);
		InternalAddEdge(singleRoot, successor);
	}

	public void InsertAfter(OperatorBase predecessor, OperatorBase uniqueSuccessor)
	{
		CheckNotNull(predecessor);
		CheckNotNull(uniqueSuccessor);
		CheckIsInGraph(predecessor);
		CheckHasNoOwner(uniqueSuccessor);
		InternalTransferOutputs(predecessor, uniqueSuccessor);
		InternalAddEdge(predecessor, uniqueSuccessor);
	}

	public void InsertAfter(OperatorBase predecessor, OperatorChain chain)
	{
		CheckNotNull(predecessor);
		CheckNotNull(chain);
		CheckIsInGraph(predecessor);
		OperatorBase singleRoot = chain.SingleRoot;
		OperatorBase singleLeaf = chain.SingleLeaf;
		InternalAddSubgraph(chain);
		InternalTransferOutputs(predecessor, singleRoot);
		InternalAddEdge(predecessor, singleLeaf);
	}

	public void Replace(OperatorBase oldOperator, OperatorBase newOperator)
	{
		CheckNotNull(oldOperator);
		CheckNotNull(newOperator);
		CheckIsInGraph(oldOperator);
		CheckHasNoOwner(newOperator);
		InternalAddOperator(newOperator);
		InternalTransferOutputs(oldOperator, newOperator);
		InternalTransferInputs(oldOperator, newOperator);
		InternalRemoveOperator(oldOperator);
	}

	public void Replace(OperatorBase oldOperator, OperatorChain chain)
	{
		CheckNotNull(oldOperator);
		CheckNotNull(chain);
		CheckIsInGraph(oldOperator);
		OperatorBase singleRoot = chain.SingleRoot;
		OperatorBase singleLeaf = chain.SingleLeaf;
		InternalAddSubgraph(chain);
		InternalTransferOutputs(oldOperator, singleRoot);
		InternalTransferInputs(oldOperator, singleLeaf);
		InternalRemoveOperator(oldOperator);
	}

	public void SplitEdge(Edge edge, OperatorBase op)
	{
		CheckNotNull(edge);
		CheckNotNull(op);
		CheckHasNoOwner(op);
		CheckIsInGraph(edge);
		BrandOperator(op);
		Edge edge2 = new Edge(op, edge.Target);
		Edge edge3 = new Edge(edge.Source, op);
		edge.Target.ReplaceInput(edge, edge2);
		op.AddOutput(edge2);
		edge.Source.ReplaceOutput(edge, edge3);
		op.AddInput(edge3);
	}

	public OperatorGraph Duplicate()
	{
		return DuplicateToFlow();
	}

	public OperatorFlow AsFlow()
	{
		return (this as OperatorFlow) ?? DuplicateToFlow();
	}

	internal virtual OperatorFlow DuplicateToFlow()
	{
		OperatorFlow operatorFlow = DuplicateSpanningGraph(theOperators, null);
		operatorFlow.Name = Name;
		CopyProperties(operatorFlow);
		return operatorFlow;
	}

	public RootedOperatorGraph DuplicateUpstreamGraph(OperatorBase root)
	{
		CheckNotNull(root);
		CheckIsInGraph(root);
		HashSet<OperatorBase> operators = new HashSet<OperatorBase>();
		ICollection<OperatorBase> collection = operators;
		GraphAlgorithms.FindAll(new OperatorBase[1] { root }, collection.Add, (OperatorBase op) => !operators.Contains(op), (OperatorBase op) => false, (OperatorBase op) => op.Inputs.Select((Edge e) => e.Source));
		return DuplicateSpanningRootedGraph(root, operators, null);
	}

	public OperatorGraph DuplicateDownstreamGraph(OperatorBase start)
	{
		return DuplicateDownstreamGraph(start, traverseInputs: false);
	}

	public OperatorGraph DuplicateDownstreamGraph(OperatorBase start, bool traverseInputs)
	{
		CheckNotNull(start);
		CheckIsInGraph(start);
		HashSet<OperatorBase> operators = new HashSet<OperatorBase>();
		ICollection<OperatorBase> collection = operators;
		Func<OperatorBase, IEnumerable<OperatorBase>> successor = DownstreamNeighbour;
		if (traverseInputs)
		{
			successor = OperatorNeighbours;
		}
		GraphAlgorithms.FindAll(start.Outputs.Select((Edge ou) => ou.Target), collection.Add, (OperatorBase op) => !operators.Contains(op), (OperatorBase op) => op == start, successor);
		return DuplicateSpanningGraph(operators, null);
	}

	public virtual void RemoveUpstreamGraph(OperatorBase root)
	{
		CheckNotNull(root);
		CheckIsInGraph(root);
		RecursivelyDeleteSubgraph(root);
	}

	public virtual RootedOperatorGraph RemoveAndReturnUpstreamGraph(OperatorBase root)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		CheckNotNull(root);
		CheckIsInGraph(root);
		HashSet<OperatorBase> operators = new HashSet<OperatorBase>();
		ICollection<OperatorBase> collection = operators;
		GraphAlgorithms.FindAll(new OperatorBase[1] { root }, collection.Add, (OperatorBase op) => !operators.Contains(op), (OperatorBase op) => false, (OperatorBase op) => op.Inputs.Select((Edge e) => e.Source));
		Dictionary<OperatorBase, Pair<ReadOnlyCollection<Edge>, ReadOnlyCollection<Edge>>> dictionary = new Dictionary<OperatorBase, Pair<ReadOnlyCollection<Edge>, ReadOnlyCollection<Edge>>>();
		dictionary.Add(root, new Pair<ReadOnlyCollection<Edge>, ReadOnlyCollection<Edge>>(root.OutputsCopy, root.InputsCopy));
		Dictionary<OperatorBase, Pair<ReadOnlyCollection<Edge>, ReadOnlyCollection<Edge>>> map = dictionary;
		InternalRemoveOperator(root);
		RootedOperatorGraph rootedOperatorGraph = new RootedOperatorGraph(root);
		ExtractSpanningGraph(operators, rootedOperatorGraph, map);
		return rootedOperatorGraph;
	}

	public static OperatorFlow DuplicateSpanningGraph(IEnumerable<OperatorBase> operators, Action<OperatorBase, OperatorBase> duplicationCallback)
	{
		OperatorFlow operatorFlow = new OperatorFlow();
		DuplicateSpanningGraph(operators, operatorFlow, new Dictionary<OperatorBase, OperatorBase>(), duplicationCallback, copyEdgeDescriptor: true);
		return operatorFlow;
	}

	internal static RootedOperatorGraph DuplicateSpanningRootedGraph(OperatorBase root, IEnumerable<OperatorBase> operators, Action<OperatorBase, OperatorBase> duplicationCallback)
	{
		OperatorBase operatorBase = root.Duplicate();
		RootedOperatorGraph rootedOperatorGraph = new RootedOperatorGraph(operatorBase);
		duplicationCallback?.Invoke(root, operatorBase);
		Dictionary<OperatorBase, OperatorBase> dictionary = new Dictionary<OperatorBase, OperatorBase>();
		dictionary.Add(root, operatorBase);
		IDictionary<OperatorBase, OperatorBase> operatorCopies = dictionary;
		DuplicateSpanningGraph(operators, rootedOperatorGraph, operatorCopies, duplicationCallback);
		if (rootedOperatorGraph.RootsCount != 1)
		{
			throw new OperatorGraphException("A RootedOperatorGraph may only have one root.");
		}
		return rootedOperatorGraph;
	}

	internal static OperatorChain DuplicateSpanningChain(OperatorBase root, IEnumerable<OperatorBase> operators, Action<OperatorBase, OperatorBase> duplicationCallback)
	{
		OperatorBase operatorBase = root.Duplicate();
		OperatorChain graph = new OperatorChain(operatorBase);
		duplicationCallback?.Invoke(root, operatorBase);
		Dictionary<OperatorBase, OperatorBase> dictionary = new Dictionary<OperatorBase, OperatorBase>();
		dictionary.Add(root, operatorBase);
		IDictionary<OperatorBase, OperatorBase> operatorCopies = dictionary;
		DuplicateSpanningGraph(operators, graph, operatorCopies, duplicationCallback);
		if (graph.LeafCount != 1)
		{
			throw new OperatorGraphException("A OperatorChain may only have one leaf.");
		}
		if (graph.RootsCount != 1)
		{
			throw new OperatorGraphException("A OperatorChain may only have one root.");
		}
		if (!graph.Operators.All((OperatorBase op) => (op == graph.SingleLeaf || op.InputCount == 1) && (op == graph.SingleRoot || op.OutputCount == 1)))
		{
			throw new OperatorGraphException("All operators in a OperatorChain except root and leaf should have exactly one input and output.");
		}
		return graph;
	}

	private static void DuplicateSpanningGraph(IEnumerable<OperatorBase> operators, OperatorGraph resultGraph, IDictionary<OperatorBase, OperatorBase> operatorCopies, Action<OperatorBase, OperatorBase> duplicationCallback, bool copyEdgeDescriptor = false)
	{
		IDictionary<Edge, Edge> dictionary = new Dictionary<Edge, Edge>();
		foreach (OperatorBase @operator in operators)
		{
			if (!operatorCopies.ContainsKey(@operator))
			{
				OperatorBase operatorBase = @operator.Duplicate();
				operatorCopies.Add(@operator, operatorBase);
				resultGraph.InternalAddOperator(operatorBase);
				duplicationCallback?.Invoke(@operator, operatorBase);
			}
		}
		foreach (KeyValuePair<OperatorBase, OperatorBase> operatorCopy in operatorCopies)
		{
			foreach (Edge output in operatorCopy.Key.Outputs)
			{
				if (operatorCopies.TryGetValue(output.Target, out var value))
				{
					Edge edge = new Edge(operatorCopy.Value, value);
					if (copyEdgeDescriptor)
					{
						edge.Mode = output.Mode;
						edge.RecordSetType = output.RecordSetType;
					}
					dictionary.Add(output, edge);
					operatorCopy.Value.AddOutput(edge);
					resultGraph.RemoveFromRootsIfNecessary(operatorCopy.Value);
				}
			}
		}
		foreach (KeyValuePair<OperatorBase, OperatorBase> operatorCopy2 in operatorCopies)
		{
			foreach (Edge input in operatorCopy2.Key.Inputs)
			{
				if (dictionary.TryGetValue(input, out var value2))
				{
					operatorCopy2.Value.AddInput(value2);
					resultGraph.RemoveFromLeafsIfNecessary(operatorCopy2.Value);
				}
			}
		}
	}

	private void ExtractSpanningGraph(IEnumerable<OperatorBase> operators, OperatorGraph resultGraph, Dictionary<OperatorBase, Pair<ReadOnlyCollection<Edge>, ReadOnlyCollection<Edge>>> map)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		foreach (OperatorBase @operator in operators)
		{
			if (!map.ContainsKey(@operator))
			{
				map[@operator] = new Pair<ReadOnlyCollection<Edge>, ReadOnlyCollection<Edge>>(@operator.OutputsCopy, @operator.InputsCopy);
				InternalRemoveOperator(@operator);
				resultGraph.InternalAddOperator(@operator);
			}
		}
		foreach (KeyValuePair<OperatorBase, Pair<ReadOnlyCollection<Edge>, ReadOnlyCollection<Edge>>> item in map)
		{
			foreach (Edge item2 in item.Value.First)
			{
				if (item2.Target.Owner == resultGraph)
				{
					item.Key.AddOutput(item2);
				}
			}
			foreach (Edge item3 in item.Value.Second)
			{
				if (item3.Source.Owner == resultGraph)
				{
					item.Key.AddInput(item3);
				}
			}
		}
	}

	private static IEnumerable<OperatorBase> DownstreamNeighbour(OperatorBase source)
	{
		foreach (Edge edge in source.Outputs)
		{
			yield return edge.Target;
		}
	}

	private static IEnumerable<OperatorBase> OperatorNeighbours(OperatorBase source)
	{
		foreach (Edge edge in source.Outputs)
		{
			yield return edge.Target;
		}
		foreach (Edge edge2 in source.Inputs)
		{
			yield return edge2.Source;
		}
	}

	[Obsolete("Use IEvaluationService.ValidateGraph(OperatorGraph).")]
	public ValidationStatus ValidateOperators()
	{
		LocalOperatorValidator localOperatorValidator = new LocalOperatorValidator();
		GraphStatus graphStatus = new GraphStatus();
		localOperatorValidator.ValidateGraph(graphStatus, this);
		return graphStatus.Status;
	}

	[Obsolete("Use IEvaluationService.ValidateGraph(OperatorGraph).")]
	public IEnumerable<OperatorStatusMessage> GetOperatorStatusMessages()
	{
		LocalOperatorValidator localOperatorValidator = new LocalOperatorValidator();
		GraphStatus graphStatus = new GraphStatus();
		localOperatorValidator.ValidateGraph(graphStatus, this);
		return graphStatus.OperatorStatusMessages;
	}

	public abstract override string ToString();
}
