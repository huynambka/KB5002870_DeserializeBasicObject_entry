using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal sealed class TreeNodeToOpenSearchQueryGenerator
{
	private sealed class OpenSearchQueryGeneratorVisitor : QueryTreeNodeVisitor
	{
		private readonly StringBuilder query;

		public string Query
		{
			get
			{
				string text = query.ToString().Trim();
				if (text.LastIndexOf('(') == 0 && text.IndexOf(')') == text.Length - 1)
				{
					return text.Substring(1, text.Length - 2).Trim();
				}
				return text;
			}
		}

		public OpenSearchQueryGeneratorVisitor()
		{
			query = new StringBuilder();
		}

		private static void HandleNotSupportedNode(TreeNode node, string nodeProperties)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("OpenSearch search cannot handle query tree nodes of type {0}.", ((object)node).GetType());
			if (!string.IsNullOrEmpty(nodeProperties))
			{
				stringBuilder.AppendFormat(" Node properties: {0}", nodeProperties);
			}
			throw new UnSupportedQueryException(stringBuilder.ToString());
		}

		private static void HandleNotSupportedNode(TreeNode node)
		{
			HandleNotSupportedNode(node, string.Empty);
		}

		private void HandleNodes(IEnumerable<TreeNode> nodes, string openSearchOperator)
		{
			string text = $" {openSearchOperator} ";
			query.Append("(");
			foreach (TreeNode node in nodes)
			{
				node.DoAccept((IQueryTreeNodeVisitor)(object)this);
				query.Append(text);
			}
			int startIndex = query.ToString().LastIndexOf(text);
			query.Remove(startIndex, text.Length);
			query.Append(")");
		}

		private void HandleNodes(OrderedGroupNode node, string openSearchOperator)
		{
			string text = $" {openSearchOperator} ";
			query.Append("(");
			if (node.PrimaryNode != null)
			{
				node.PrimaryNode.DoAccept((IQueryTreeNodeVisitor)(object)this);
			}
			foreach (TreeNode secondaryNode in node.SecondaryNodes)
			{
				secondaryNode.DoAccept((IQueryTreeNodeVisitor)(object)this);
				query.Append(text);
			}
			int startIndex = query.ToString().LastIndexOf(text);
			query.Remove(startIndex, text.Length);
			query.Append(")");
		}

		public override void Visit(GeneralTreeNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(GeneralGroupNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(GeneralOrderedGroupNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(GeneralUnaryNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(AndNode node)
		{
			HandleNodes(((GroupNode)node).Nodes, "AND");
		}

		public override void Visit(OrNode node)
		{
			HandleNodes(((GroupNode)node).Nodes, "OR");
		}

		public override void Visit(WordsNode node)
		{
			HandleNodes((OrderedGroupNode)(object)node, "OR");
		}

		public override void Visit(RankNode node)
		{
			((OrderedGroupNode)node).PrimaryNode.DoAccept((IQueryTreeNodeVisitor)(object)this);
		}

		public override void Visit(XRankNode node)
		{
			((OrderedGroupNode)node).PrimaryNode.DoAccept((IQueryTreeNodeVisitor)(object)this);
		}

		public override void Visit(AndNotNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(AlterationNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(ScopeNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(FilterNode node)
		{
		}

		public override void Visit(NotNode node)
		{
			query.Append(" NOT ");
			((UnaryNode)node).Node.DoAccept((IQueryTreeNodeVisitor)(object)this);
		}

		public override void Visit(TokenNode node)
		{
			query.AppendFormat("\"{0}\"", node.Token);
		}

		public override void Visit(BoundaryNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(CountNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(StringNode node)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected I4, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			string text = string.Empty;
			StringOperatorMode mode = node.Mode;
			switch ((int)mode)
			{
			case 0:
				query.AppendFormat("\"{0}\"", node.Text);
				break;
			case 1:
				text = " AND ";
				break;
			case 2:
			case 3:
				text = " OR ";
				break;
			default:
				HandleNotSupportedNode((TreeNode)(object)node, $"Mode={node.Mode}");
				break;
			}
			if (text != string.Empty)
			{
				query.Append("(");
				query.Append(node.Text.Trim().Replace(" ", text));
				query.Append(")");
			}
		}

		public override void Visit(NearNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(OnearNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit<T>(RangeNode<T> node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit<T>(NumericNode<T> node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}
	}

	public static string GenerateOpenSearchSearchString(ITreeNodeField treeNodeField)
	{
		return GenerateOpenSearchSearchString(treeNodeField.TreeNode);
	}

	public static string GenerateOpenSearchSearchString(TreeNode treeNode)
	{
		OpenSearchQueryGeneratorVisitor openSearchQueryGeneratorVisitor = new OpenSearchQueryGeneratorVisitor();
		treeNode.DoAccept((IQueryTreeNodeVisitor)(object)openSearchQueryGeneratorVisitor);
		return openSearchQueryGeneratorVisitor.Query;
	}
}
