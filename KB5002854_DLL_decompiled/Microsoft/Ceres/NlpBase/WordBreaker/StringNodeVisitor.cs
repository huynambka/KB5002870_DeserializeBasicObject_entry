using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal class StringNodeVisitor : QueryTreeNodeVisitor
{
	private readonly Stack<TreeNode> parents = new Stack<TreeNode>();

	private readonly Dictionary<TreeNode, TreeNode> stringNodes = new Dictionary<TreeNode, TreeNode>((IEqualityComparer<TreeNode>)new TreeNodeReferenceComparer());

	private readonly Stack<string> scopeNames = new Stack<string>();

	private readonly Dictionary<TreeNode, string> stringNodesUnderScopeNames = new Dictionary<TreeNode, string>((IEqualityComparer<TreeNode>)new TreeNodeReferenceComparer());

	public Dictionary<TreeNode, TreeNode> StringNodes => stringNodes;

	public Dictionary<TreeNode, string> StringNodesUnderScopeNames => stringNodesUnderScopeNames;

	public StringNodeVisitor(TreeNode rootNode)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		parents.Push(rootNode);
	}

	public override void Visit(StringNode node)
	{
		stringNodes.Add((TreeNode)(object)node, parents.Peek());
		if (scopeNames.Count > 0)
		{
			stringNodesUnderScopeNames.Add((TreeNode)(object)node, scopeNames.Peek());
		}
	}

	public override void Visit(AndNode node)
	{
		parents.Push((TreeNode)(object)node);
	}

	public override void Exit(AndNode node)
	{
		parents.Pop();
	}

	public override void Visit(OrNode node)
	{
		parents.Push((TreeNode)(object)node);
	}

	public override void Exit(OrNode node)
	{
		parents.Pop();
	}

	public override void Visit(AndNotNode node)
	{
		parents.Push((TreeNode)(object)node);
	}

	public override void Exit(AndNotNode node)
	{
		parents.Pop();
	}

	public override void Visit(NotNode node)
	{
		parents.Push((TreeNode)(object)node);
	}

	public override void Exit(NotNode node)
	{
		parents.Pop();
	}

	public override void Visit(ScopeNode node)
	{
		parents.Push((TreeNode)(object)node);
		scopeNames.Push(node.Scope);
	}

	public override void Exit(ScopeNode node)
	{
		parents.Pop();
		scopeNames.Pop();
	}

	public override void Visit(WordsNode node)
	{
		parents.Push((TreeNode)(object)node);
	}

	public override void Exit(WordsNode node)
	{
		parents.Pop();
	}

	public override void Visit(GeneralTreeNode node)
	{
		parents.Push((TreeNode)(object)node);
	}

	public override void Exit(GeneralTreeNode node)
	{
		parents.Pop();
	}

	public override void Visit(GeneralGroupNode node)
	{
	}

	public override void Visit(GeneralOrderedGroupNode node)
	{
	}

	public override void Visit(GeneralUnaryNode node)
	{
	}

	public override void Visit(RankNode node)
	{
	}

	public override void Visit(XRankNode node)
	{
	}

	public override void Visit(ActorNode node)
	{
	}

	public override void Visit(AlterationNode node)
	{
	}

	public override void Visit(FilterNode node)
	{
	}

	public override void Visit(TokenNode node)
	{
	}

	public override void Visit(WildcardNode node)
	{
	}

	public override void Visit(BoundaryNode node)
	{
		parents.Push((TreeNode)(object)node);
	}

	public override void Exit(BoundaryNode node)
	{
		parents.Pop();
	}

	public override void Visit(CountNode node)
	{
	}

	public override void Visit(NearNode node)
	{
	}

	public override void Visit(OnearNode node)
	{
		parents.Push((TreeNode)(object)node);
	}

	public override void Exit(OnearNode node)
	{
		parents.Pop();
	}

	public override void Visit<T>(RangeNode<T> node)
	{
	}

	public override void Visit<T>(NumericNode<T> node)
	{
	}
}
