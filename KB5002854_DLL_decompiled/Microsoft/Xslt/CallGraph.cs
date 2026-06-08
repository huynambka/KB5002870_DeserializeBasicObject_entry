using System.Collections.Generic;

namespace Microsoft.Xslt;

internal class CallGraph
{
	private static IList<int> EmptyList = new List<int>().AsReadOnly();

	private List<int>[] callers;

	private DeltaStatus[] deltaStatus;

	public CallGraph(int size)
	{
		callers = new List<int>[size];
		deltaStatus = new DeltaStatus[size];
	}

	private IEnumerable<int> GetCallers(int v)
	{
		return callers[v] ?? EmptyList;
	}

	private void AddEdge(int v1, int v2)
	{
		if (v1 != v2)
		{
			List<int> list = callers[v1];
			if (list == null)
			{
				list = (callers[v1] = new List<int>());
			}
			if (!list.Contains(v2))
			{
				list.Add(v2);
			}
		}
	}

	public void AddDependencies(int v, bool identicalBody, List<int> callees)
	{
		deltaStatus[v] = (identicalBody ? DeltaStatus.IdenticalSubgraph : DeltaStatus.DifferentBody);
		if (!identicalBody || callees == null)
		{
			return;
		}
		foreach (int callee in callees)
		{
			AddEdge(callee, v);
		}
	}

	public DeltaStatus[] GetDeltaStatus()
	{
		for (int i = 0; i < callers.Length; i++)
		{
			if (deltaStatus[i] != DeltaStatus.DifferentBody)
			{
				continue;
			}
			foreach (int caller in GetCallers(i))
			{
				if (deltaStatus[caller] == DeltaStatus.IdenticalSubgraph)
				{
					DepthFirstSearch(caller);
				}
			}
		}
		return deltaStatus;
	}

	private void DepthFirstSearch(int v)
	{
		deltaStatus[v] = DeltaStatus.IdenticalBody;
		foreach (int caller in GetCallers(v))
		{
			if (deltaStatus[caller] == DeltaStatus.IdenticalSubgraph)
			{
				DepthFirstSearch(caller);
			}
		}
	}
}
