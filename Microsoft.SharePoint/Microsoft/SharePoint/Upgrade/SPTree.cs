using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030A4 RID: 12452
	internal class SPTree<T>
	{
		// Token: 0x17009AE2 RID: 39650
		// (get) Token: 0x0601E237 RID: 123447 RVA: 0x00A6C193 File Offset: 0x00A6A393
		public T Value
		{
			get
			{
				return this.m_Value;
			}
		}

		// Token: 0x17009AE3 RID: 39651
		// (get) Token: 0x0601E238 RID: 123448 RVA: 0x00A6C19B File Offset: 0x00A6A39B
		// (set) Token: 0x0601E239 RID: 123449 RVA: 0x00A6C1A3 File Offset: 0x00A6A3A3
		public SPTree<T> Root
		{
			get
			{
				return this.m_Root;
			}
			set
			{
				this.m_Root = value;
			}
		}

		// Token: 0x17009AE4 RID: 39652
		// (get) Token: 0x0601E23A RID: 123450 RVA: 0x00A6C1AC File Offset: 0x00A6A3AC
		public Collection<SPTree<T>> Branches
		{
			get
			{
				if (this.m_colBranches == null)
				{
					this.m_colBranches = new Collection<SPTree<T>>();
				}
				return this.m_colBranches;
			}
		}

		// Token: 0x17009AE5 RID: 39653
		// (get) Token: 0x0601E23B RID: 123451 RVA: 0x00A6C1C7 File Offset: 0x00A6A3C7
		// (set) Token: 0x0601E23C RID: 123452 RVA: 0x00A6C1CF File Offset: 0x00A6A3CF
		public double Ratio
		{
			get
			{
				return this.m_ratio;
			}
			set
			{
				this.m_ratio = value;
			}
		}

		// Token: 0x17009AE6 RID: 39654
		// (get) Token: 0x0601E23D RID: 123453 RVA: 0x00A6C1D8 File Offset: 0x00A6A3D8
		// (set) Token: 0x0601E23E RID: 123454 RVA: 0x00A6C1E0 File Offset: 0x00A6A3E0
		public bool IsGrown
		{
			get
			{
				return this.m_bIsGrown;
			}
			set
			{
				if (!value)
				{
					this.Branches.Clear();
				}
				this.m_bIsGrown = value;
			}
		}

		// Token: 0x17009AE7 RID: 39655
		// (get) Token: 0x0601E23F RID: 123455 RVA: 0x00A6C1F7 File Offset: 0x00A6A3F7
		public bool IsRoot
		{
			get
			{
				return this.Root == null;
			}
		}

		// Token: 0x17009AE8 RID: 39656
		// (get) Token: 0x0601E240 RID: 123456 RVA: 0x00A6C202 File Offset: 0x00A6A402
		public bool IsLeaf
		{
			get
			{
				return this.Branches.Count == 0;
			}
		}

		// Token: 0x17009AE9 RID: 39657
		// (get) Token: 0x0601E241 RID: 123457 RVA: 0x00A6C212 File Offset: 0x00A6A412
		public IEnumerable<T> DepthFirstEnumeration
		{
			get
			{
				return this.ScanDepthFirst(this, true, false);
			}
		}

		// Token: 0x17009AEA RID: 39658
		// (get) Token: 0x0601E242 RID: 123458 RVA: 0x00A6C38C File Offset: 0x00A6A58C
		public IEnumerable<T> BredthFirstEnumeration
		{
			get
			{
				Queue<SPTree<T>> queue = new Queue<SPTree<T>>();
				queue.Enqueue(this);
				while (queue.Count > 0)
				{
					SPTree<T> root = queue.Dequeue();
					foreach (SPTree<T> sptree in root.Branches)
					{
						queue.Enqueue(sptree);
					}
					yield return root.Value;
				}
				yield break;
			}
		}

		// Token: 0x17009AEB RID: 39659
		// (get) Token: 0x0601E243 RID: 123459 RVA: 0x00A6C3A9 File Offset: 0x00A6A5A9
		public IEnumerable<T> LevelFirstEnumeration
		{
			get
			{
				return this.ScanDepthFirst(this, true, true);
			}
		}

		// Token: 0x17009AEC RID: 39660
		// (get) Token: 0x0601E244 RID: 123460 RVA: 0x00A6C3B4 File Offset: 0x00A6A5B4
		// (set) Token: 0x0601E245 RID: 123461 RVA: 0x00A6C3BC File Offset: 0x00A6A5BC
		internal ISPTreeGraft Graft
		{
			get
			{
				return this.m_graft;
			}
			set
			{
				this.m_graft = value;
			}
		}

		// Token: 0x0601E246 RID: 123462 RVA: 0x00A6C3C5 File Offset: 0x00A6A5C5
		public SPTree(T value)
		{
			this.m_Value = value;
		}

		// Token: 0x0601E247 RID: 123463 RVA: 0x00A6C3F0 File Offset: 0x00A6A5F0
		public void Add(SPTree<T> branch)
		{
			if (branch.IsInTreeOf(this))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} already in tree.", new object[] { branch }));
			}
			branch.Root = this;
			this.Branches.Add(branch);
		}

		// Token: 0x0601E248 RID: 123464 RVA: 0x00A6C43A File Offset: 0x00A6A63A
		public bool Contains(SPTree<T> branch)
		{
			return this.Branches.Contains(branch);
		}

		// Token: 0x0601E249 RID: 123465 RVA: 0x00A6C448 File Offset: 0x00A6A648
		public void Prune()
		{
			foreach (SPTree<T> sptree in this.Branches)
			{
				sptree.Root = null;
			}
			this.Branches.Clear();
		}

		// Token: 0x0601E24A RID: 123466 RVA: 0x00A6C4A0 File Offset: 0x00A6A6A0
		public bool Remove(SPTree<T> branch)
		{
			if (this.Branches.Remove(branch))
			{
				branch.Root = null;
				return true;
			}
			return false;
		}

		// Token: 0x0601E24B RID: 123467 RVA: 0x00A6C820 File Offset: 0x00A6AA20
		private IEnumerable<T> ScanDepthFirst(SPTree<T> root, bool bIncludeRoot, bool bLevelFirst)
		{
			if (bIncludeRoot)
			{
				yield return root.Value;
			}
			if (bLevelFirst)
			{
				foreach (SPTree<T> branch in root.Branches)
				{
					yield return branch.Value;
				}
			}
			foreach (SPTree<T> branch2 in root.Branches)
			{
				foreach (T value in this.ScanDepthFirst(branch2, !bLevelFirst, bLevelFirst))
				{
					yield return value;
				}
			}
			yield break;
		}

		// Token: 0x0601E24C RID: 123468 RVA: 0x00A6C854 File Offset: 0x00A6AA54
		public bool IsAncestorOf(SPTree<T> tree)
		{
			SPTree<T> sptree = tree;
			while (sptree.Root != null)
			{
				if (sptree.Root == this)
				{
					return true;
				}
				sptree = sptree.Root;
			}
			return false;
		}

		// Token: 0x0601E24D RID: 123469 RVA: 0x00A6C880 File Offset: 0x00A6AA80
		public bool IsDescendantOf(SPTree<T> tree)
		{
			SPTree<T> sptree = this;
			while (sptree.Root != null)
			{
				if (sptree.Root == tree)
				{
					return true;
				}
				sptree = sptree.Root;
			}
			return false;
		}

		// Token: 0x0601E24E RID: 123470 RVA: 0x00A6C8AC File Offset: 0x00A6AAAC
		public bool IsInTreeOf(SPTree<T> tree)
		{
			return this == tree || this.IsAncestorOf(tree) || this.IsDescendantOf(tree);
		}

		// Token: 0x0601E24F RID: 123471 RVA: 0x00A6C8C8 File Offset: 0x00A6AAC8
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "SPTree Value={0}", new object[] { this.m_Value });
		}

		// Token: 0x04019245 RID: 102981
		private SPTree<T> m_Root;

		// Token: 0x04019246 RID: 102982
		private T m_Value = default(T);

		// Token: 0x04019247 RID: 102983
		private Collection<SPTree<T>> m_colBranches;

		// Token: 0x04019248 RID: 102984
		private bool m_bIsGrown;

		// Token: 0x04019249 RID: 102985
		private double m_ratio = 1.0;

		// Token: 0x0401924A RID: 102986
		private ISPTreeGraft m_graft;
	}
}
