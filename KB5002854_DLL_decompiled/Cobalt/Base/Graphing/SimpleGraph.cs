using System.Collections.Generic;

namespace Cobalt.Base.Graphing;

public class SimpleGraph<TValue> : GraphWithRootList<SimpleGraph<TValue>.Node, SimpleGraph<TValue>>
{
	public class Node : GraphNodeWithChildList<Node, SimpleGraph<TValue>>
	{
		public TValue Value { get; private set; }

		public Node(TValue value)
		{
			Value = value;
		}
	}

	public static SimpleGraph<TValue> BuildGraph(IEnumerable<Node> nodes, out bool cycleDetected)
	{
		IList<Node> list = Graph<Node, SimpleGraph<TValue>>.FindRoots(nodes, detectCycles: true, findCircularCycles: true, out cycleDetected);
		SimpleGraph<TValue> simpleGraph = new SimpleGraph<TValue>();
		foreach (Node item in list)
		{
			simpleGraph.AddRoot(item);
		}
		return simpleGraph;
	}
}
