using System.Xml;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class SimpleXPathVerificationVisitor : XPathVisitor
{
	private XPathType _xPathType;

	private Solution _solution;

	private XmlNamespaceManager _namespaceManager;

	internal XPathType XPathType => _xPathType;

	internal SimpleXPathVerificationVisitor(Solution solution, XmlNamespaceManager namespaceManager)
	{
		_xPathType = XPathType.Simple;
		_solution = solution;
		_namespaceManager = namespaceManager;
	}

	internal override void VisitAxis(Axis axis, AstNode followingContext)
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
				VisitAstNode(axis.Input, axis);
			}
			break;
		case Axis.AxisType.Following:
			_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.DataXPath, 1);
			_xPathType = XPathType.RequiresRoundtrip;
			break;
		case Axis.AxisType.Preceding:
			_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.DataXPath, 2);
			_xPathType = XPathType.RequiresRoundtrip;
			break;
		case Axis.AxisType.FollowingSibling:
			_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.DataXPath, 3);
			_xPathType = XPathType.RequiresRoundtrip;
			break;
		case Axis.AxisType.PrecedingSibling:
			_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.DataXPath, 4);
			_xPathType = XPathType.RequiresRoundtrip;
			break;
		case Axis.AxisType.Namespace:
			_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.DataXPath, 5);
			_xPathType = XPathType.RequiresRoundtrip;
			break;
		default:
			_xPathType = XPathType.Unsupported;
			break;
		}
	}

	internal static bool IsSupportedFunction(Function function, XmlNamespaceManager namespaceManager)
	{
		string text = namespaceManager.LookupNamespace(function.Prefix);
		if ((!(text == "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument") || (!(function.Name == "GetDOM") && !(function.Name == "get-DOM"))) && (!string.IsNullOrEmpty(text) || !(function.Name == "current")))
		{
			return false;
		}
		return true;
	}

	internal override void VisitFunction(Function function, AstNode followingContext)
	{
		if (!IsSupportedFunction(function, _namespaceManager))
		{
			_xPathType = XPathType.Unsupported;
		}
	}

	internal override void VisitOperator(Operator oper)
	{
		_xPathType = XPathType.Unsupported;
	}

	internal override void VisitFilter(Filter filter, AstNode followingContext)
	{
		_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.DataXPath, 6);
		_xPathType = XPathType.Filtered;
		VisitAstNode(filter.Input, followingContext);
	}

	internal override void VisitGroup(Group group, AstNode followingContext)
	{
		VisitAstNode(group.GroupNode, followingContext);
	}

	internal override void VisitOperand(Operand operand)
	{
		_xPathType = XPathType.Unsupported;
	}

	internal override void VisitVariable(Variable variable)
	{
		_xPathType = XPathType.Unsupported;
	}

	internal override void VisitRoot(Root root, AstNode followingContext)
	{
		base.VisitRoot(root, followingContext);
	}
}
