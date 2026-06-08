using System;
using System.Collections.Generic;

namespace Microsoft.Xslt
{
	// Token: 0x02002D6C RID: 11628
	internal class CallGraph
	{
		// Token: 0x0601C2ED RID: 115437 RVA: 0x0099A92D File Offset: 0x00998B2D
		public CallGraph(int size)
		{
			this.callers = new List<int>[size];
			this.deltaStatus = new DeltaStatus[size];
		}

		// Token: 0x0601C2EE RID: 115438 RVA: 0x0099A94D File Offset: 0x00998B4D
		private IEnumerable<int> GetCallers(int v)
		{
			return this.callers[v] ?? CallGraph.EmptyList;
		}

		// Token: 0x0601C2EF RID: 115439 RVA: 0x0099A960 File Offset: 0x00998B60
		private void AddEdge(int v1, int v2)
		{
			if (v1 == v2)
			{
				return;
			}
			List<int> list = this.callers[v1];
			if (list == null)
			{
				list = (this.callers[v1] = new List<int>());
			}
			if (!list.Contains(v2))
			{
				list.Add(v2);
			}
		}

		// Token: 0x0601C2F0 RID: 115440 RVA: 0x0099A9A0 File Offset: 0x00998BA0
		public void AddDependencies(int v, bool identicalBody, List<int> callees)
		{
			this.deltaStatus[v] = (identicalBody ? DeltaStatus.IdenticalSubgraph : DeltaStatus.DifferentBody);
			if (identicalBody && callees != null)
			{
				foreach (int num in callees)
				{
					this.AddEdge(num, v);
				}
			}
		}

		// Token: 0x0601C2F1 RID: 115441 RVA: 0x0099AA04 File Offset: 0x00998C04
		public DeltaStatus[] GetDeltaStatus()
		{
			for (int i = 0; i < this.callers.Length; i++)
			{
				if (this.deltaStatus[i] == DeltaStatus.DifferentBody)
				{
					foreach (int num in this.GetCallers(i))
					{
						if (this.deltaStatus[num] == DeltaStatus.IdenticalSubgraph)
						{
							this.DepthFirstSearch(num);
						}
					}
				}
			}
			return this.deltaStatus;
		}

		// Token: 0x0601C2F2 RID: 115442 RVA: 0x0099AA80 File Offset: 0x00998C80
		private void DepthFirstSearch(int v)
		{
			this.deltaStatus[v] = DeltaStatus.IdenticalBody;
			foreach (int num in this.GetCallers(v))
			{
				if (this.deltaStatus[num] == DeltaStatus.IdenticalSubgraph)
				{
					this.DepthFirstSearch(num);
				}
			}
		}

		// Token: 0x040177E2 RID: 96226
		private static IList<int> EmptyList = new List<int>().AsReadOnly();

		// Token: 0x040177E3 RID: 96227
		private List<int>[] callers;

		// Token: 0x040177E4 RID: 96228
		private DeltaStatus[] deltaStatus;
	}
}
