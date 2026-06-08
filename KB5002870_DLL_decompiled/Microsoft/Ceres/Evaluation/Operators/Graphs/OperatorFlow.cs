using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs;

[Serializable]
public sealed class OperatorFlow : OperatorGraph
{
	public OperatorFlow(params OperatorBase[] ops)
	{
		Initialize(ops);
	}

	private void Initialize(params OperatorBase[] ops)
	{
		foreach (OperatorBase newOperator in ops)
		{
			AddOperator(newOperator);
		}
	}

	public OperatorFlow DuplicateFlow()
	{
		return DuplicateToFlow();
	}

	public void AddOperator(OperatorBase newOperator)
	{
		OperatorGraph.CheckNotNull(newOperator);
		CheckHasNoOwner(newOperator);
		InternalAddOperator(newOperator);
	}

	public void AddSubgraph(OperatorGraph subgraph)
	{
		OperatorGraph.CheckNotNull(subgraph);
		InternalAddSubgraph(subgraph);
	}

	public void AddEdge(OperatorBase source, OperatorBase target)
	{
		OperatorGraph.CheckNotNull(source);
		OperatorGraph.CheckNotNull(target);
		CheckIsInGraph(source);
		CheckIsInGraph(target);
		InternalAddEdge(source, target);
	}

	public void RemoveEdge(OperatorBase source, OperatorBase target)
	{
		OperatorGraph.CheckNotNull(source);
		OperatorGraph.CheckNotNull(target);
		CheckIsInGraph(source);
		CheckIsInGraph(target);
		Edge edge = source.Outputs.Where((Edge e) => e.Target == target).FirstOrDefault();
		if (edge != null)
		{
			InternalRemoveEdge(edge);
		}
	}

	public void AddPredecessor(OperatorBase op, OperatorBase newPredecessor)
	{
		OperatorGraph.CheckNotNull(op);
		OperatorGraph.CheckNotNull(newPredecessor);
		CheckIsInGraph(op);
		CheckNotInDifferentGraph(newPredecessor);
		InternalAddEdge(newPredecessor, op);
	}

	public void AddPredecessorGraph(OperatorBase op, RootedOperatorGraph predecessorGraph)
	{
		OperatorGraph.CheckNotNull(op);
		OperatorGraph.CheckNotNull(predecessorGraph);
		CheckIsInGraph(op);
		OperatorBase singleRoot = predecessorGraph.SingleRoot;
		InternalAddSubgraph(predecessorGraph);
		InternalAddEdge(singleRoot, op);
	}

	public void AddSuccessor(OperatorBase op, OperatorBase newSuccessor)
	{
		OperatorGraph.CheckNotNull(op);
		OperatorGraph.CheckNotNull(newSuccessor);
		CheckIsInGraph(op);
		CheckNotInDifferentGraph(newSuccessor);
		InternalAddEdge(op, newSuccessor);
	}

	public void Replace(OperatorBase oldOperator, OperatorGraph graph, Dictionary<string, string> labelMap)
	{
		ValidateMappingCount(labelMap, oldOperator);
		Dictionary<OperatorBase, OperatorBase> dictionary = new Dictionary<OperatorBase, OperatorBase>();
		Dictionary<OperatorBase, OperatorBase> dictionary2 = new Dictionary<OperatorBase, OperatorBase>();
		foreach (KeyValuePair<string, string> item in labelMap)
		{
			string key = item.Key;
			string value = item.Value;
			OperatorBase opInGraph = GetOpInGraph(oldOperator, this, key, inReplacement: false);
			OperatorBase operatorBase = null;
			OperatorBase operatorBase2 = null;
			foreach (Edge input in oldOperator.Inputs)
			{
				if (input.Source.FullLabel.Equals(key))
				{
					operatorBase = input.Source;
					break;
				}
			}
			foreach (Edge output in oldOperator.Outputs)
			{
				if (output.Target.FullLabel.Equals(key))
				{
					operatorBase2 = output.Target;
					break;
				}
			}
			if (operatorBase == null && operatorBase2 == null)
			{
				throw new OperatorGraphException($"Cannot replace {oldOperator.FullLabel}. The operator {key} referenced in the operator map is neither a source nor a target of the operator being replaced.");
			}
			OperatorBase opInGraph2 = GetOpInGraph(oldOperator, graph, value, inReplacement: true);
			OperatorBase operatorBase3 = null;
			OperatorBase operatorBase4 = null;
			foreach (OperatorBase leaf in graph.Leafs)
			{
				if (leaf.FullLabel.Equals(value))
				{
					operatorBase3 = leaf;
					break;
				}
			}
			foreach (OperatorBase root in graph.Roots)
			{
				if (root.FullLabel.Equals(value))
				{
					operatorBase4 = root;
					break;
				}
			}
			if (operatorBase4 == null && operatorBase3 == null)
			{
				throw new OperatorGraphException($"Cannot replace {oldOperator.FullLabel}. The operator {value} referenced in the operator map is neither a leaf nor a root of the replacing flow.");
			}
			if (operatorBase != null && operatorBase3 == null)
			{
				throw new OperatorGraphException(string.Format("Cannot replace {0}. The operator {1} referenced is mapped to {2} in the replacement. {1} is a source of the  operator being replaced, but {2} is not a leaf node in the replacement.", oldOperator.FullLabel, key, value));
			}
			if (operatorBase2 != null && operatorBase4 == null)
			{
				throw new OperatorGraphException(string.Format("Cannot replace {0}. The operator {1} referenced is mapped to {2} in the replacement. {1} is a target of the  operator being replaced, but {2} is not a root node in the replacement.", oldOperator.FullLabel, key, value));
			}
			if (operatorBase4 != null)
			{
				dictionary2[opInGraph] = opInGraph2;
			}
			else
			{
				dictionary[opInGraph] = opInGraph2;
			}
		}
		Remove(oldOperator, connectPredecessorAndSuccessors: false);
		foreach (OperatorBase @operator in graph.Operators)
		{
			@operator.LabelNamespace = (string.IsNullOrEmpty(@operator.LabelNamespace) ? oldOperator.FullLabel : (@operator.LabelNamespace + "/" + oldOperator.FullLabel));
		}
		AddSubgraph(graph);
		foreach (KeyValuePair<OperatorBase, OperatorBase> item2 in dictionary2)
		{
			InternalAddEdge(item2.Value, item2.Key);
		}
		foreach (KeyValuePair<OperatorBase, OperatorBase> item3 in dictionary)
		{
			InternalAddEdge(item3.Key, item3.Value);
		}
	}

