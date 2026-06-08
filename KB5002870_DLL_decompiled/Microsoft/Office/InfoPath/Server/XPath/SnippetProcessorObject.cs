using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal sealed class SnippetProcessorObject : ProcessorObject
{
	private SnippetExtensionXDocumentObject _snippetExtensionXDocumentObject;

	private Dictionary<string, ExtensionFunction> _extensionFunctions;

	private SnippetNavigator _current;

	private ExtensionFunction _currentFunction;

	internal new SnippetNavigator Current
	{
		set
		{
			_current = (SnippetNavigator)value.Clone();
		}
	}

	public SnippetProcessorObject(SnippetTree snippetTree, XPathManager xPathManager, XmlNamespaceManager namespaceManager, NameTable table)
		: base(table)
	{
		_snippetExtensionXDocumentObject = new SnippetExtensionXDocumentObject(snippetTree, xPathManager);
		foreach (KeyValuePair<string, string> item in namespaceManager.GetNamespacesInScope(XmlNamespaceScope.All))
		{
			AddNamespace(item.Key, item.Value);
		}
		_currentFunction = new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 0, 0, XPathResultType.NodeSet, new XPathResultType[0], null, GetCurrent);
	}

	internal XPathNodeIterator GetCurrent(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return _current.Select(".");
	}

	public override IXsltContextFunction ResolveFunction(string prefix, string name, XPathResultType[] ArgTypes)
	{
		EnsureExtentionFunction();
		string text = LookupNamespace(prefix);
		if (text == "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument" && _extensionFunctions.TryGetValue(name, out var value))
		{
			return value;
		}
		if (string.IsNullOrEmpty(text) && name == "current")
		{
			return _currentFunction;
		}
		base.ResolveFunction(prefix, name, ArgTypes);
		return null;
	}

	private void EnsureExtentionFunction()
	{
		if (_extensionFunctions == null)
		{
			_extensionFunctions = _snippetExtensionXDocumentObject.ExtensionFunctions;
		}
	}
}
