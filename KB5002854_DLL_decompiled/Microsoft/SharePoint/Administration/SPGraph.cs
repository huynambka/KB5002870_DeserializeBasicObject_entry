using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class SPGraph<T>
{
	private List<T> nodes;

	private List<Tuple<T, T>> arcs;

	public List<T> Nodes => new List<T>(nodes);

	public List<Tuple<T, T>> Arcs => new List<Tuple<T, T>>(arcs);

	public SPGraph(List<T> nodes, List<Tuple<T, T>> arcs)
	{
		this.nodes = nodes;
		this.arcs = arcs;
	}
}
