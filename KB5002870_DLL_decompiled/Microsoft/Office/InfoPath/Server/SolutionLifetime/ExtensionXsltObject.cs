using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionXsltObject
{
	private ExtensionXsltObject()
	{
	}

	internal static Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.Ordinal);
		dictionary.Add("current", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 0, 0, XPathResultType.NodeSet, new XPathResultType[0], "Expr.vpath_Current", Current));
		return dictionary;
	}

	internal static XPathNodeIterator Current(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		ProcessorObject processorObject = (ProcessorObject)xsltContext;
		return processorObject.Current.Select(".");
	}
}
