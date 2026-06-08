using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionDateObject
{
	private ExtensionDateObject()
	{
	}

	internal static Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("now", new ExtensionFunction(isImmutable: false, TodayNowArgumentsCallback, supportedOnServer: true, supportedOnClient: true, 0, 0, XPathResultType.String, new XPathResultType[0], "Expr.xdDate_Now", Now));
		dictionary.Add("today", new ExtensionFunction(isImmutable: false, TodayNowArgumentsCallback, supportedOnServer: true, supportedOnClient: true, 0, 0, XPathResultType.String, new XPathResultType[0], "Expr.xdDate_Today", Today));
		dictionary.Add("adddays", new ExtensionFunction(isImmutable: false, supportedOnServer: true, supportedOnClient: true, 2, 2, XPathResultType.String, new XPathResultType[2]
		{
			XPathResultType.String,
			XPathResultType.String
		}, "Expr.xdDate_AddDays", AddDays));
		dictionary.Add("addseconds", new ExtensionFunction(isImmutable: false, supportedOnServer: true, supportedOnClient: true, 2, 2, XPathResultType.String, new XPathResultType[2]
		{
			XPathResultType.String,
			XPathResultType.String
		}, "Expr.xdDate_AddSeconds", AddSeconds));
		return dictionary;
	}

	internal static string Now(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionDateObjectForXsltCommand.NowInternal(xsltContext);
	}

	internal static string Today(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionDateObjectForXsltCommand.TodayInternal(xsltContext);
	}

	internal static string AddDays(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionDateObjectForXsltCommand.AddDaysInternal(DateCalculationArgumentHelper(args[0]), DateCalculationArgumentHelper(args[1]));
	}

	internal static string AddSeconds(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionDateObjectForXsltCommand.AddSecondsInternal(DateCalculationArgumentHelper(args[0]), DateCalculationArgumentHelper(args[1]));
	}

	internal static Tuple2<List<SnippetNavigator>, List<string>> TodayNowArgumentsCallback(ArrayList arguments, Dictionary<AstNode, List<ViewPath>> sourceToViewPathMap, XmlNamespaceManager xmlNamespaceManager, ScriptWriter scriptWriter, View view, Solution solution)
	{
		scriptWriter.WriteVariableReference("enumMode");
		List<string> second = new List<string>();
		List<SnippetNavigator> first = new List<SnippetNavigator>();
		return new Tuple2<List<SnippetNavigator>, List<string>>(first, second);
	}

	private static string DateCalculationArgumentHelper(object argument)
	{
		string text = null;
		if (argument is XPathNodeIterator xPathNodeIterator)
		{
			xPathNodeIterator.MoveNext();
			XPathNavigator current = xPathNodeIterator.Current;
			return current.Value;
		}
		if (argument is double num)
		{
			return num.ToString(NumberFormatInfo.CurrentInfo);
		}
		return argument as string;
	}
}
