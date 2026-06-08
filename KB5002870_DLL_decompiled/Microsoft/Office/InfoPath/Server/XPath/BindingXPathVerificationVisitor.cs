using System.Xml;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class BindingXPathVerificationVisitor : XPathVisitor
{
	internal enum XPathType
	{
		Supported,
		NotSupported
	}

	private XPathType _xPathType;

	private XmlNamespaceManager _namespaceManager;

	internal XPathType BindingXPathType => _xPathType;

	internal BindingXPathVerificationVisitor(XmlNamespaceManager namespaceManager)
	{
		_namespaceManager = namespaceManager;
	}

	private void SetXPathType(XPathType newXPathType)
	{
		if (BindingXPathType != XPathType.NotSupported)
		{
			_xPathType = newXPathType;
		}
	}

	internal override void VisitAxis(Axis axis, AstNode followingContext)
	{
		base.VisitAxis(axis, followingContext);
		switch (axis.TypeOfAxis)
		{
		case Axis.AxisType.Attribute:
		case Axis.AxisType.Child:
			if ((axis.NodeType != XPathNodeType.Element && axis.NodeType != XPathNodeType.Attribute) || axis.Name.Length <= 0)
			{
				SetXPathType(XPathType.NotSupported);
			}
			break;
		case Axis.AxisType.Parent:
		case Axis.AxisType.Self:
			if (axis.NodeType != XPathNodeType.All)
			{
				SetXPathType(XPathType.NotSupported);
			}
			break;
		default:
			SetXPathType(XPathType.NotSupported);
			break;
		}
	}

	internal override void VisitFunction(Function function, AstNode followingContext)
	{
		if (function.Prefix != null)
		{
			string text = _namespaceManager.LookupNamespace(function.Prefix);
			if (text == "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument")
			{
				if (function.Name == "get-DOM")
				{
					return;
				}
				if (function.Name == "GetDOM")
				{
					string stringLiteral = ParsedXPath.GetStringLiteral(function.ArgumentList[0] as AstNode);
					if (!string.IsNullOrEmpty(stringLiteral))
					{
						return;
					}
				}
			}
		}
		SetXPathType(XPathType.NotSupported);
	}

	internal override void VisitOperator(Operator oper)
	{
		SetXPathType(XPathType.NotSupported);
	}

	internal override void VisitFilter(Filter filter, AstNode followingContext)
	{
		SetXPathType(XPathType.NotSupported);
	}

	internal override void VisitGroup(Group group, AstNode followingContext)
	{
		SetXPathType(XPathType.NotSupported);
	}

	internal override void VisitOperand(Operand operand)
	{
		SetXPathType(XPathType.NotSupported);
	}

	internal override void VisitVariable(Variable variable)
	{
		SetXPathType(XPathType.NotSupported);
	}

	internal override void VisitRoot(Root root, AstNode followingContext)
	{
		base.VisitRoot(root, followingContext);
	}
}
