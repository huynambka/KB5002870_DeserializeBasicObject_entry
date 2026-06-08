using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionEnvironmentObject
{
	private ExtensionEnvironmentObject()
	{
	}

	internal static Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("isbrowser", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: true, 0, 0, XPathResultType.Boolean, new XPathResultType[0], "Expr.xdEnvironment_IsBrowser", IsBrowser));
		dictionary.Add("ismobile", new ExtensionFunction(isImmutable: false, supportedOnServer: true, supportedOnClient: true, 0, 0, XPathResultType.Boolean, new XPathResultType[0], "Expr.xdEnvironment_IsMobile", IsMobile));
		return dictionary;
	}

	internal static object IsBrowser(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionEnvironmentObjectForXsltCommand.IsBrowserInternal();
	}

	internal static object IsMobile(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionEnvironmentObjectForXsltCommand.IsMobileInternal();
	}
}
