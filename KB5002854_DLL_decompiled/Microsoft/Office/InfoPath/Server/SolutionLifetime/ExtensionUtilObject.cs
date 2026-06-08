using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionUtilObject
{
	private ExtensionUtilObject()
	{
	}

	internal static Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("match", new ExtensionFunction(isImmutable: true, supportedOnServer: true, delegate(ArrayList args)
		{
			AstNode astNode = (AstNode)args[1];
			if (astNode.Type == AstNode.AstType.ConstantOperand && astNode.ReturnType == XPathResultType.String)
			{
				Operand operand = (Operand)astNode;
				return PatternCondition.IsSupportedOnClient((string)operand.OperandValue);
			}
			return false;
		}, 2, 2, XPathResultType.Boolean, new XPathResultType[2]
		{
			XPathResultType.String,
			XPathResultType.String
		}, "Expr.xdUtil_Match", Match));
		return dictionary;
	}

	internal static object Match(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		string value = args[0].ToString();
		string pattern = args[1].ToString();
		return ExtensionUtilObjectForXsltCommand.MatchInternal(value, pattern);
	}
}
