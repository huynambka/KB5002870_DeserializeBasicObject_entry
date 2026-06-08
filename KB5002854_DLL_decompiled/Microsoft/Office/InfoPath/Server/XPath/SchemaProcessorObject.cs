using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal sealed class SchemaProcessorObject : ProcessorObject
{
	private SchemaExtensionXDocumentObject _schemaExtensionXDocumentObject;

	private Dictionary<string, ExtensionFunction> _extensionFunctions;

	private SchemaNavigator _current;

	private ExtensionFunction _currentFunction;

	internal new SchemaNavigator Current
	{
		set
		{
			_current = (SchemaNavigator)value.Clone();
		}
	}

	internal SchemaProcessorObject(Solution solution, XmlNamespaceManager namespaceManager, NameTable table)
		: base(table)
	{
		_schemaExtensionXDocumentObject = new SchemaExtensionXDocumentObject(solution);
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
			_extensionFunctions = _schemaExtensionXDocumentObject.ExtensionFunctions;
		}
	}
}
