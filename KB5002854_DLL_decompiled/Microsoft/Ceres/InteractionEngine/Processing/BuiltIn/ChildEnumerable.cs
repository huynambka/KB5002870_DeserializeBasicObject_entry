using System.Collections;
using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class ChildEnumerable : IEnumerable<TreeNode>, IEnumerable
{
	private readonly TreeNode node;

	public ChildEnumerable(TreeNode node)
	{
		this.node = node;
	}

	public IEnumerator<TreeNode> GetEnumerator()
	{
		return new ChildEnumerator(node);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
