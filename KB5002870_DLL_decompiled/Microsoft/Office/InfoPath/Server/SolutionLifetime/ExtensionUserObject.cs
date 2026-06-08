using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionUserObject
{
	private ExtensionUserObject()
	{
	}

	internal static Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.OrdinalIgnoreCase);
		ExtensionFunction extensionFunction = new ExtensionFunction(isImmutable: false, supportedOnServer: true, supportedOnClient: true, 0, 0, XPathResultType.String, new XPathResultType[0], "Expr.xdUser_GetUserName", GetUserName);
		extensionFunction.IsExpensiveToInitialize = true;
		dictionary.Add("get-username", extensionFunction);
		return dictionary;
	}

	internal static object GetUserName(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionUserObjectForXsltCommand.GetUserNameInternal();
	}
}
