using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal static class Extensions
{
	public static IEnumerable<TreeNode> Children(this TreeNode node)
	{
		return new ChildEnumerable(node);
	}
}
