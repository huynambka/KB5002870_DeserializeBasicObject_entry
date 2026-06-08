using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal abstract class XPathParametrizedVisitor<T, Y>
{
	internal XPathParametrizedVisitor()
	{
	}

	internal virtual T VisitAstNode(AstNode astNode)
	{
		return VisitAstNode(astNode, allowAsFilterContext: false, null, default(Y));
	}

	protected T VisitAstNode(AstNode astNode, bool allowAsFilterContext, AstNode followingContext, Y context)
	{
		return astNode.Type switch
		{
			AstNode.AstType.Axis => VisitAxis((Axis)astNode, allowAsFilterContext, followingContext, context), 
			AstNode.AstType.Filter => VisitFilter((Filter)astNode, allowAsFilterContext, followingContext, context), 
			AstNode.AstType.Function => VisitFunction((Function)astNode, allowAsFilterContext, followingContext, context), 
			AstNode.AstType.Group => VisitGroup((Group)astNode, allowAsFilterContext, followingContext, context), 
			AstNode.AstType.ConstantOperand => VisitOperand((Operand)astNode, context), 
			AstNode.AstType.Operator => VisitOperator((Operator)astNode, context), 
			AstNode.AstType.Root => VisitRoot((Root)astNode, allowAsFilterContext, followingContext, context), 
			AstNode.AstType.Variable => VisitVariable((Variable)astNode, context), 
			AstNode.AstType.Error => throw new InfoPathException("Error astNode"), 
			_ => throw new InfoPathException("Unknown astNode"), 
		};
	}

	internal virtual T VisitAxis(Axis axis, bool allowAsFilterContext, AstNode followingContext, Y context)
	{
		if (axis.Input != null)
		{
			return VisitAstNode(axis.Input, allowAsFilterContext, axis, context);
		}
		return default(T);
	}

	internal abstract T VisitFilter(Filter filter, bool allowAsFilterContext, AstNode followingContext, Y context);

	internal virtual T VisitGroup(Group group, bool allowAsFilterContext, AstNode followingContext, Y context)
	{
		return VisitAstNode(group.GroupNode, allowAsFilterContext, followingContext, context);
	}

	internal abstract T VisitFunction(Function function, bool allowAsFilterContext, AstNode followingContext, Y context);

	internal virtual T VisitOperand(Operand operand, Y context)
	{
		return default(T);
	}

	internal abstract T VisitOperator(Operator oper, Y context);

	internal virtual T VisitRoot(Root root, bool allowAsFilterContext, AstNode followingContext, Y context)
	{
		return default(T);
	}

	internal virtual T VisitVariable(Variable variable, Y context)
	{
		return default(T);
	}
}
