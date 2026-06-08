using System.Xml;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class XslXPathFixUpVisitor : XPathPrintVisitor
{
	private XmlNamespaceManager _namespaceManager;

	private bool _isInsideFunctionAvailable;

	internal static string FixUpNameForXsltCommand(string nameToFixUp)
	{
		return nameToFixUp.Replace('-', '_').ToLowerInvariant();
	}

	internal static string Print(AstNode astNode, XmlNamespaceManager namespaceManager)
	{
		XslXPathFixUpVisitor xslXPathFixUpVisitor = new XslXPathFixUpVisitor(namespaceManager);
		xslXPathFixUpVisitor.VisitAstNode(astNode, null);
		return xslXPathFixUpVisitor.XPath;
	}

	internal XslXPathFixUpVisitor(XmlNamespaceManager namespaceManager)
	{
		_namespaceManager = namespaceManager;
	}

	internal override void VisitFunction(Function function, AstNode followingContext)
	{
		bool isInsideFunctionAvailable = _isInsideFunctionAvailable;
		if (function.TypeOfFunction == Function.FunctionType.FuncUserDefined)
		{
			if (string.IsNullOrEmpty(function.Prefix) && function.Name == "function-available")
			{
				_isInsideFunctionAvailable = true;
			}
			else
			{
				string text = _namespaceManager.LookupNamespace(function.Prefix);
				if (text != null && ExtensionObjects.ExtensionFunctions.TryGetValue(text, out var value))
				{
					if (value.ContainsKey(function.Name.ToLowerInvariant()))
					{
						function.FixUpForXsltCommand();
					}
				}
				else if (text == "http://schemas.microsoft.com/office/infopath/2003/xslt/formatting")
				{
					function.FixUpForXsltCommand();
				}
			}
		}
		base.VisitFunction(function, followingContext);
		_isInsideFunctionAvailable = isInsideFunctionAvailable;
	}

	internal override void VisitOperand(Operand operand)
	{
		if (_isInsideFunctionAvailable)
		{
			operand.FixUpForXsltCommand(_namespaceManager);
		}
		base.VisitOperand(operand);
	}

	internal override string ComputeOperator(Operator oper)
	{
		Operator.Op operatorType = oper.OperatorType;
		if (operatorType == Operator.Op.MUL)
		{
			return "*";
		}
		return base.ComputeOperator(oper);
	}
}
