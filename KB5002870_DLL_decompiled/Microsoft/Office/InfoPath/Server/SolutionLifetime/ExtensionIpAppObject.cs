using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionIpAppObject
{
	private ExtensionIpAppObject()
	{
	}

	internal static Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("getmajorversion", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 0, 0, XPathResultType.Number, new XPathResultType[0], null, GetMajorVersion));
		return dictionary;
	}

	internal static object GetMajorVersion(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionIpAppObjectForXsltCommand.GetMajorVersionInternal();
	}
}
