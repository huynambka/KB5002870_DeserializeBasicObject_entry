using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventTextListInsert : Event
{
	protected enum Arguments
	{
		ContainerId,
		NewControlId,
		Value,
		ArgumentCount
	}

	protected string _controlId;

	protected string _newControlId;

	protected string _value;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.TextListInsert;

	internal override bool ChangesDocument => true;

	internal EventTextListInsert()
	{
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		switch ((Arguments)argumentIndex)
		{
		case Arguments.ContainerId:
			_controlId = argument;
			break;
		case Arguments.NewControlId:
			_newControlId = argument;
			break;
		case Arguments.Value:
			_value = argument;
			break;
		}
		return true;
	}

	internal override List<EventBindingInfo> GetEventBindingInfo(BindingServices bindingServices, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments)
	{
		return Event.GetEventBindingInfoFromSnippet(bindingServices, dataObjectDocuments, _controlId, returnBindingNode: true);
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		SnippetElement snippetElementById = bindingServices.GetSnippetElementById(_controlId);
		if (snippetElementById == null)
		{
			return;
		}
		if (snippetElementById.BaseControl is CollectionControl)
		{
			ParsedXPath parsedXPath = null;
			string prefix = null;
			string localName = null;
			if (snippetElementById.BaseControl is MultiSelectListBoxCollection multiSelectListBoxCollection)
			{
				parsedXPath = multiSelectListBoxCollection.ParentXPath;
				prefix = multiSelectListBoxCollection.Prefix;
				localName = multiSelectListBoxCollection.LocalName;
			}
			else if (snippetElementById.BaseControl is ListCollection listCollection)
			{
				parsedXPath = listCollection.ParentXPath;
				prefix = listCollection.Prefix;
				localName = listCollection.LocalName;
			}
			XPathNavigator nodeById = bindingServices.GetNodeById(_controlId);
			XPathNavigator xPathNavigator = nodeById.SelectSingleNode(parsedXPath.ExpressionClone);
			if (xPathNavigator == null)
			{
				return;
			}
			XPathNavigator xPathNavigator2 = xPathNavigator.Clone();
			Stack<XPathNavigator> stack = new Stack<XPathNavigator>();
			XPathNavigator xPathNavigator3 = null;
			bool flag = xPathNavigator2.MoveToChild(System.Xml.XPath.XPathNodeType.Element);
			while (flag)
			{
				stack.Push(xPathNavigator2.Clone());
				flag = xPathNavigator2.MoveToNext(System.Xml.XPath.XPathNodeType.Element);
			}
			if (stack.Count == 0)
			{
				xPathNavigator.AppendChildElement(prefix, localName, parsedXPath.NamespaceManager.LookupNamespace(prefix), "");
				xPathNavigator3 = xPathNavigator.SelectSingleNode("node()[last()]");
			}
			else
			{
				XmlDocument xmlDocument = new XmlDocument(snippetElementById.XmlToEdit[0].ItemXPath.NamespaceManager.NameTable);
				XmlElement xmlElement = xmlDocument.CreateElement(prefix, localName, parsedXPath.NamespaceManager.LookupNamespace(prefix));
				XPathNavigator fragment = xmlElement.CreateNavigator();
				while (stack.Count != 0 && xPathNavigator3 == null)
				{
					xPathNavigator2 = stack.Pop();
					xPathNavigator3 = EditingCollection.TryFragmentInsertion(xPathNavigator, xPathNavigator2, fragment);
				}
				if (xPathNavigator3 == null)
				{
					xPathNavigator3 = EditingCollection.TryFragmentInsertion(xPathNavigator, null, fragment);
				}
			}
			if (xPathNavigator3 != null && xPathNavigator3.NodeType == System.Xml.XPath.XPathNodeType.Element)
			{
				if (!string.IsNullOrEmpty(_value))
				{
					EventChange.SetValue(xPathNavigator3, _value);
				}
				if (!string.IsNullOrEmpty(_newControlId))
				{
					eventLogProcessor.MapSnippetDynamically(_newControlId, snippetElementById.ChildSnippetElements[0], xPathNavigator3);
				}
			}
		}
		else if (snippetElementById.BaseControl is ContainerControl)
		{
			XPathNavigator nodeById2 = bindingServices.GetNodeById(_controlId);
			XmlDocument xmlDocument2 = new XmlDocument(snippetElementById.Parent.XmlToEdit[0].ItemXPath.NamespaceManager.NameTable);
			XmlElement xmlElement2 = xmlDocument2.CreateElement(nodeById2.Prefix, nodeById2.LocalName, nodeById2.NamespaceURI);
			XPathNavigator newSibling = xmlElement2.CreateNavigator();
			XPathNavigator contextNode = GenericUtils.InsertAfter(nodeById2, newSibling);
			EventChange.SetValue(nodeById2, _value);
			eventLogProcessor.MapSnippetDynamically(_newControlId, snippetElementById, contextNode);
		}
	}
}
