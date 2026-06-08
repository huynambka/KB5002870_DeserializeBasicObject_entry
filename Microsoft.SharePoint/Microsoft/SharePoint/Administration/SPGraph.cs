using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008F7 RID: 2295
	internal class SPGraph<T>
	{
		// Token: 0x06005F03 RID: 24323 RVA: 0x002D4345 File Offset: 0x002D2545
		public SPGraph(List<T> nodes, List<Tuple<T, T>> arcs)
		{
			this.nodes = nodes;
			this.arcs = arcs;
		}

		// Token: 0x17001AA8 RID: 6824
		// (get) Token: 0x06005F04 RID: 24324 RVA: 0x002D435B File Offset: 0x002D255B
		public List<T> Nodes
		{
			get
			{
				return new List<T>(this.nodes);
			}
		}

		// Token: 0x17001AA9 RID: 6825
		// (get) Token: 0x06005F05 RID: 24325 RVA: 0x002D4368 File Offset: 0x002D2568
		public List<Tuple<T, T>> Arcs
		{
			get
			{
				return new List<Tuple<T, T>>(this.arcs);
			}
		}

		// Token: 0x04003949 RID: 14665
		private List<T> nodes;

		// Token: 0x0400394A RID: 14666
		private List<Tuple<T, T>> arcs;
	}
}
