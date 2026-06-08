using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class BindingServices
{
	internal class NavigatorSnippetPair
	{
		internal XPathNavigator Navigator;

		internal SnippetElement SnippetElement;

		internal NavigatorSnippetPair(XPathNavigator navigator, SnippetElement snippetElement)
		{
			Navigator = navigator;
			SnippetElement = snippetElement;
		}
	}

	internal const string BindingAttributeName = "binding";

	internal const string BindingAttributeNameSeconary = "binding_secondary";

	internal const string XmlToEdit = "xmltoedit";

	internal const string SecondaryBindingSuffix = "_Secondary";

	private XmlDocument _xmlDocument;

	private XPathManager _xpathManager;

	private Dictionary<string, NavigatorSnippetPair> _controlToDataMap;

	internal XPathManager XPathManager => _xpathManager;

	internal Dictionary<string, NavigatorSnippetPair> ControlToDataMap => _controlToDataMap;

	internal BindingServices(XmlDocument xmlDocument, XPathManager xpathManager)
	{
		_xmlDocument = xmlDocument;
		_xpathManager = xpathManager;
		_controlToDataMap = new Dictionary<string, NavigatorSnippetPair>(StringComparer.Ordinal);
	}

	internal XPathNodeIterator SelectNodes(XPathNavigator context, ParsedXPath xPath)
	{
		if (context != null)
		{
			return context.Select(xPath.ExpressionClone);
		}
		return _xmlDocument.CreateNavigator().Select(xPath.ExpressionClone);
	}

	internal XPathNavigator SelectSingleNode(XPathNavigator context, ParsedXPath xPath)
	{
		if (context != null)
		{
			return context.SelectSingleNode(xPath.ExpressionClone);
		}
		return _xmlDocument.CreateNavigator().SelectSingleNode(xPath.ExpressionClone);
	}

	internal void MapControl(string controlId, XPathNavigator node, SnippetElement snippetElement)
	{
		XPathNavigator xPathNavigator = ((node != null) ? node.CreateNavigator() : _xmlDocument.CreateNavigator().SelectSingleNode("*"));
		_controlToDataMap[controlId] = new NavigatorSnippetPair(xPathNavigator.CreateNavigator(), snippetElement);
	}

	internal void UnmapControl(string controlId)
	{
		_controlToDataMap.Remove(controlId);
	}

	internal void OnDocumentEditingEnd()
	{
		_controlToDataMap.Clear();
	}

	internal XPathNavigator GetNodeById(string controlId)
	{
		if (!_controlToDataMap.TryGetValue(controlId, out var value))
		{
			throw new InfoPathControlNotFoundException();
		}
		return value.Navigator;
	}

	internal SnippetElement GetSnippetElementById(string controlId)
	{
		if (!_controlToDataMap.TryGetValue(controlId, out var value))
		{
			throw new InfoPathControlNotFoundException();
		}
		return value.SnippetElement;
	}

	internal XPathNavigator CreateNavigator(XPathNavigator node)
	{
		XPathNavigator xPathNavigator = null;
		if (node != null)
		{
			return node.CreateNavigator();
		}
		return _xmlDocument.CreateNavigator();
	}
}
