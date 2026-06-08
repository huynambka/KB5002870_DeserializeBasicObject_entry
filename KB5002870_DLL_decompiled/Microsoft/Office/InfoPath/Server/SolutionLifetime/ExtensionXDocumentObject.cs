using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionXDocumentObject
{
	private ExtensionXDocumentObject()
	{
	}

	internal static Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("getdom", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 1, 1, XPathResultType.NodeSet, new XPathResultType[1] { XPathResultType.String }, null, GetDom));
		dictionary.Add("get-dom", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 0, 0, XPathResultType.NodeSet, new XPathResultType[0], null, GetMainDom));
		dictionary.Add("getnamednodeproperty", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 3, 3, XPathResultType.String, new XPathResultType[3]
		{
			XPathResultType.NodeSet,
			XPathResultType.String,
			XPathResultType.String
		}, null, GetNamedNodeProperty));
		dictionary.Add("get-isdirty", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 0, 0, XPathResultType.Boolean, new XPathResultType[0], null, IsDirty));
		dictionary.Add("get-isreadonly", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 0, 0, XPathResultType.Boolean, new XPathResultType[0], null, IsReadOnly));
		dictionary.Add("get-isdomreadonly", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 0, 0, XPathResultType.Boolean, new XPathResultType[0], null, IsDOMReadOnly));
		dictionary.Add("get-isnew", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 0, 0, XPathResultType.Boolean, new XPathResultType[0], null, IsNew));
		dictionary.Add("get-issigned", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 0, 0, XPathResultType.Boolean, new XPathResultType[0], null, IsSigned));
		return dictionary;
	}

	internal static XPathNodeIterator GetDom(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		if (args.Length != 1 || !(args[0] is string))
		{
			string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentGetDomError);
			throw new ArgumentException(message);
		}
		string domName = (string)args[0];
		return ExtensionXDocumentObjectForXsltCommand.GetDomInternal(domName);
	}

	internal static XPathNodeIterator GetMainDom(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		if (args.Length != 0)
		{
			ULS.ShipAssertTag(1831954996u, ULSCat.msoulscat_formservices_runtime, false, "Invalid argument count for get-DOM, there should not be any arguments.");
			throw new ArgumentException(string.Empty, "args");
		}
		return ExtensionXDocumentObjectForXsltCommand.GetMainDomInternal();
	}

	internal static object GetNamedNodeProperty(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		XPathNodeIterator nodeIterator = (XPathNodeIterator)args[0];
		string propertyName = (string)args[1];
		string defaultValue = (string)args[2];
		return ExtensionXDocumentObjectForXsltCommand.GetNamedNodePropertyInternal(nodeIterator, propertyName, defaultValue);
	}

	internal static object IsDirty(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionXDocumentObjectForXsltCommand.IsDirtyInternal();
	}

	internal static object IsReadOnly(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionXDocumentObjectForXsltCommand.IsReadOnlyInternal();
	}

	internal static object IsDOMReadOnly(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionXDocumentObjectForXsltCommand.IsDOMReadOnlyInternal();
	}

	internal static object IsNew(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionXDocumentObjectForXsltCommand.IsNewInternal();
	}

	internal static object IsSigned(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return ExtensionXDocumentObjectForXsltCommand.IsSignedInternal();
	}
}
