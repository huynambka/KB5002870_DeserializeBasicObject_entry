using System;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal abstract class XPathVisitor
{
	private const int MaxTreeDepth = 100;

	private int _treeDepth;

	private int TreeDepth
	{
		get
		{
			return _treeDepth;
		}
		set
		{
			_treeDepth = value;
			if (_treeDepth > 100)
			{
				throw new XPathRecursiveDepthException();
			}
		}
	}

	internal XPathVisitor()
	{
		TreeDepth = 0;
	}

	internal virtual void VisitAstNode(AstNode astNode)
	{
		TreeDepth++;
		try
		{
			VisitAstNode(astNode, null);
		}
		finally
		{
			TreeDepth--;
		}
	}

	protected virtual void VisitAstNode(AstNode astNode, AstNode followingContext)
	{
		TreeDepth++;
		try
		{
			switch (astNode.Type)
			{
			case AstNode.AstType.Axis:
				VisitAxis((Axis)astNode, followingContext);
				break;
			case AstNode.AstType.Filter:
				VisitFilter((Filter)astNode, followingContext);
				break;
			case AstNode.AstType.Function:
				VisitFunction((Function)astNode, followingContext);
				break;
			case AstNode.AstType.Group:
				VisitGroup((Group)astNode, followingContext);
				break;
			case AstNode.AstType.ConstantOperand:
				VisitOperand((Operand)astNode);
				break;
			case AstNode.AstType.Operator:
				VisitOperator((Operator)astNode);
				break;
			case AstNode.AstType.Root:
				VisitRoot((Root)astNode, followingContext);
				break;
			case AstNode.AstType.Variable:
				VisitVariable((Variable)astNode);
				break;
			case AstNode.AstType.Error:
				throw new InvalidOperationException();
			default:
				throw new InvalidOperationException();
			}
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitAxis(Axis axis, AstNode followingContext)
	{
		TreeDepth++;
		try
		{
			if (axis.Input != null)
			{
				VisitAstNode(axis.Input, axis);
			}
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitFilter(Filter filter, AstNode followingContext)
	{
		TreeDepth++;
		try
		{
			VisitAstNode(filter.Input, followingContext);
			VisitAstNode(filter.Condition, null);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitGroup(Group group, AstNode followingContext)
	{
		TreeDepth++;
		try
		{
			VisitAstNode(group.GroupNode, followingContext);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitFunction(Function function, AstNode followingContext)
	{
		TreeDepth++;
		try
		{
			foreach (AstNode argument in function.ArgumentList)
			{
				VisitAstNode(argument, null);
			}
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitOperand(Operand operand)
	{
	}

	internal virtual void VisitOperator(Operator oper)
	{
		TreeDepth++;
		try
		{
			VisitAstNode(oper.Operand1, null);
			if (oper.Operand2 != null)
			{
				VisitAstNode(oper.Operand2, null);
			}
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitRoot(Root root, AstNode followingContext)
	{
	}

	internal virtual void VisitVariable(Variable variable)
	{
	}
}
