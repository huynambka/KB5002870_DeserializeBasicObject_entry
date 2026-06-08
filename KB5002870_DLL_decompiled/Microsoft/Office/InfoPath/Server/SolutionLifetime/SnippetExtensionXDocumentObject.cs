using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SnippetExtensionXDocumentObject
{
	private Dictionary<string, ExtensionFunction> _extensionFunctions;

	private SnippetTree _snippetTree;

	private XPathManager _xPathManager;

	internal Dictionary<string, ExtensionFunction> ExtensionFunctions
	{
		get
		{
			if (_extensionFunctions == null)
			{
				_extensionFunctions = CreateExtensionFunctions();
			}
			return _extensionFunctions;
		}
	}

	internal SnippetExtensionXDocumentObject(SnippetTree snippetTree, XPathManager xPathManager)
	{
		_snippetTree = snippetTree;
		_xPathManager = xPathManager;
	}

	private Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("GetDOM", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 1, 1, XPathResultType.NodeSet, new XPathResultType[1] { XPathResultType.String }, null, GetDom));
		dictionary.Add("get-DOM", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 0, 0, XPathResultType.NodeSet, new XPathResultType[0], null, GetMainDom));
		return dictionary;
	}

	internal XPathNodeIterator GetDom(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		if (args.Length != 1 || !(args[0] is string))
		{
			string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SnippetGetDomError);
			throw new ArgumentException(message);
		}
		string text = (string)args[0];
		SnippetNavigator snippetNavigator = _snippetTree.CreateNavigatorForDom(_xPathManager, text);
		if (snippetNavigator == null)
		{
			string format = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SnippetGetDomNotFound);
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, format, new object[1] { text }));
		}
		return snippetNavigator.Select(".");
	}

	internal XPathNodeIterator GetMainDom(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		if (args.Length != 0)
		{
			string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentGetMainDomError);
			throw new ArgumentException(message);
		}
		SnippetNavigator snippetNavigator = _snippetTree.CreateNavigatorForDom(_xPathManager, string.Empty);
		if (snippetNavigator == null)
		{
			string message2 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentGetMainDomError);
			throw new ArgumentException(message2);
		}
		return snippetNavigator.Select(".");
	}
}
