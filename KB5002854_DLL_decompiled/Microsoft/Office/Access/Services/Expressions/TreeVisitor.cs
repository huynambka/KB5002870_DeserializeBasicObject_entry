using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Expressions.Tree;

namespace Microsoft.Office.Access.Services.Expressions;

internal abstract class TreeVisitor
{
	public TreeNode VisitTreeNode(TreeNode node)
	{
		if (node is FunctionCall node2)
		{
			return Visit(node2);
		}
		if (node is FieldReference node3)
		{
			return Visit(node3);
		}
		if (node is Parameter node4)
		{
			return Visit(node4);
		}
		if (node is DecimalLiteral node5)
		{
			return Visit(node5);
		}
		if (node is IntegerLiteral node6)
		{
			return Visit(node6);
		}
		if (node is StringLiteral node7)
		{
			return Visit(node7);
		}
		if (node is NullLiteral node8)
		{
			return Visit(node8);
		}
		if (node is DateLiteral node9)
		{
			return Visit(node9);
		}
		if (node is TimeLiteral node10)
		{
			return Visit(node10);
		}
		if (node is DateTimeLiteral node11)
		{
			return Visit(node11);
		}
		if (node is BitLiteral node12)
		{
			return Visit(node12);
		}
		if (node is TypeLiteral node13)
		{
			return Visit(node13);
		}
		if (node is DatePartLiteral node14)
		{
			return Visit(node14);
		}
		throw new ArgumentException("Bad argument type: " + node.GetType(), "node");
	}

	public virtual TreeNode Visit(FunctionCall node)
	{
		IList<TreeNode> list = null;
		for (int i = 0; i < node.NumArguments; i++)
		{
			TreeNode treeNode = VisitTreeNode(node[i]);
			if (list != null)
			{
				list.Add(treeNode);
			}
			else if (treeNode != node[i])
			{
				list = new List<TreeNode>(node.NumArguments);
				for (int j = 0; j < i; j++)
				{
					list.Add(node[j]);
				}
				list.Add(treeNode);
			}
		}
		if (list == null)
		{
			return node;
		}
		return new FunctionCall(node.Function, list);
	}

	public virtual TreeNode Visit(FieldReference node)
	{
		return node;
	}

	public virtual TreeNode Visit(Parameter node)
	{
		return node;
	}

	public virtual TreeNode Visit(DecimalLiteral node)
	{
		return node;
	}

	public virtual TreeNode Visit(IntegerLiteral node)
	{
		return node;
	}

	public virtual TreeNode Visit(StringLiteral node)
	{
		return node;
	}

	public virtual TreeNode Visit(NullLiteral node)
	{
		return node;
	}

	public virtual TreeNode Visit(DateLiteral node)
	{
		return node;
	}

	public virtual TreeNode Visit(TimeLiteral node)
	{
		return node;
	}

	public virtual TreeNode Visit(DateTimeLiteral node)
	{
		return node;
	}

	public virtual TreeNode Visit(BitLiteral node)
	{
		return node;
	}

	public virtual TreeNode Visit(TypeLiteral node)
	{
		return node;
	}

	public virtual TreeNode Visit(DatePartLiteral node)
	{
		return node;
	}
}
