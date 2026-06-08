using System.Xml;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class SimpleXPathGenerationVisitor : XPathResultVisitor<AstNode>
{
	private XmlNamespaceManager _namespaceManager;

	internal SimpleXPathGenerationVisitor(XmlNamespaceManager namespaceManager)
	{
		_namespaceManager = namespaceManager;
	}

	internal override AstNode VisitAstNode(AstNode astNode)
	{
		return base.VisitAstNode(astNode.Clone());
	}

	internal override AstNode VisitAxis(Axis axis, AstNode followingContext)
	{
		switch (axis.TypeOfAxis)
		{
		case Axis.AxisType.Ancestor:
		case Axis.AxisType.AncestorOrSelf:
		case Axis.AxisType.Attribute:
		case Axis.AxisType.Child:
		case Axis.AxisType.Descendant:
		case Axis.AxisType.DescendantOrSelf:
		case Axis.AxisType.Parent:
		case Axis.AxisType.Self:
			if (axis.Input != null)
			{
				axis.Input = VisitAstNode(axis.Input, followingContext);
			}
			return axis;
		case Axis.AxisType.FollowingSibling:
		case Axis.AxisType.PrecedingSibling:
		{
			Axis input2 = new Axis(Axis.AxisType.Parent, axis.Input, axis.Prefix, string.Empty, XPathNodeType.All);
			axis.TypeOfAxis = Axis.AxisType.Child;
			axis.Input = input2;
			return axis;
		}
		case Axis.AxisType.Following:
		case Axis.AxisType.Preceding:
		{
			Root input = new Root();
			axis.TypeOfAxis = Axis.AxisType.DescendantOrSelf;
			axis.Input = input;
			return axis;
		}
		default:
			throw new InfoPathException("Unexpected");
		}
	}

	internal override AstNode VisitFunction(Function function, AstNode followingContext)
	{
		if (!SimpleXPathVerificationVisitor.IsSupportedFunction(function, _namespaceManager))
		{
			throw new InfoPathException("Unexpected");
		}
		return function;
	}

	internal override AstNode VisitOperator(Operator oper)
	{
		throw new InfoPathException("Unexpected");
	}

	internal override AstNode VisitFilter(Filter filter, AstNode followingContext)
	{
		return VisitAstNode(filter.Input, followingContext);
	}

	internal override AstNode VisitGroup(Group group, AstNode followingContext)
	{
		return group;
	}

	internal override AstNode VisitOperand(Operand operand)
	{
		throw new InfoPathException("Unexpected");
	}

	internal override AstNode VisitVariable(Variable variable)
	{
		throw new InfoPathException("Unexpected");
	}

	internal override AstNode VisitRoot(Root root, AstNode followingContext)
	{
		return root;
	}
}
