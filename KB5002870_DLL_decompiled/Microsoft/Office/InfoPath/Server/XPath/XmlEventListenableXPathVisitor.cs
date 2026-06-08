using System.Xml;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class XmlEventListenableXPathVisitor : XPathVisitor
{
	private bool _isXmlEventListenable;

	private bool _allowUnionOperator;

	private XmlNamespaceManager _namespaceManager;

	internal bool IsXmlEventListenable => _isXmlEventListenable;

	internal XmlEventListenableXPathVisitor(XmlNamespaceManager namespaceManager, bool allowUnionOperator)
	{
		_isXmlEventListenable = true;
		_allowUnionOperator = allowUnionOperator;
		_namespaceManager = namespaceManager;
	}

	internal override void VisitAxis(Axis axis, AstNode followingContext)
	{
		switch (axis.TypeOfAxis)
		{
		case Axis.AxisType.Descendant:
		case Axis.AxisType.DescendantOrSelf:
			if (followingContext == null)
			{
				_isXmlEventListenable = false;
			}
			break;
		default:
			_isXmlEventListenable = false;
			break;
		case Axis.AxisType.Attribute:
		case Axis.AxisType.Child:
			break;
		}
		if (axis.Input != null && _isXmlEventListenable)
		{
			base.VisitAxis(axis, followingContext);
		}
	}

	internal override void VisitFilter(Filter filter, AstNode followingContext)
	{
		_isXmlEventListenable = false;
	}

	internal override void VisitGroup(Group group, AstNode followingContext)
	{
		_isXmlEventListenable = false;
	}

	internal override void VisitFunction(Function function, AstNode followingContext)
	{
		string strA = _namespaceManager.LookupNamespace(function.Prefix);
		if (string.CompareOrdinal(strA, "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument") == 0 && ((string.CompareOrdinal(function.Name, "GetDOM") == 0 && function.ArgumentList.Count == 1) || (string.CompareOrdinal(function.Name, "get-DOM") == 0 && function.ArgumentList.Count == 0)))
		{
			_isXmlEventListenable = true;
		}
		else
		{
			_isXmlEventListenable = false;
		}
	}

	internal override void VisitOperand(Operand operand)
	{
		_isXmlEventListenable = false;
	}

	internal override void VisitOperator(Operator oper)
	{
		if (oper.OperatorType == Operator.Op.UNION)
		{
			_isXmlEventListenable = _allowUnionOperator;
		}
		else
		{
			_isXmlEventListenable = false;
		}
	}

	internal override void VisitVariable(Variable variable)
	{
		_isXmlEventListenable = false;
	}
}
