using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Xsl;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionObjects
{
	internal static readonly Dictionary<string, Dictionary<string, ExtensionFunction>> ExtensionFunctions = CreateExtensionFunctions();

	private static Dictionary<string, Dictionary<string, ExtensionFunction>> CreateExtensionFunctions()
	{
		Dictionary<string, Dictionary<string, ExtensionFunction>> dictionary = new Dictionary<string, Dictionary<string, ExtensionFunction>>(StringComparer.Ordinal);
		dictionary.Add(string.Empty, ExtensionXsltObject.CreateExtensionFunctions());
		dictionary.Add("http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument", ExtensionXDocumentObject.CreateExtensionFunctions());
		dictionary.Add("http://schemas.microsoft.com/office/infopath/2003/xslt/Util", ExtensionUtilObject.CreateExtensionFunctions());
		dictionary.Add("http://schemas.microsoft.com/office/infopath/2003/xslt/Math", ExtensionMathObject.CreateExtensionFunctions());
		dictionary.Add("http://schemas.microsoft.com/office/infopath/2003/xslt/Date", ExtensionDateObject.CreateExtensionFunctions());
		dictionary.Add("http://schemas.microsoft.com/office/infopath/2006/xslt/environment", ExtensionEnvironmentObject.CreateExtensionFunctions());
		dictionary.Add("urn:schemas-microsoft-com:xslt", ExtensionMsXslObject.CreateExtensionFunctions());
		dictionary.Add("http://schemas.microsoft.com/office/infopath/2006/xslt/User", ExtensionUserObject.CreateExtensionFunctions());
		dictionary.Add("http://schemas.microsoft.com/office/infopath/2006/XPathExtension/ipApp", ExtensionIpAppObject.CreateExtensionFunctions());
		dictionary.Add("http://schemas.microsoft.com/office/infopath/2009/xslt/ServerInfo", ExtensionServerInfoObject.CreateExtensionFunctions());
		return dictionary;
	}

	internal static XsltArgumentList CreateXslArgumentList(XmlDocument input, XsltContext xsltContext)
	{
		XsltArgumentList xsltArgumentList = new XsltArgumentList();
		xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument", new ExtensionXDocumentObjectForXsltCommand());
		xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/office/infopath/2003/xslt/Util", new ExtensionUtilObjectForXsltCommand());
		xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/office/infopath/2003/xslt/Math", new ExtensionMathObjectForXsltCommand(input, xsltContext));
		xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/office/infopath/2003/xslt/Date", new ExtensionDateObjectForXsltCommand());
		xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/office/infopath/2006/xslt/environment", new ExtensionEnvironmentObjectForXsltCommand());
		xsltArgumentList.AddExtensionObject("urn:schemas-microsoft-com:xslt", new ExtensionMsXslObjectForXsltCommand());
		xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/office/infopath/2006/xslt/User", new ExtensionUserObjectForXsltCommand());
		xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/office/infopath/2006/XPathExtension/ipApp", new ExtensionIpAppObjectForXsltCommand());
		xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/office/infopath/2009/xslt/ServerInfo", new ExtensionServerInfoObjectForXsltCommand());
		return xsltArgumentList;
	}

	internal static ExtensionFunction FindExtentionFunction(string namespaceUri, string functionName)
	{
		if (ExtensionFunctions.TryGetValue(namespaceUri, out var value) && value.TryGetValue(functionName, out var value2))
		{
			return value2;
		}
		return null;
	}
}