	private static void ValidateMappingCount(Dictionary<string, string> labelMap, OperatorBase oldOperator)
	{
		if (labelMap.Count != oldOperator.InputCount + oldOperator.OutputCount)
		{
			throw new OperatorGraphException(string.Format("Cannot replace {0}. {0} has {1} inputs and {2} outputs, but the label map contains {3} elements.", oldOperator.Label, oldOperator.InputCount, oldOperator.OutputCount, labelMap.Count));
		}
	}

	private static OperatorBase GetOpInGraph(OperatorBase oldOperator, OperatorGraph graph, string operatorInReplacementName, bool inReplacement)
	{
		OperatorBase operatorBase = graph.GetOperator(operatorInReplacementName);
		if (operatorBase == null)
		{
			throw new OperatorGraphException(string.Format("Cannot replace {0}. Cannot locate operator {1} " + (inReplacement ? "in replacement " : string.Empty) + "that is referenced in the operator map.", oldOperator.Label, operatorInReplacementName));
		}
		return operatorBase;
	}

	public void Remove(OperatorBase op, bool connectPredecessorAndSuccessors)
	{
		OperatorGraph.CheckNotNull(op);
		CheckIsInGraph(op);
		if (connectPredecessorAndSuccessors)
		{
			RemoveAndConnect(op);
		}
		else
		{
			InternalRemoveOperator(op);
		}
	}

	private void RemoveAndConnect(OperatorBase op)
	{
		List<Edge> list = new List<Edge>(op.Outputs);
		List<Edge> list2 = new List<Edge>(op.Inputs);
		InternalRemoveOperator(op);
		foreach (Edge item in list)
		{
			foreach (Edge item2 in list2)
			{
				InternalAddEdge(item2.Source, item.Target);
			}
		}
	}

	public void RemoveAllEdges(OperatorBase op)
	{
		OperatorGraph.CheckNotNull(op);
		CheckIsInGraph(op);
		RemoveOutputs(op);
		RemoveInputs(op);
	}

	public void RemoveInputs(OperatorBase op)
	{
		OperatorGraph.CheckNotNull(op);
		CheckIsInGraph(op);
		InternalRemoveAllInputs(op);
	}

	public void RemoveOutputs(OperatorBase op)
	{
		OperatorGraph.CheckNotNull(op);
		CheckIsInGraph(op);
		InternalRemoveAllOutputs(op);
	}

	public void TransferInputs(OperatorBase from, OperatorBase to)
	{
		OperatorGraph.CheckNotNull(to);
		OperatorGraph.CheckNotNull(from);
		CheckIsInGraph(to);
		CheckIsInGraph(from);
		InternalTransferInputs(from, to);
	}

	public void TransferOutputs(OperatorBase from, OperatorBase to)
	{
		OperatorGraph.CheckNotNull(to);
		OperatorGraph.CheckNotNull(from);
		CheckIsInGraph(to);
		CheckIsInGraph(from);
		InternalTransferOutputs(from, to);
	}

	public override string ToString()
	{
		OperatorFlow operatorFlow = DuplicateFlow();
		foreach (OperatorBase item in operatorFlow.Operators.Where((OperatorBase op) => op.OutputCount > 1))
		{
			if (item.AdditionalSuccessors == null)
			{
				item.AdditionalSuccessors = new List<string>();
			}
			foreach (Edge item2 in item.Outputs.Skip(1).ToList())
			{
				if (item2.Target.Label == null)
				{
					item2.Target.Label = GenerateLabel(item2.Target.Name, operatorFlow.Operators.Select((OperatorBase o) => o.Label));
				}
				item.AdditionalSuccessors.Add(item2.Target.Label);
				operatorFlow.RemoveEdge(item2.Source, item2.Target);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (OperatorBase root in operatorFlow.Roots)
		{
			stringBuilder.Append(root.SubgraphString);
			stringBuilder.Append(",");
		}
		return stringBuilder.ToString().Trim(',');
	}

	private static string GenerateLabel(string labelPrefix, IEnumerable<string> existingLabels)
	{
		int num = 0;
		string text;
		do
		{
			text = labelPrefix + ++num;
		}
		while (existingLabels.Contains(text));
		return text;
	}
}
