using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionMsXslObject
{
	private ExtensionMsXslObject()
	{
	}

	internal static Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.Ordinal);
		dictionary.Add("string-compare", new ExtensionFunction(isImmutable: true, (ArrayList args) => args.Count == 2, (ArrayList args) => args.Count == 2, 2, 4, XPathResultType.Number, new XPathResultType[4]
		{
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.String
		}, "Expr.msXsl_StringCompare", StringCompare));
		return dictionary;
	}

	internal static object StringCompare(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionMsXslObjectForXsltCommand.StringCompareInternal(args);
	}
}
