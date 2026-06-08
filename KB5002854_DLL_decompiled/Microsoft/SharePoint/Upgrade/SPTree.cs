using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

internal class SPTree<T>
{
	private SPTree<T> m_Root;

	private T m_Value = default(T);

	private Collection<SPTree<T>> m_colBranches;

	private bool m_bIsGrown;

	private double m_ratio = 1.0;

	private ISPTreeGraft m_graft;

	public T Value => m_Value;

	public SPTree<T> Root
	{
		get
		{
			return m_Root;
		}
		set
		{
			m_Root = value;
		}
	}

	public Collection<SPTree<T>> Branches
	{
		get
		{
			if (m_colBranches == null)
			{
				m_colBranches = new Collection<SPTree<T>>();
			}
			return m_colBranches;
		}
	}

	public double Ratio
	{
		get
		{
			return m_ratio;
		}
		set
		{
			m_ratio = value;
		}
	}

	public bool IsGrown
	{
		get
		{
			return m_bIsGrown;
		}
		set
		{
			if (!value)
			{
				Branches.Clear();
			}
			m_bIsGrown = value;
		}
	}

	public bool IsRoot => Root == null;

	public bool IsLeaf => Branches.Count == 0;

	public IEnumerable<T> DepthFirstEnumeration => ScanDepthFirst(this, bIncludeRoot: true, bLevelFirst: false);

	public IEnumerable<T> BredthFirstEnumeration
	{
		get
		{
			Queue<SPTree<T>> queue = new Queue<SPTree<T>>();
			queue.Enqueue(this);
			while (queue.Count > 0)
			{
				SPTree<T> root = queue.Dequeue();
				foreach (SPTree<T> branch in root.Branches)
				{
					queue.Enqueue(branch);
				}
				yield return root.Value;
			}
		}
	}

	public IEnumerable<T> LevelFirstEnumeration => ScanDepthFirst(this, bIncludeRoot: true, bLevelFirst: true);

	internal ISPTreeGraft Graft
	{
		get
		{
			return m_graft;
		}
		set
		{
			m_graft = value;
		}
	}

	public SPTree(T value)
	{
		m_Value = value;
	}

	public void Add(SPTree<T> branch)
	{
		if (branch.IsInTreeOf(this))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} already in tree.", new object[1] { branch }));
		}
		branch.Root = this;
		Branches.Add(branch);
	}

	public bool Contains(SPTree<T> branch)
	{
		return Branches.Contains(branch);
	}

	public void Prune()
	{
		foreach (SPTree<T> branch in Branches)
		{
			branch.Root = null;
		}
		Branches.Clear();
	}

	public bool Remove(SPTree<T> branch)
	{
		if (Branches.Remove(branch))
		{
			branch.Root = null;
			return true;
		}
		return false;
	}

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
			foreach (T item in ScanDepthFirst(branch2, !bLevelFirst, bLevelFirst))
			{
				yield return item;
			}
		}
	}

	public bool IsAncestorOf(SPTree<T> tree)
	{
		SPTree<T> sPTree = tree;
		while (sPTree.Root != null)
		{
			if (sPTree.Root == this)
			{
				return true;
			}
			sPTree = sPTree.Root;
		}
		return false;
	}

	public bool IsDescendantOf(SPTree<T> tree)
	{
		SPTree<T> sPTree = this;
		while (sPTree.Root != null)
		{
			if (sPTree.Root == tree)
			{
				return true;
			}
			sPTree = sPTree.Root;
		}
		return false;
	}

	public bool IsInTreeOf(SPTree<T> tree)
	{
		if (this == tree || IsAncestorOf(tree) || IsDescendantOf(tree))
		{
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "SPTree Value={0}", new object[1] { m_Value });
	}
}
