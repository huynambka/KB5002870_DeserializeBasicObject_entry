using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal abstract class XPathResultVisitor<T>
{
	internal XPathResultVisitor()
	{
	}

	internal virtual T VisitAstNode(AstNode astNode)
	{
		return VisitAstNode(astNode, null);
	}

	protected T VisitAstNode(AstNode astNode, AstNode followingContext)
	{
		ULS.SendTraceTag(5825619u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering XPathResultVisitor.VisitAstNode called for Node Asttype {0} with ReturnType {1} ", astNode.Type, astNode.ReturnType);
		return astNode.Type switch
		{
			AstNode.AstType.Axis => VisitAxis((Axis)astNode, followingContext), 
			AstNode.AstType.Filter => VisitFilter((Filter)astNode, followingContext), 
			AstNode.AstType.Function => VisitFunction((Function)astNode, followingContext), 
			AstNode.AstType.Group => VisitGroup((Group)astNode, followingContext), 
			AstNode.AstType.ConstantOperand => VisitOperand((Operand)astNode), 
			AstNode.AstType.Operator => VisitOperator((Operator)astNode), 
			AstNode.AstType.Root => VisitRoot((Root)astNode, followingContext), 
			AstNode.AstType.Variable => VisitVariable((Variable)astNode), 
			AstNode.AstType.Error => throw new InfoPathException("Error astNode"), 
			_ => throw new InfoPathException("Unknown astNode"), 
		};
	}

	internal virtual T VisitAxis(Axis axis, AstNode followingContext)
	{
		ULS.SendTraceTag(5825620u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering XPathResultVisitor.VisitAxis called for axis of AxisType {0}, name {1} with followingContext(AstNode) type:{2}, returnType{3} ", axis.TypeOfAxis, axis.Name, followingContext.Type, followingContext.ReturnType);
		T val = default(T);
		val = ((axis.Input == null) ? default(T) : VisitAstNode(axis.Input, axis));
		ULS.SendTraceTag(5825621u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting XPathResultVisitor.VisitAxis called for axis of AxisType {0}, name {1} with followingContext(AstNode) type:{2}, returnType{3} ", axis.TypeOfAxis, axis.Name, followingContext.Type, followingContext.ReturnType);
		return val;
	}

	internal virtual T VisitFilter(Filter filter, AstNode followingContext)
	{
		return VisitAstNode(filter.Input, followingContext);
	}

	internal virtual T VisitGroup(Group group, AstNode followingContext)
	{
		return VisitAstNode(group.GroupNode, followingContext);
	}

	internal virtual T VisitFunction(Function function, AstNode followingContext)
	{
		return default(T);
	}

	internal virtual T VisitOperand(Operand operand)
	{
		return default(T);
	}

	internal virtual T VisitOperator(Operator oper)
	{
		return default(T);
	}

	internal virtual T VisitRoot(Root root, AstNode followingContext)
	{
		return default(T);
	}

	internal virtual T VisitVariable(Variable variable)
	{
		return default(T);
	}
}
