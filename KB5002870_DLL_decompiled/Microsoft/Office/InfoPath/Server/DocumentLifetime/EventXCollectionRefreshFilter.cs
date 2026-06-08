using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventXCollectionRefreshFilter : Event
{
	private string _fieldName;

	private SnippetElement _currentSnippetElement;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.XCollectionRefreshFilter;

	internal override bool ChangesDocument => true;

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		if (argumentIndex == 0)
		{
			_fieldName = argument;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		XPathNavigator xPathNavigator = bindingServices.CreateNavigator(bindingServices.GetNodeById(_fieldName));
		_currentSnippetElement = bindingServices.GetSnippetElementById(_fieldName);
		if (_currentSnippetElement == null || _currentSnippetElement.BaseControl == null || !(_currentSnippetElement.BaseControl is CollectionControl collectionControl))
		{
			return;
		}
		string uri = xPathNavigator.GetNamespace(xPathNavigator.Prefix);
		XmlNamespaceManager namespacesInScope = GetNamespacesInScope(document, xPathNavigator);
		namespacesInScope.AddNamespace(xPathNavigator.Prefix, uri);
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode(_currentSnippetElement.ItemBindingXPath.ExpressionString, namespacesInScope);
		if (collectionControl.HasFilters && collectionControl.FilterExpression != null && xPathNavigator.HasChildren && xPathNavigator2.MoveToParent())
		{
			IInfoPathNodeMetadata infoPathNodeMetadata = xPathNavigator2 as IInfoPathNodeMetadata;
			if (infoPathNodeMetadata != null)
			{
				infoPathNodeMetadata.Metadata.FilteredNodeList = EvaluateRows(xPathNavigator2, _currentSnippetElement);
			}
			infoPathNodeMetadata.Metadata.FilterHasBeenExecuted = true;
			infoPathNodeMetadata.Metadata.FilterNewNodeList = new List<int>();
		}
	}

	private static XmlNamespaceManager GetNamespacesInScope(Document document, XPathNavigator currentRow)
	{
		XmlDocument mainXml = document.MainXml;
		XmlNamespaceManager documentNamespace = new XmlNamespaceManager(mainXml.NameTable);
		InfoPathXmlDocument.OrderedWalk(mainXml, InfoPathXmlDocument.Root.Skip, InfoPathXmlDocument.UnspecifiedDefaultAttrs.Skip, delegate(int pos, XPathNavigator nav)
		{
			IDictionary<string, string> namespacesInScope = nav.GetNamespacesInScope(XmlNamespaceScope.All);
			IEnumerator<KeyValuePair<string, string>> enumerator = namespacesInScope.GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, string> current = enumerator.Current;
				if (documentNamespace.HasNamespace(current.Key))
				{
					if (nav.ComparePosition(currentRow) == XmlNodeOrder.After)
					{
						documentNamespace.PushScope();
						documentNamespace.AddNamespace(current.Key, current.Value);
					}
				}
				else
				{
					documentNamespace.AddNamespace(current.Key, current.Value);
				}
			}
			return true;
		});
		return documentNamespace;
	}

	internal static Dictionary<int, bool> EvaluateRows(XPathNavigator currentRow, SnippetElement currentSnippetElement)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		if (currentSnippetElement.Type == SnippetEntryType.Repeating)
		{
			XPathNodeIterator xPathNodeIterator = currentRow.SelectChildren(XPathNodeType.Element);
			int num = 0;
			if (xPathNodeIterator != null)
			{
				while (xPathNodeIterator.MoveNext())
				{
					dictionary.Add(num, Filters.EvaluateFilterCondition(xPathNodeIterator.Current, currentSnippetElement));
					num++;
				}
			}
		}
		return dictionary;
	}
}
