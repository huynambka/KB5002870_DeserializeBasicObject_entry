using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class ChildEnumerator : IEnumerator<TreeNode>, IDisposable, IEnumerator
{
	private readonly TreeNode parent;

	private TreeNode current;

	private TreeNode next;

	public TreeNode Current => current;

	object IEnumerator.Current => Current;

	public ChildEnumerator(TreeNode p)
	{
		parent = p;
		Reset();
	}

	public void Dispose()
	{
	}

	public bool MoveNext()
	{
		if (next == null)
		{
			return false;
		}
		current = next;
		next = current.NextSibling;
		return true;
	}

	public void Reset()
	{
		current = null;
		next = parent.FirstChild;
	}
}
