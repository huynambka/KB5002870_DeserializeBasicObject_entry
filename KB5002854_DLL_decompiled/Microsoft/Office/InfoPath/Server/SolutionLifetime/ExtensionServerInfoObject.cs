using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionServerInfoObject
{
	private ExtensionServerInfoObject()
	{
	}

	internal static Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.OrdinalIgnoreCase);
		ExtensionFunction value = new ExtensionFunction(isImmutable: false, supportedOnServer: true, supportedOnClient: true, 0, 0, XPathResultType.String, new XPathResultType[0], "Expr_xdServerInfo_GetSharePointServerRootUrl", GetSharePointServerRootUrl);
		dictionary.Add("get-sharepointserverrooturl", value);
		ExtensionFunction value2 = new ExtensionFunction(isImmutable: false, supportedOnServer: true, supportedOnClient: true, 0, 0, XPathResultType.String, new XPathResultType[0], "Expr_xdServerInfo_GetSharePointSiteUrl", GetSharePointSiteUrl);
		dictionary.Add("get-sharepointsiteurl", value2);
		ExtensionFunction extensionFunction = new ExtensionFunction(isImmutable: false, supportedOnServer: true, supportedOnClient: true, 0, 0, XPathResultType.String, new XPathResultType[0], "Expr_xdServerInfo_GetSharePointListUrl", GetSharePointListUrl);
		extensionFunction.IsExpensiveToInitialize = true;
		dictionary.Add("get-sharepointlisturl", extensionFunction);
		ExtensionFunction value3 = new ExtensionFunction(isImmutable: false, supportedOnServer: true, supportedOnClient: true, 0, 0, XPathResultType.String, new XPathResultType[0], "Expr_xdServerInfo_GetSharePointSiteCollectionUrl", GetSharePointSiteCollectionUrl);
		dictionary.Add("get-sharepointsitecollectionurl", value3);
		return dictionary;
	}

	internal static object GetSharePointServerRootUrl(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionServerInfoObjectForXsltCommand.GetSharePointServerRootUrlInternal();
	}

	internal static object GetSharePointSiteUrl(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionServerInfoObjectForXsltCommand.GetSharePointSiteUrlInternal();
	}

	internal static object GetSharePointListUrl(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionServerInfoObjectForXsltCommand.GetSharePointListUrlInternal();
	}

	internal static object GetSharePointSiteCollectionUrl(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionServerInfoObjectForXsltCommand.GetSharePointSiteCollectionUrlInternal();
	}
}
