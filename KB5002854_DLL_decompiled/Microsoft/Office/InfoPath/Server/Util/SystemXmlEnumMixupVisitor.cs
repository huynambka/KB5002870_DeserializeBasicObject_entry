using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class SystemXmlEnumMixupVisitor : XPathVisitor
{
	private bool _shouldReprintXPath;

	internal bool ShouldReprintXPath => _shouldReprintXPath;

	internal SystemXmlEnumMixupVisitor()
	{
	}

	internal override void VisitFunction(Function function, AstNode followingContext)
	{
		if (function.TypeOfFunction == Function.FunctionType.FuncNot && function.ArgumentList.Count == 1)
		{
			AstNode astNode = function.ArgumentList[0] as AstNode;
			if (astNode.Type == AstNode.AstType.Function && astNode.ReturnType == XPathResultType.Boolean && astNode is Function { TypeOfFunction: Function.FunctionType.FuncBoolean } function2 && function2.ArgumentList.Count == 1)
			{
				AstNode astNode2 = function2.ArgumentList[0] as AstNode;
				if (astNode2.Type == AstNode.AstType.Operator && astNode2.ReturnType == XPathResultType.Number)
				{
					_shouldReprintXPath = true;
				}
			}
		}
		base.VisitFunction(function, followingContext);
	}
}
