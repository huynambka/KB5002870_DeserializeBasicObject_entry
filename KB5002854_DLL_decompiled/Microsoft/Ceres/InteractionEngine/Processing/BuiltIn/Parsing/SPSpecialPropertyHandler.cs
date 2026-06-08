using System;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;

internal class SPSpecialPropertyHandler : ISpecialPropertyHandler
{
	public TreeNode HandlePathSiteNormalization(TreeNode queryTree)
	{
		if (queryTree == null)
		{
			throw new ArgumentNullException("queryTree");
		}
		FindAllPathSiteScopeNodes(queryTree);
		return queryTree;
	}

	private void FindAllPathSiteScopeNodes(TreeNode root)
	{
		if (root == null)
		{
			return;
		}
		ScopeNode val = (ScopeNode)(object)((root is ScopeNode) ? root : null);
		if (val != null)
		{
			if (val.Scope.Equals("path", StringComparison.OrdinalIgnoreCase))
			{
				NormalizePathInScopeNodeTree(root);
			}
			else if (val.Scope.Equals("site", StringComparison.OrdinalIgnoreCase))
			{
				val.Scope = "SitePath";
				NormalizePathInScopeNodeTree(root);
			}
		}
		else if (root.FirstChild != null)
		{
			FindAllPathSiteScopeNodes(root.FirstChild);
			for (TreeNode nextSibling = root.FirstChild.NextSibling; nextSibling != null; nextSibling = nextSibling.NextSibling)
			{
				FindAllPathSiteScopeNodes(nextSibling);
			}
		}
	}

	private void NormalizePathInScopeNodeTree(TreeNode root)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (root == null)
		{
			return;
		}
		BoundaryNode val = (BoundaryNode)(object)((root is BoundaryNode) ? root : null);
		if (val != null)
		{
			NormalizePathInBoundaryNodeTree(root, val.BoundaryMode);
			return;
		}
		StringNode val2 = (StringNode)(object)((root is StringNode) ? root : null);
		if (val2 != null)
		{
			val2.Linguistics = false;
			val2.Text = (val2.Text.EndsWith("*", StringComparison.Ordinal) ? UrlFunctions.NormalizePathUrl(val2.Text.Substring(0, val2.Text.Length - 1)) : UrlFunctions.NormalizePathUrlWithAppendix(val2.Text)) + "*";
			val2.Wildcard = true;
		}
		if (root.FirstChild != null)
		{
			NormalizePathInScopeNodeTree(root.FirstChild);
			for (TreeNode nextSibling = root.FirstChild.NextSibling; nextSibling != null; nextSibling = nextSibling.NextSibling)
			{
				NormalizePathInScopeNodeTree(nextSibling);
			}
		}
	}

	private void NormalizePathInBoundaryNodeTree(TreeNode root, BoundaryOperatorMode boundaryMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)boundaryMode == 2)
		{
			TreeNode firstChild = root.FirstChild;
			StringNode val = (StringNode)(object)((firstChild is StringNode) ? firstChild : null);
			if (val != null)
			{
				val.Linguistics = false;
				val.Text = UrlFunctions.NormalizePathUrlWithAppendix(val.Text);
			}
		}
	}
}
