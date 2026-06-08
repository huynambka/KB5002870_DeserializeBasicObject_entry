using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal static class PrefixQueryRewriteHelper
{
	internal static TreeNode Rewrite(TreeNode node)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		if (node != null && !(node is ScopeNode))
		{
			if (node.FirstChild != null)
			{
				node.FirstChild = Rewrite(node.FirstChild);
			}
			if (node.NextSibling != null)
			{
				node.NextSibling = Rewrite(node.NextSibling);
			}
			WildcardNode val = (WildcardNode)(object)((node is WildcardNode) ? node : null);
			if (val != null)
			{
				OrNode val2 = new OrNode();
				((TreeNode)val2).NextSibling = ((TreeNode)val).NextSibling;
				((TreeNode)val).NextSibling = null;
				string text = val.Token;
				if (text.EndsWith("*"))
				{
					text = text.Substring(0, text.Length - 1);
				}
				TokenNode val3 = new TokenNode(text);
				((GroupNode)val2).AddNode((TreeNode)(object)val);
				((GroupNode)val2).AddNode((TreeNode)(object)val3);
				return (TreeNode)(object)val2;
			}
		}
		return node;
	}
}
