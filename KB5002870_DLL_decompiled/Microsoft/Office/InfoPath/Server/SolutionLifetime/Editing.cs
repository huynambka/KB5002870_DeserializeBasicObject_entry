using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class Editing : IBinarySerializable
{
	private Dictionary<string, XmlToEdit> _items;

	private Dictionary<string, XmlToEdit> _itemsByCtrlId;

	internal Dictionary<string, XmlToEdit> XmlToEditItems => _items;

	internal Dictionary<string, XmlToEdit> XmlToEditItemsByControlId => _itemsByCtrlId;

	internal void Parse(XPathNavigator viewNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		XPathNavigator xPathNavigator = viewNode.SelectSingleNode("xsf:editing", solutionNamespaceManager);
		if (xPathNavigator == null)
		{
			_items = new Dictionary<string, XmlToEdit>(StringComparer.Ordinal);
			_itemsByCtrlId = new Dictionary<string, XmlToEdit>(StringComparer.Ordinal);
			return;
		}
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("xsf:xmlToEdit", solutionNamespaceManager);
		_items = new Dictionary<string, XmlToEdit>(xPathNodeIterator.Count, StringComparer.Ordinal);
		_itemsByCtrlId = new Dictionary<string, XmlToEdit>(xPathNodeIterator.Count, StringComparer.Ordinal);
		while (xPathNodeIterator.MoveNext())
		{
			XmlToEdit xmlToEdit = new XmlToEdit();
			if (xmlToEdit.Parse(xPathNodeIterator.Current, solutionNamespaceManager, solution))
			{
				xmlToEdit.ParseXsf3(viewNode, solutionNamespaceManager);
				if (!_items.ContainsKey(xmlToEdit.Name))
				{
					_items.Add(xmlToEdit.Name, xmlToEdit);
				}
				if (!string.IsNullOrEmpty(xmlToEdit.ControlName) && !_itemsByCtrlId.ContainsKey(xmlToEdit.ControlName))
				{
					_itemsByCtrlId.Add(xmlToEdit.ControlName, xmlToEdit);
				}
			}
			else
			{
				solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlRecursiveSection, ConverterLogLocation.Manifest(xPathNodeIterator.Current));
			}
		}
	}

	internal void ValidateXmlToEditBindingXPaths(Solution solution)
	{
		if (_items == null)
		{
			return;
		}
		foreach (XmlToEdit value in _items.Values)
		{
			if (value.ContainerXPath != null && !ParsedXPath.ValidateBindingXPath(value.ContainerXPath))
			{
				solution.ConverterLog.Add(ConverterLogId.ConverterXPathParsingFailedViews, value.ConverterLogLocation, value.ContainerXPath.ExpressionString);
			}
			if (value.ItemXPath != null && value.Component != XmlToEdit.ComponentType.Replace && !ParsedXPath.ValidateBindingXPath(value.ItemXPath))
			{
				solution.ConverterLog.Add(ConverterLogId.ConverterXPathParsingFailedViews, value.ConverterLogLocation, value.ItemXPath.ExpressionString);
			}
		}
	}

	internal void AnnotateSnippet(SnippetTree snippetTree, Solution solution)
	{
		SnippetNavigator snippetNavigator = snippetTree.CreateNavigator(solution.XPathManager);
		foreach (XmlToEdit value in XmlToEditItems.Values)
		{
			if (value.Component != XmlToEdit.ComponentType.Field || ViewPathUtils.SimplifyXPath(value.ItemXPath, out var newXPath, solution) != XPathType.Simple)
			{
				continue;
			}
			foreach (SnippetNavigator snippetNavigator2 in ViewPathUtils.LocateXPathInSnippet(snippetNavigator, snippetNavigator, newXPath, solution, addNodesNotInSnippet: false).SnippetNavigators)
			{
				snippetNavigator2.SnippetElement.BaseControl.ProcessXmlToEdit(value);
			}
		}
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectMap(_items);
	}

	internal void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		_items = new Dictionary<string, XmlToEdit>(StringComparer.Ordinal);
		reader.ReadObjectMap(_items, delegate(EnhancedBinaryReader innerReader, out XmlToEdit newObject)
		{
			newObject = new XmlToEdit();
			newObject.Deserialize(reader, solution);
		});
	}
}
